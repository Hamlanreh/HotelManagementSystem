using HotelManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Infrastructure.Persistence.DataAccess
{
    public interface IDataAccess
    {
        Task<IEnumerable<TResult>> LoadDataAsync<TParams, TResult>(string sqlStatement,
                                                                   TParams parameters,
                                                                   SqlCommandType commandType);
        Task<bool> SaveDataAsync<TParams>(string sqlStatement,
                                          TParams parameters,
                                          SqlCommandType commandType);

        Task<TResult> SaveDataWithReturnAsync<TParams, TResult>(string sqlStatement,
                                                                TParams parameters,
                                                                SqlCommandType commandType);
    }
}
