using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Bookings.Commands
{
    public class CheckInGuestHandler : IRequestHandler<CheckInGuestCommand, BaseResult<bool>>
    {
        private readonly IBookingRepository _bookingRepository;

        public CheckInGuestHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<BaseResult<bool>> Handle(CheckInGuestCommand request, CancellationToken cancellationToken)
        {
            var result = await _bookingRepository.CheckInGuest(request.BookingId);

            if (result == false) return new BaseResult<bool> { Success = false, Message = "Failed to checkin booking" };

            return new BaseResult<bool>
            {
                Success = true,
                Message = "Guest checked in created successfully",
                Data = result
            };
        }
    }
}

