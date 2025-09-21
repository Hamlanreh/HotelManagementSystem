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
    public class GetBookingsByRoomHandler : IRequestHandler<GetBookingsByRoomQuery, BaseResult<IEnumerable<Booking>>>
    {
        private readonly IBookingRepository _bookingRepository;

        public GetBookingsByRoomHandler(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }
        
        public async Task<BaseResult<IEnumerable<Booking>>> Handle(GetBookingsByRoomQuery request, CancellationToken cancellationToken)
        {
            var result = await _bookingRepository.GetBookingsByRoomAsync(request.RoomId);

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

