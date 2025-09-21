using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Infrastructure.Factory
{
    public class SqlServerConnectionFactory : IDbConnectionFactory
    {
        private readonly IConfiguration _config;

        public SqlServerConnectionFactory(IConfiguration config)
        {
            _config = config;
        }

        public string GetConnectionString(string connectionString) => _config.GetConnectionString(connectionString);

        public IDbConnection CreateConnection()
        {
            var connectionString = GetConnectionString("SqlServerConnection");
            return new SqlConnection(connectionString);
        }
    }
}
