using Dapper;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;

namespace HelpDesk.Data.Repositories
{
    public class EquipmentRepository : IEquipmentRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public EquipmentRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Equipment>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "SELECT id as Id, inventory_number as InventoryNumber, name as Name, department_id as DepartmentId, is_deleted as IsDeleted FROM equipment WHERE is_deleted = false ORDER BY name";
            return await connection.QueryAsync<Equipment>(sql);
        }
    }
}