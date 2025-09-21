using HotelManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Interfaces.Repositories
{
    public interface IGuestRepository : IRepository<Guest>
    {
        Task<Guest?> GetByEmailAsync(string email);
        Task<IEnumerable<Guest>> GetGuestsWithBookingsAsync();
    }
}
