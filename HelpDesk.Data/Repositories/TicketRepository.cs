using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;

namespace HelpDesk.Data.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public TicketRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        //найти одну заявку по её номеру (id)
        public async Task<Ticket?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = @"
                SELECT id as Id, 
                       author_id as AuthorId, 
                       equipment_id as EquipmentId, 
                       assignee_id as AssigneeId, 
                       title as Title, 
                       description as Description, 
                       priority::text as Priority, 
                       status::text as Status, 
                       created_at as CreatedAt
                FROM tickets 
                WHERE id = @Id";

            return await connection.QuerySingleOrDefaultAsync<Ticket>(sql, new { Id = id });
        }
        //создать новую заявку и вернуть её присвоенный номер (int)
        public async Task<int> CreateAsync(Ticket ticket)
        {
            using var connection = _connectionFactory.CreateConnection();
            //запрос на добавление новой строки в таблицу tickets
            // RETURNING id; просит базу сразу вернуть номер, который она присвоила новой заявке
            const string sql = @"
                INSERT INTO tickets (author_id, equipment_id, assignee_id, title, description, priority, status, created_at)
                VALUES (@AuthorId, @EquipmentId, @AssigneeId, @Title, @Description, @Priority, @Status, @CreatedAt)
                RETURNING id;";
            //собираем параметры из объекта ticket чтобы передать их в SQL-запрос
            var parameters = new DynamicParameters();
            parameters.Add("AuthorId", ticket.AuthorId);
            parameters.Add("EquipmentId", ticket.EquipmentId);
            parameters.Add("AssigneeId", ticket.AssigneeId);
            parameters.Add("Title", ticket.Title);
            parameters.Add("Description", ticket.Description);
            parameters.Add("Priority", ticket.Priority.ToString()); 
            parameters.Add("Status", ticket.Status.ToString()); 
            parameters.Add("CreatedAt", ticket.CreatedAt);
            //выполняем запрос и забираем одно число (новый id заявки) с помощью ExecuteScalarAsync
            return await connection.ExecuteScalarAsync<int>(sql, parameters);
        }
        //Обновить данные существующей заявки
        public async Task UpdateAsync(Ticket ticket)
        {
            using var connection = _connectionFactory.CreateConnection();
            // SQL-команда: перезаписать поля у заявки с конкретным id
            const string sql = @"
                UPDATE tickets 
                SET assignee_id = @AssigneeId, 
                    title = @Title, 
                    description = @Description, 
                    priority = @Priority, 
                    status = @Status
                WHERE id = @Id";
            //упаковываем обновленные данные в параметры
            var parameters = new DynamicParameters();
            parameters.Add("Id", ticket.Id);
            parameters.Add("AssigneeId", ticket.AssigneeId);
            parameters.Add("Title", ticket.Title);
            parameters.Add("Description", ticket.Description);
            parameters.Add("Priority", ticket.Priority.ToString());
            parameters.Add("Status", ticket.Status.ToString());
            //выполняем команду без ожидания данных в ответ
            await connection.ExecuteAsync(sql, parameters);
        }
        //записать в журнал истории, что у заявки поменялся статус
        public async Task AddStatusHistoryAsync(StatusHistory history)
        {
            using var connection = _connectionFactory.CreateConnection();
            //вставляем запись в таблицу истории изменений
            const string sql = @"
                INSERT INTO ticket_status_history (ticket_id, from_status, to_status, changed_at, changed_by)
                VALUES (@TicketId, @FromStatus, @ToStatus, @ChangedAt, @ChangedBy)";

            var parameters = new DynamicParameters();
            parameters.Add("TicketId", history.TicketId);

            //проверяем: если у заявки был прошлый статус, пишем его текстом.
            //если это самый первый статус при создании — записываем в базу пустоту (null)
            if (history.FromStatus.HasValue)
                parameters.Add("FromStatus", history.FromStatus.Value.ToString());
            else
                parameters.Add("FromStatus", null);

            parameters.Add("ToStatus", history.ToStatus.ToString()); 
            parameters.Add("ChangedAt", history.ChangedAt);
            parameters.Add("ChangedBy", history.ChangedBy);
            //сохраняем запись в базу
            await connection.ExecuteAsync(sql, parameters);
        }
        //Получить всю историю смены статусов для конкретной заявки
        public async Task<IEnumerable<StatusHistory>> GetStatusHistoryAsync(int ticketId)
        {
            using var connection = _connectionFactory.CreateConnection();
            //выбираем все записи истории по номеру заявки и сортируем от самых свежих к старым
            const string sql = @"
                SELECT id as Id, 
                       ticket_id as TicketId, 
                       from_status as FromStatus, 
                       to_status as ToStatus, 
                       changed_at as ChangedAt, 
                       changed_by as ChangedBy
                FROM ticket_status_history 
                WHERE ticket_id = @TicketId
                ORDER BY changed_at DESC";
            //возвращаем список записей
            return await connection.QueryAsync<StatusHistory>(sql, new { TicketId = ticketId });
        }

        //получить вообще все заявки из базы
        public async Task<IEnumerable<Ticket>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            //берем все заявки и сортируем так, чтобы самые новые были сверху
            const string sql = @"
                SELECT id as Id, 
                       author_id as AuthorId, 
                       equipment_id as EquipmentId, 
                       assignee_id as AssigneeId, 
                       title as Title, 
                       description as Description, 
                       priority::text as Priority, 
                       status::text as Status, 
                       created_at as CreatedAt
                FROM tickets 
                ORDER BY created_at DESC";
            //возвращаем весь список заявок
            return await connection.QueryAsync<Ticket>(sql);
        }
        //найти все просроченные заявки
        public async Task<IEnumerable<Ticket>> GetOverdueTicketsAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            //ищем заявки, которые еще НЕ закрыты (не Closed, не Cancelled, не Resolved),
            //и проверяем, не вышло ли время на их решение в зависимости от срочности (priority):
            //Критические — больше 4 часов, Высокие — 8 часов, Обычные — 24 часа, Низкие — 72 часа.
            //Сортируем от самых старых (ASC), чтобы показать самые «горящие» первыми
            const string sql = @"
                SELECT id as Id, 
                       author_id as AuthorId, 
                       equipment_id as EquipmentId, 
                       assignee_id as AssigneeId, 
                       title as Title, 
                       description as Description, 
                       priority::text as Priority, 
                       status::text as Status, 
                       created_at as CreatedAt
                FROM tickets 
                WHERE status NOT IN ('Closed', 'Cancelled', 'Resolved') 
                  AND (
                      (priority = 'Critical' AND NOW() > created_at + interval '4 hours') OR
                      (priority = 'High' AND NOW() > created_at + interval '8 hours') OR
                      (priority = 'Normal' AND NOW() > created_at + interval '24 hours') OR
                      (priority = 'Low' AND NOW() > created_at + interval '72 hours')
                  )
                ORDER BY created_at ASC";
            //возвращаем список просроченных заявок
            return await connection.QueryAsync<Ticket>(sql);
        }
    }
}