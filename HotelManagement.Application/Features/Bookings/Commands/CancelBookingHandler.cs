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
    public class CancelBookingHandler : IRequestHandler<CancelBookingCommand, BaseResult<bool>>
    {
        private readonly IBookingRepository _bookingRepository;

        public CancelBookingHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<BaseResult<bool>> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
        {
            var result = await _bookingRepository.CancelBooking(request.BookingId);

            if (result == false) return new BaseResult<bool> { Success = false, Message = "Failed to cancel booking" };

            return new BaseResult<bool>
            {
                Success = true,
                Message = "booking has been cancelled successfully",
                Data = result
            };
        }
    }
}
