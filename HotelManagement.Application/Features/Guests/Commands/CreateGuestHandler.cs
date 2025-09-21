using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Guests.Commands
{
    public class CreateGuestHandler : IRequestHandler<CreateGuestCommand, BaseResult<int>>
    {
        private readonly IGuestRepository _guestRepository;

        public CreateGuestHandler(IGuestRepository guestRepository)
        {
            _guestRepository = guestRepository;
        }

        public async Task<BaseResult<int>> Handle(CreateGuestCommand request, CancellationToken cancellationToken)
        {
            // Map DTO to Domain entity
            Guest guestEntity = new Guest
            {
                FirstName = request.CreateGuestDto.FirstName,
                LastName = request.CreateGuestDto.LastName,
                Email = request.CreateGuestDto.Email,
                PhoneNumber = request.CreateGuestDto.PhoneNumber
            };

            var result = await _guestRepository.AddAsync(guestEntity);

            if (result == 0) return new BaseResult<int> { Success = false, Message = "Failed to create guest" };

            return new BaseResult<int>
            {
                Success = true,
                Message = "Guest created successfully",
                Data = result
            };
        }
    }
}
