using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading.Tasks;
using HelpDesk.Core.Models;

namespace HelpDesk.Core.Interfaces
{
    public interface ITicketRepository
    {
        Task<Ticket?> GetByIdAsync(int id);
        Task<int> CreateAsync(Ticket ticket);
        Task UpdateAsync(Ticket ticket);
        Task AddStatusHistoryAsync(StatusHistory history);
        Task<IEnumerable<StatusHistory>> GetStatusHistoryAsync(int ticketId);
        Task<IEnumerable<Ticket>> GetOverdueTicketsAsync();
        Task<IEnumerable<Ticket>> GetAllAsync();
    }
}
