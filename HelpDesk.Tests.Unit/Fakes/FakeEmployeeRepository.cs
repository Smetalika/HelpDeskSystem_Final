using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Tests.Unit.Fakes
{
    public class FakeEmployeeRepository : IEmployeeRepository
    {
        public List<Employee> Storage { get; } = new();

        public Task<Employee?> GetByIdAsync(int id)
        {
            return Task.FromResult(Storage.FirstOrDefault(e => e.Id == id));
        }

        public Task SoftDeleteAsync(int id)
        {
            var emp = Storage.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                emp.IsDeleted = true;
            }
            return Task.CompletedTask;
        }
    }
}
