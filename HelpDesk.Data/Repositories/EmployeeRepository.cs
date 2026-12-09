using Dapper;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;

namespace HelpDesk.Data.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        //конструктор, сюда передается фабрика подключений
        public EmployeeRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        //получить сотрудника по id
        public async Task<Employee?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT id as Id, full_name as FullName, position_id as PositionId, department_id as DepartmentId, is_deleted as IsDeleted FROM employees WHERE id = @Id";

            //возвращаем сотрудника или null, если не нашли
            var employee = await connection.QuerySingleOrDefaultAsync<Employee>(sql, new { Id = id });
            return employee;
        }

        //мягкое удаление сотрудника (ставим флаг is_deleted = true)
        public async Task SoftDeleteAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "UPDATE employees SET is_deleted = true WHERE id = @Id";

            await connection.ExecuteAsync(sql, new { Id = id });
        }

        //получить всех неудаленных сотрудников
        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT id as Id, full_name as FullName, position_id as PositionId, department_id as DepartmentId, is_deleted as IsDeleted FROM employees WHERE is_deleted = false ORDER BY full_name";

            var employees = await connection.QueryAsync<Employee>(sql);
            return employees;
        }

        //добавить нового сотрудника
        public async Task<int> CreateAsync(Employee employee)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "INSERT INTO employees (full_name, position_id, department_id, is_deleted) VALUES (@FullName, @PositionId, @DepartmentId, false) RETURNING id";

            //передаем свойства объекта employee прямо в SQL
            int newId = await connection.ExecuteScalarAsync<int>(sql, employee);
            return newId;
        }
    }
}