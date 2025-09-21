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
    public class LoginHandler : IRequestHandler<LoginCommand, BaseResult<string>>
    {
        private readonly IAuthenticationService _authSerevice;

        public LoginHandler(IAuthenticationService authSerevice)
        {
            _authSerevice = authSerevice;
        }

        public async Task<BaseResult<string>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var result = await _authSerevice.LoginAsync(request.LoginDto);

            if (result == "" || result == null) return new BaseResult<string> { Success = false, Message = "Failed to login" };

            return new BaseResult<string>
            {
                Success = true,
                Message = $"staff {request.LoginDto.Email} logged in successfully",
                Data = result
            };
        }
    }
}
