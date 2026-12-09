using Dapper;
using HelpDesk.Core.Interfaces;
using HelpDesk.Core.Models;

namespace HelpDesk.Data.Repositories
{
    public class EquipmentRepository : IEquipmentRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        //конструктор, сюда передается фабрика подключений
        public EquipmentRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        //получить все неудаленное оборудование
        public async Task<IEnumerable<Equipment>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT id as Id, inventory_number as InventoryNumber, name as Name, department_id as DepartmentId, is_deleted as IsDeleted FROM equipment WHERE is_deleted = false ORDER BY name";

            var equipment = await connection.QueryAsync<Equipment>(sql);
            return equipment;
        }

        //добавить новое оборудование
        public async Task<int> CreateAsync(Equipment equipment)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "INSERT INTO equipment (inventory_number, name, department_id, is_deleted) VALUES (@InventoryNumber, @Name, @DepartmentId, false) RETURNING id";

            int newId = await connection.ExecuteScalarAsync<int>(sql, equipment);
            return newId;
        }

        //мягкое удаление оборудования
        public async Task SoftDeleteAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "UPDATE equipment SET is_deleted = true WHERE id = @Id";

            await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}