using HotelManagement.Application.Features.Auth.DTOs;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Auth.Commands
{
    public record RegisterCommand(RegisterDto RegisterDto) : IRequest<BaseResult<bool>>;
}
