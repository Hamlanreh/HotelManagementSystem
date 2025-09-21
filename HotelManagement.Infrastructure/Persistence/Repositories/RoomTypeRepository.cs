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
    public class RoomTypeRepository : IRoomTypeRepository
    {
        private readonly IDataAccess _dataAccess;

        public RoomTypeRepository(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<int> AddAsync(RoomType roomType)
        {
            return await _dataAccess.SaveDataWithReturnAsync<RoomType, int>("spRoomTypes_Create", 
                                                                            roomType,
                                                                            SqlCommandType.StoredProcedure);
        }

        public async Task<IEnumerable<RoomType>> GetAvailableRoomTypesAsync()
        {
            return await _dataAccess.LoadDataAsync<object, RoomType>("spRoomTypes_GetAvailableRoomTypes",
                                                                     null,
                                                                     SqlCommandType.StoredProcedure);
        }
    }
}
