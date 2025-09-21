using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;

namespace HotelManagement.Application.Features.Rooms.Commands
{
    public class CreateRoomHandler : IRequestHandler<CreateRoomCommand, BaseResult<int>>
    {
        private readonly IRoomRepository _roomRepository;

        public CreateRoomHandler(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<BaseResult<int>> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            // Map DTO to Domain entity
            Room roomEntity = new Room
            {
                RoomNumber = request.CreateRooomDto.RoomNumber,
                RoomTypeId = request.CreateRooomDto.RoomTypeId,
                Status = request.CreateRooomDto.Status
            };

            var result = await _roomRepository.AddAsync(roomEntity);

            if (result == 0) return new BaseResult<int> { Success = false, Message = "Failed to create room" };

            return new BaseResult<int>
            {
                Success = true,
                Message = "Room created successfully",
                Data = result
            };
        }
    }
}
