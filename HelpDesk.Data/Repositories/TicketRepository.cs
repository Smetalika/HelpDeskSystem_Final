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

        public async Task<int> CreateAsync(Ticket ticket)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = @"
                INSERT INTO tickets (author_id, equipment_id, assignee_id, title, description, priority, status, created_at)
                VALUES (@AuthorId, @EquipmentId, @AssigneeId, @Title, @Description, @Priority, @Status, @CreatedAt)
                RETURNING id;";

            // Используем DynamicParameters — это самый надежный способ
            var parameters = new DynamicParameters();
            parameters.Add("AuthorId", ticket.AuthorId);
            parameters.Add("EquipmentId", ticket.EquipmentId);
            parameters.Add("AssigneeId", ticket.AssigneeId);
            parameters.Add("Title", ticket.Title);
            parameters.Add("Description", ticket.Description);
            parameters.Add("Priority", ticket.Priority.ToString()); // Строго строка
            parameters.Add("Status", ticket.Status.ToString());     // Строго строка
            parameters.Add("CreatedAt", ticket.CreatedAt);

            return await connection.ExecuteScalarAsync<int>(sql, parameters);
        }

        public async Task UpdateAsync(Ticket ticket)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = @"
                UPDATE tickets 
                SET assignee_id = @AssigneeId, 
                    title = @Title, 
                    description = @Description, 
                    priority = @Priority, 
                    status = @Status
                WHERE id = @Id";

            var parameters = new DynamicParameters();
            parameters.Add("Id", ticket.Id);
            parameters.Add("AssigneeId", ticket.AssigneeId);
            parameters.Add("Title", ticket.Title);
            parameters.Add("Description", ticket.Description);
            parameters.Add("Priority", ticket.Priority.ToString());
            parameters.Add("Status", ticket.Status.ToString());

            await connection.ExecuteAsync(sql, parameters);
        }

        public async Task AddStatusHistoryAsync(StatusHistory history)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = @"
                INSERT INTO ticket_status_history (ticket_id, from_status, to_status, changed_at, changed_by)
                VALUES (@TicketId, @FromStatus, @ToStatus, @ChangedAt, @ChangedBy)";

            var parameters = new DynamicParameters();
            parameters.Add("TicketId", history.TicketId);

            // Внимание: FromStatus может быть null (когда заявка только создается)
            if (history.FromStatus.HasValue)
                parameters.Add("FromStatus", history.FromStatus.Value.ToString());
            else
                parameters.Add("FromStatus", null);

            parameters.Add("ToStatus", history.ToStatus.ToString()); // Передаем как строку!
            parameters.Add("ChangedAt", history.ChangedAt);
            parameters.Add("ChangedBy", history.ChangedBy);

            await connection.ExecuteAsync(sql, parameters);
        }

        public async Task<IEnumerable<StatusHistory>> GetStatusHistoryAsync(int ticketId)
        {
            using var connection = _connectionFactory.CreateConnection();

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

            return await connection.QueryAsync<StatusHistory>(sql, new { TicketId = ticketId });
        }

        // --- ДОБАВЛЕННЫЕ МЕТОДЫ ---

        public async Task<IEnumerable<Ticket>> GetAllAsync()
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
                ORDER BY created_at DESC";

            return await connection.QueryAsync<Ticket>(sql);
        }

        public async Task<IEnumerable<Ticket>> GetOverdueTicketsAsync()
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
                WHERE status NOT IN ('Closed', 'Cancelled', 'Resolved') 
                  AND (
                      (priority = 'Critical' AND NOW() > created_at + interval '4 hours') OR
                      (priority = 'High' AND NOW() > created_at + interval '8 hours') OR
                      (priority = 'Normal' AND NOW() > created_at + interval '24 hours') OR
                      (priority = 'Low' AND NOW() > created_at + interval '72 hours')
                  )
                ORDER BY created_at ASC";

            return await connection.QueryAsync<Ticket>(sql);
        }
    }
}