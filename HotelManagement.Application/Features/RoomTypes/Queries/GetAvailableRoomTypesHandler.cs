using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.RoomTypes.Queries
{
    public class GetAvailableRoomTypesHandler : IRequestHandler<GetAvailableRoomTypesQuery, BaseResult<IEnumerable<RoomType>>>
    {
        private readonly IRoomTypeRepository _roomTypeRepository;

        public GetAvailableRoomTypesHandler(IRoomTypeRepository roomTypeRepository)
        {
            _roomTypeRepository = roomTypeRepository;
        }

        public async Task<BaseResult<IEnumerable<RoomType>>> Handle(GetAvailableRoomTypesQuery request, CancellationToken cancellationToken)
        {
            var result = await _roomTypeRepository.GetAvailableRoomTypesAsync();

            if (result == null)
            {
                return new BaseResult<IEnumerable<RoomType>>
                {
                    Success = false,
                    Message = "Room types not found"
                };
            }

            return new BaseResult<IEnumerable<RoomType>>
            {
                Success = true,
                Message = "Room types fetched successfully",
                Data = result
            };
        }
    }
}
