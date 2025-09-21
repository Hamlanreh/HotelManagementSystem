using HotelManagement.Application.Interfaces.Repositories;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Guests.Queries
{
    public class GetGuestsWithBookingsHandler : IRequestHandler<GetGuestsWithBookingsQuery, BaseResult<IEnumerable<Guest>>>
    {
        private readonly IGuestRepository _guestRepository;

        public GetGuestsWithBookingsHandler(IGuestRepository guestRepository)
        {
            _guestRepository = guestRepository;
        }

        public async Task<BaseResult<IEnumerable<Guest>>> Handle(GetGuestsWithBookingsQuery request, CancellationToken cancellationToken)
        {
            var result = await _guestRepository.GetGuestsWithBookingsAsync();

            if (result == null)
            {
                return new BaseResult<IEnumerable<Guest>>
                {
                    Success = false,
                    Message = "Guest types not found"
                };
            }

            return new BaseResult<IEnumerable<Guest>>
            {
                Success = true,
                Message = "Guest fetched successfully",
                Data = result
            };
        }
    }
}
