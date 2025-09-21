using HotelManagement.Application.Interfaces.Services;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Auth.Commands
{
    public class RegisterHandler : IRequestHandler<RegisterCommand, BaseResult<bool>>
    {
        private readonly IAuthenticationService _authSerevice;

        public RegisterHandler(IAuthenticationService authSerevice)
        {
            _authSerevice = authSerevice;
        }

        public async Task<BaseResult<bool>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var result = await _authSerevice.RegisterAsync(request.RegisterDto);

            if (result == false) return new BaseResult<bool> { Success = false, Message = "Failed to create staff" };

            return new BaseResult<bool>
            {
                Success = true,
                Message = $"staff {request.RegisterDto.Email} created successfully",
                Data = result
            };
        }
    }
}
