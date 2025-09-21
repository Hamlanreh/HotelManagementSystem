using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Enums;
using HotelManagement.Infrastructure.Persistence.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Infrastructure.Persistence.Repositories
{
    public class GuestRepository : IGuestRepository
    {
        private readonly IDataAccess _dataAccess;

        public GuestRepository(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<int> AddAsync(Guest entity)
        {
            var result = await _dataAccess.SaveDataAsync("spGuests_Create", entity, SqlCommandType.StoredProcedure);
            return result ? 1 : 0;
        }

        public async Task<Guest?> GetByEmailAsync(string email)
        {
            var parameters = new { Email = email };
            var result = await _dataAccess.LoadDataAsync<object, Guest>("spGuests_GetGuestByEmail", parameters, SqlCommandType.StoredProcedure);
            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<Guest>> GetGuestsWithBookingsAsync()
        {
            return await _dataAccess.LoadDataAsync<object, Guest>("spGuests_GetGuestsWithBookings", null, SqlCommandType.StoredProcedure);
        }
    }
}
