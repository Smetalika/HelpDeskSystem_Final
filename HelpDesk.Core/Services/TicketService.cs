using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Threading.Tasks;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;

namespace HelpDesk.Core.Services
{
    public class TicketService
    {
        private readonly ITicketRepository _ticketRepo;
        private readonly IEmployeeRepository _employeeRepo;
        private readonly StatusTransitionValidator _validator;
        //конструктор, сюда передаются репозитории и валидатор
        public TicketService(ITicketRepository ticketRepo, IEmployeeRepository employeeRepo, StatusTransitionValidator validator)
        {
            _ticketRepo = ticketRepo;
            _employeeRepo = employeeRepo;
            _validator = validator;
        }
        //метод создания заявки
        public async Task<int> CreateTicketAsync(Ticket ticket)
        {
            //проверяем, что заголовок не пустой
            if (string.IsNullOrWhiteSpace(ticket.Title))
            {
                throw new DomainException("Заголовок не может быть пустым.");
            }

            //проверяем длину заголовка
            if (ticket.Title.Length > 200)
            {
                throw new DomainException("Заголовок не может превышать 200 символов.");
            }
            //проверяем длину описания
            if (ticket.Description != null)
            {
                if (ticket.Description.Length > 2000)
                {
                    throw new DomainException("Описание не может превышать 2000 символов.");
                }
            }
            //проверяем что приоритет существует
            //if (!Enum.IsDefined(typeof(Priority), ticket.Priority))
            //{
            //    throw new DomainException("Неизвестный приоритет.");
            //}
            //ставим начальный статус и дату создания
            ticket.Status = Status.New;
            ticket.CreatedAt = DateTimeOffset.UtcNow;
            //сохраняем в базу
            var id = await _ticketRepo.CreateAsync(ticket);
            //записываем в историю что заявка создана
            var history = new StatusHistory();
            history.TicketId = id;
            history.FromStatus = null; //при создании предыдущего статуса нет
            history.ToStatus = Status.New;
            history.ChangedAt = ticket.CreatedAt;
            history.ChangedBy = ticket.AuthorId;
            await _ticketRepo.AddStatusHistoryAsync(history);
            return id;
        }

        //метод смены статуса
        public async Task ChangeStatusAsync(int ticketId, Status newStatus, int changedBy)
        {
            //ищем заявку
            var ticket = await _ticketRepo.GetByIdAsync(ticketId);
            if (ticket == null)
            {
                throw new NotFoundException("Заявка с ID " + ticketId + " не найдена.");
            }
            //проверяем, можно ли делать такой переход
            if (!_validator.IsTransitionAllowed(ticket.Status, newStatus))
            {
                throw new DomainException("Недопустимый переход статуса: " + ticket.Status + " -> " + newStatus);
            }
            var oldStatus = ticket.Status;
            //меняем статус и сохраняем
            ticket.Status = newStatus;
            await _ticketRepo.UpdateAsync(ticket);
            //записываем в историю
            var history = new StatusHistory();
            history.TicketId = ticketId;
            history.FromStatus = oldStatus;
            history.ToStatus = newStatus;
            history.ChangedAt = DateTimeOffset.UtcNow;
            history.ChangedBy = changedBy;
            await _ticketRepo.AddStatusHistoryAsync(history);
        }

        //метод мягкого удаления сотрудника
        public async Task SoftDeleteEmployeeAsync(int employeeId)
        {
            //ищем сотрудника
            var employee = await _employeeRepo.GetByIdAsync(employeeId);
            if (employee == null)
            {
                throw new NotFoundException("Сотрудник с ID " + employeeId + " не найден.");
            }

            //проверяем, есть ли на нем незакрытые заявки
            var allTickets = await _ticketRepo.GetAllAsync();
            int activeCount = 0;

            foreach (var t in allTickets)
            {
                //если он автор или исполнитель, и заявка не закрыта/не отменена
                if (t.AuthorId == employeeId || t.AssigneeId == employeeId)
                {
                    if (t.Status != Status.Closed && t.Status != Status.Cancelled)
                    {
                        activeCount++;
                    }
                }
            }
            //если есть незакрытые заявки - запрещаем удаление
            if (activeCount > 0)
            {
                throw new DomainException("Нельзя удалить сотрудника: на нем висят " + activeCount + " незакрытых заявок.");
            }
            //если проверка пройдена - удаляем
            await _employeeRepo.SoftDeleteAsync(employeeId);
        }
        //метод назначения исполнителя на заявку
        public async Task AssignExecutorAsync(int ticketId, int executorId)
        {
            //ищем заявку
            var ticket = await _ticketRepo.GetByIdAsync(ticketId);
            if (ticket == null)
            {
                throw new NotFoundException("Заявка с ID " + ticketId + " не найдена.");
            }

            //проверяем, что сотрудник существует
            var employee = await _employeeRepo.GetByIdAsync(executorId);
            if (employee == null)
            {
                throw new NotFoundException("Сотрудник с ID " + executorId + " не найден.");
            }

            //назначаем исполнителя
            ticket.AssigneeId = executorId;
            await _ticketRepo.UpdateAsync(ticket);
        }
        //метод получения статистики по заявкам
        public async Task<string> GetStatisticsAsync()
        {
            var allTickets = await _ticketRepo.GetAllAsync();

            int total = 0;
            int newCount = 0;
            int inProgressCount = 0;
            int resolvedCount = 0;
            int closedCount = 0;
            int cancelledCount = 0;

            foreach (var t in allTickets)
            {
                total++;
                if (t.Status == Status.New)
                {
                    newCount++;
                }
                else if (t.Status == Status.InProgress)
                {
                    inProgressCount++;
                }
                else if (t.Status == Status.Resolved)
                {
                    resolvedCount++;
                }
                else if (t.Status == Status.Closed)
                {
                    closedCount++;
                }
                else if (t.Status == Status.Cancelled)
                {
                    cancelledCount++;
                }
            }

            string result = "ОТЧЕТ ПО ЗАЯВКАМ\n\n";
            result += "Всего: " + total + "\n";
            result += "Новые (New): " + newCount + "\n";
            result += "В работе (InProgress): " + inProgressCount + "\n";
            result += "Решены (Resolved): " + resolvedCount + "\n";
            result += "Закрыты (Closed): " + closedCount + "\n";
            result += "Отменены (Cancelled): " + cancelledCount + "\n";

            return result;
        }
    }
}

