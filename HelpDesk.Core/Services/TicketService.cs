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

        public TicketService(
            ITicketRepository ticketRepo,
            IEmployeeRepository employeeRepo,
            StatusTransitionValidator validator)
        {
            _ticketRepo = ticketRepo;
            _employeeRepo = employeeRepo;
            _validator = validator;
        }

        public async Task<int> CreateTicketAsync(Ticket ticket)
        {
            if (string.IsNullOrWhiteSpace(ticket.Title))
            {
                throw new DomainException("Заголовок не может быть пустым.");
            }    

            if (ticket.Title.Length > 200)
            {
                throw new DomainException("Заголовок не может превышать 200 символов.");

            }

            if (ticket.Description?.Length > 2000)
            {
                throw new DomainException("Описание не может превышать 2000 символов.");
            }

            if (!Enum.IsDefined(typeof(Priority), ticket.Priority))
            {
                throw new DomainException("Неизвестный приоритет.");
            }

            ticket.Status = Status.New;
            ticket.CreatedAt = DateTimeOffset.UtcNow;

            var id = await _ticketRepo.CreateAsync(ticket);

            await _ticketRepo.AddStatusHistoryAsync(new StatusHistory
            {
                TicketId = id,
                FromStatus = null,
                ToStatus = Status.New,
                ChangedAt = ticket.CreatedAt,
                ChangedBy = ticket.AuthorId
            });

            return id;
        }

        public async Task ChangeStatusAsync(int ticketId, Status newStatus, int changedBy)
        {
            var ticket = await _ticketRepo.GetByIdAsync(ticketId);
            if (ticket == null)
            {
                throw new NotFoundException($"Заявка с ID {ticketId} не найдена.");
            }

            if (!_validator.IsTransitionAllowed(ticket.Status, newStatus))
            {
                throw new DomainException($"Недопустимый переход статуса: {ticket.Status} -> {newStatus}.");

            }

            var oldStatus = ticket.Status;

            ticket.Status = newStatus;
            await _ticketRepo.UpdateAsync(ticket);

            await _ticketRepo.AddStatusHistoryAsync(new StatusHistory
            {
                TicketId = ticketId,
                FromStatus = oldStatus, 
                ToStatus = newStatus,
                ChangedAt = DateTimeOffset.UtcNow,
                ChangedBy = changedBy
            });
        }

        public async Task SoftDeleteEmployeeAsync(int employeeId)
        {
            var employee = await _employeeRepo.GetByIdAsync(employeeId);
            if (employee == null)
            {
                throw new NotFoundException($"Сотрудник с ID {employeeId} не найден.");
            }

            //проверка на наличие незакрытых заявок (для TC-15)
            var allTickets = await _ticketRepo.GetAllAsync();
            var activeTickets = allTickets.Where(t => (t.AuthorId == employeeId || t.AssigneeId == employeeId) &&t.Status != Status.Closed &&t.Status != Status.Cancelled).ToList();

            if (activeTickets.Any())
            {
                throw new DomainException("Нельзя удалить сотрудника: у него есть незакрытые заявки.");
            }    
            await _employeeRepo.SoftDeleteAsync(employeeId);
        }
    }
}
