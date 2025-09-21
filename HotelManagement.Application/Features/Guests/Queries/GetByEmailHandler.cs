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
    public class GetByEmailHandler : IRequestHandler<GetByEmailQuery, BaseResult<Guest>>
    {
        private readonly IGuestRepository _guestRepository;

        public GetByEmailHandler(IGuestRepository guestRepository)
        {
            _guestRepository = guestRepository;
        }

        public async Task<BaseResult<Guest>> Handle(GetByEmailQuery request, CancellationToken cancellationToken)
        {
            var result = await _guestRepository.GetByEmailAsync(request.Email);

            if (result == null)
            {
                return new BaseResult<Guest>
                {
                    Success = false,
                    Message = "Guest types not found"
                };
            }

            return new BaseResult<Guest>
            {
                Success = true,
                Message = "Guest fetched successfully",
                Data = result
            };
        }
    }
}
