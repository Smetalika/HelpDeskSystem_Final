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
        //наш фальшивый список сотрудников (вместо базы данных)
        public List<Employee> Storage { get; } = new();

        //ищем сотрудника по id в списке
        public Task<Employee?> GetByIdAsync(int id)
        {
            //пробегаемся по списку и берем первого, у кого id совпадает
            //если не нашли, вернется null
            var employee = Storage.FirstOrDefault(e => e.Id == id);

            //оборачиваем в Task, так как метод асинхронный
            return Task.FromResult(employee);
        }

        //мягкое удаление сотрудника 
        public Task SoftDeleteAsync(int id)
        {
            //ищем сотрудника по id
            var emp = Storage.FirstOrDefault(e => e.Id == id);

            //если нашли
            if (emp != null)
            {
                //ставим флаг удаления
                emp.IsDeleted = true;
            }

            //ничего не возвращаем, просто говорим, что метод завершен
            return Task.CompletedTask;
        }
        //получить всех сотрудников из фальшивого хранилища
        public Task<IEnumerable<Employee>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Employee>>(Storage);
        }

        //добавить сотрудника в фальшивое хранилище
        public Task<int> CreateAsync(Employee employee)
        {
            //присваиваем новый id (просто длина списка + 1)
            employee.Id = Storage.Count + 1;

            //добавляем в список
            Storage.Add(employee);

            //возвращаем новый id
            return Task.FromResult(employee.Id);
        }
    }
}
