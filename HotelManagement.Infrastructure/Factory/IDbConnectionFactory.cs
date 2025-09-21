using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Infrastructure.Factory
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
        string GetConnectionString(string connectionString);
    }
}
