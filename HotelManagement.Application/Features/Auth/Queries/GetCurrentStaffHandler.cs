using HotelManagement.Application.Features.Auth.DTOs;
using HotelManagement.Application.Interfaces.Services;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Auth.Queries
{
    public class GetCurrentStaffHandler : IRequestHandler<GetCurrentStaffQuery, BaseResult<StaffDto?>>
    {
        private readonly IAuthenticationService _authSerevice;

        public GetCurrentStaffHandler(IAuthenticationService authSerevice)
        {
            _authSerevice = authSerevice;
        }

        public async Task<BaseResult<StaffDto?>> Handle(GetCurrentStaffQuery request, CancellationToken cancellationToken)
        {
            var result = await _authSerevice.GetCurrentStaff(request.Id);

            if (result == null) return new BaseResult<StaffDto?> { Success = false, Message = "Staff does not exist" };

            var currentStaff = new StaffDto
            {
                Id = result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                Email = result.Email,
                Role = result.Role
            };

            return new BaseResult<StaffDto?>
            {
                Success = true,
                Message = $"staff {result.Id} is the current!",
                Data = currentStaff
            };
        }
    }
}
