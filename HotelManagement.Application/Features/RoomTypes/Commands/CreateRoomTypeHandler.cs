using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.RoomTypes.Commands
{
    public class CreateRoomTypeHandler : IRequestHandler<CreateRoomTypeCommand, BaseResult<int>>
    {
        private readonly IRoomTypeRepository _roomTypeRepository;

        public CreateRoomTypeHandler(IRoomTypeRepository roomTypeRepository) 
        {
            _roomTypeRepository = roomTypeRepository;
        }

        public async Task<BaseResult<int>> Handle(CreateRoomTypeCommand request, CancellationToken cancellationToken)
        {
            // Map DTO to Domain entity
            RoomType roomTypeEntity = new RoomType
            {
                Title = request.RoomTypeDto.Title,
                Description = request.RoomTypeDto.Description,
                PricePerNight = request.RoomTypeDto.PricePerNight
            };

            var result = await _roomTypeRepository.AddAsync(roomTypeEntity);

            if (result == 0) return new BaseResult<int> { Success = false, Message = "Roomtype failed to create" };

            return new BaseResult<int>
                {
                    Success = true, 
                    Message = "Roomtype created successfully",
                    Data = result
                };
        }
    }
}
