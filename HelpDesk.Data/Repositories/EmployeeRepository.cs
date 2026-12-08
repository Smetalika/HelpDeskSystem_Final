using Dapper;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;

namespace HelpDesk.Data.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public EmployeeRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "SELECT id as Id, full_name as FullName, position_id as PositionId, department_id as DepartmentId, is_deleted as IsDeleted FROM employees WHERE id = @Id";
            return await connection.QuerySingleOrDefaultAsync<Employee>(sql, new { Id = id });
        }

        public async Task SoftDeleteAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "UPDATE employees SET is_deleted = true WHERE id = @Id";
            await connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "SELECT id as Id, full_name as FullName, position_id as PositionId, department_id as DepartmentId, is_deleted as IsDeleted FROM employees WHERE is_deleted = false ORDER BY full_name";
            return await connection.QueryAsync<Employee>(sql);
        }
    }
}