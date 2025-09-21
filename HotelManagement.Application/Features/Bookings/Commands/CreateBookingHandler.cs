using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Bookings.Commands
{
    public class CreateBookingHandler : IRequestHandler<CreateBookingCommand, BaseResult<int>>
    {
        private readonly IBookingRepository _bookingRepository;

        public CreateBookingHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<BaseResult<int>> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
        {
            // Map DTO to Domain entity
            Booking guestEntity = new Booking
            {
                GuestId = request.CreateBookingDto.GuestId,
                RoomId = request.CreateBookingDto.RoomId,
                CheckInDate = request.CreateBookingDto.CheckInDate,
                CheckOutDate = request.CreateBookingDto.CheckOutDate,
                Status = request.CreateBookingDto.Status,
                TotalCost = request.CreateBookingDto.TotalCost
            };

            var result = await _bookingRepository.AddAsync(guestEntity);

            if (result == 0) return new BaseResult<int> { Success = false, Message = "Failed to create booking" };

            return new BaseResult<int>
            {
                Success = true,
                Message = "booking created successfully",
                Data = result
            };
        }
    }
}
