using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Rooms.Queries
{
    public class GetAvailableRoomsHandler : IRequestHandler<GetAvailableRoomsQuery, BaseResult<IEnumerable<Room>>>
    {
        private readonly IRoomRepository _roomRepository;

        public GetAvailableRoomsHandler(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<BaseResult<IEnumerable<Room>>> Handle(GetAvailableRoomsQuery request, CancellationToken cancellationToken)
        {
            var result = await _roomRepository.GetAvailableRoomsAsync(request.AvailableRoomsDto.CheckIn, request.AvailableRoomsDto.CheckOut);

            if (result == null)
            {
                return new BaseResult<IEnumerable<Room>>
                {
                    Success = false,
                    Message = "Room types not found"
                };
            }

            return new BaseResult<IEnumerable<Room>>
            {
                Success = true,
                Message = "Room types fetched successfully",
                Data = result
            };
        }
    }
}
