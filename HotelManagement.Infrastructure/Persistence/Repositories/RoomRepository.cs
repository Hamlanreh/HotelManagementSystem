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
    public class RoomRepository : IRoomRepository
    {
        private readonly IDataAccess _dataAccess;

        public RoomRepository(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<int> AddAsync(Room entity)
        {
            var result = await _dataAccess.SaveDataAsync("spRooms_Create", entity, SqlCommandType.StoredProcedure);
            return result ? 1 : 0;
        }

        public async Task<IEnumerable<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut)
        {
            var parameters = new { CheckIn = checkIn, CheckOut = checkOut };
            return await _dataAccess.LoadDataAsync<object, Room>("spRooms_GetAvailableRooms", parameters, SqlCommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Room>> GetRoomsByTypeAsync(int roomTypeId)
        {
            return await _dataAccess.LoadDataAsync<int, Room>("spRooms_GetRoomsByType", roomTypeId, SqlCommandType.StoredProcedure);
        }
    }
}
