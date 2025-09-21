using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Bookings.Queries
{
    public class GetBookingsByGuestHandler : IRequestHandler<GetBookingsByGuestQuery, BaseResult<IEnumerable<Booking>>>
    {
        private readonly IBookingRepository _bookingRepository;

        public GetBookingsByGuestHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<BaseResult<IEnumerable<Booking>>> Handle(GetBookingsByGuestQuery request, CancellationToken cancellationToken)
        {
            var result = await _bookingRepository.GetBookingsByGuestAsync(request.GuestId);

            if (result == null)
            {
                return new BaseResult<IEnumerable<Booking>>
                {
                    Success = false,
                    Message = "Bookings not found"
                };
            }

            return new BaseResult<IEnumerable<Booking>>
            {
                Success = true,
                Message = "Bookings fetched successfully",
                Data = result
            };
        }
    }
}
