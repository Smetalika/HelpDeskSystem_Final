using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;

namespace HelpDesk.Tests.Unit.Fakes
{
    public class FakeTicketRepository : ITicketRepository
    {
        public List<Ticket> Storage { get; } = new();
        public List<StatusHistory> HistoryStorage { get; } = new();

        public Task<Ticket?> GetByIdAsync(int id)
        {
            var ticket = Storage.FirstOrDefault(t => t.Id == id);
            if (ticket != null)
            {
                ticket.StatusHistory = HistoryStorage.Where(h => h.TicketId == id).ToList();
            }
            return Task.FromResult(ticket);
        }

        public Task<int> CreateAsync(Ticket ticket)
        {
            ticket.Id = Storage.Count + 1;
            Storage.Add(ticket);
            return Task.FromResult(ticket.Id);
        }

        public Task UpdateAsync(Ticket ticket)
        {
            // В фейке данные уже в памяти, обновлять нечего
            return Task.CompletedTask;
        }

        public Task AddStatusHistoryAsync(StatusHistory history)
        {
            HistoryStorage.Add(history);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<StatusHistory>> GetStatusHistoryAsync(int ticketId)
        {
            return Task.FromResult(HistoryStorage.Where(h => h.TicketId == ticketId).AsEnumerable());
        }

        public Task<IEnumerable<Ticket>> GetOverdueTicketsAsync()
        {
            return Task.FromResult(Storage.AsEnumerable());
        }

        public Task<IEnumerable<Ticket>> GetAllAsync()
        {
            return Task.FromResult(Storage.AsEnumerable());
        }
    }
}