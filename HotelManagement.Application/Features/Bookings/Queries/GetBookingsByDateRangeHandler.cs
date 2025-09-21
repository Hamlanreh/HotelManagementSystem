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
    public class GetBookingsByDateRangeHandler : IRequestHandler<GetBookingsByDateRangeQuery, BaseResult<IEnumerable<Booking>>>
    {
        private readonly IBookingRepository _bookingRepository;

        public GetBookingsByDateRangeHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<BaseResult<IEnumerable<Booking>>> Handle(GetBookingsByDateRangeQuery request, CancellationToken cancellationToken)
        {
            var result = await _bookingRepository.GetBookingsByDateRangeAsync(request.StartDate, request.EndDate);

            if (result == null)
            {
                return new BaseResult<IEnumerable<Booking>>
                {
                    Success = false,
                    Message = "Guest types not found"
                };
            }

            return new BaseResult<IEnumerable<Booking>>
            {
                Success = true,
                Message = "Guest fetched successfully",
                Data = result
            };
        }
    }
}
