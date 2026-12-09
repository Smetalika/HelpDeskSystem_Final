using Dapper;
using HelpDesk.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Data.Repositories
{
    public class DirectoryRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public DirectoryRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        //получаем все отделы
        public async Task<IEnumerable<Department>> GetDepartmentsAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "SELECT id as Id, name as Name FROM departments ORDER BY name";
            return await connection.QueryAsync<Department>(sql);
        }

        //получаем все должности
        public async Task<IEnumerable<Position>> GetPositionsAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "SELECT id as Id, name as Name FROM positions ORDER BY name";
            return await connection.QueryAsync<Position>(sql);
        }
    }
}
