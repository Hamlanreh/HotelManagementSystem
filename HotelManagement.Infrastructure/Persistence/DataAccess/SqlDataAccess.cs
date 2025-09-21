using Dapper;
using HotelManagement.Domain.Enums;
using HotelManagement.Infrastructure.Factory;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Infrastructure.Persistence.DataAccess
{
    public class SqlDataAccess : IDataAccess
    {
        public readonly IDbConnectionFactory _connectionFactory;

        public SqlDataAccess(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // ✅ Used to load data (SELECT queries)
        public async Task<IEnumerable<TResult>> LoadDataAsync<TParams, TResult>(string sqlStatement, TParams parameters, SqlCommandType commandType)
        {
            using IDbConnection connection = _connectionFactory.CreateConnection();

            return await connection.QueryAsync<TResult>(
                sqlStatement,
                parameters,
                commandType: MapCommandType(commandType)
            );
        }

        public async Task<bool> SaveDataAsync<TParams>(string sqlStatement, TParams parameters, SqlCommandType commandType)
        {
            using IDbConnection connection = _connectionFactory.CreateConnection();

            int rowsAffected = await connection.ExecuteAsync(
                sqlStatement,
                parameters,
                commandType: MapCommandType(commandType)
            );

            return rowsAffected > 0;
        }

        public async Task<TResult> SaveDataWithReturnAsync<TParams, TResult>(string sqlStatement, TParams parameters, SqlCommandType commandType)
        {
            using IDbConnection connection = _connectionFactory.CreateConnection();

            var result = await connection.ExecuteScalarAsync<TResult>(sqlStatement, parameters, commandType: MapCommandType(commandType));

            return result;
        }

        private CommandType MapCommandType(SqlCommandType commandType)
        {
            return commandType == SqlCommandType.StoredProcedure ? CommandType.StoredProcedure : CommandType.Text;
        }
    }
}
