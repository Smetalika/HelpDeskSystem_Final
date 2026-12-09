using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Threading.Tasks;
using HelpDesk.Core.Models;

namespace HelpDesk.Core.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<Employee?> GetByIdAsync(int id);
        Task SoftDeleteAsync(int id);
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<int> CreateAsync(Employee employee);
    }
}
