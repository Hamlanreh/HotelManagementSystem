using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Interfaces.Repositories
{
    public interface IRepository<T>
    {
        Task<int> AddAsync(T entity);
        //Task<T?> GetByIdAsync(int id);
        //Task<IEnumerable<T>> GetAllAsync();
        //Task<bool> UpdateAsync(T entity);
        //Task<bool> DeleteAsync(int id);
    }
}
