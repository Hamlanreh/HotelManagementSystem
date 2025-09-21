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
    public class CheckOutGuestHandler : IRequestHandler<CheckOutGuestCommand, BaseResult<bool>>
    {
        private readonly IBookingRepository _bookingRepository;

        public CheckOutGuestHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<BaseResult<bool>> Handle(CheckOutGuestCommand request, CancellationToken cancellationToken)
        {
            var result = await _bookingRepository.CheckOutGuest(request.BookingId);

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
