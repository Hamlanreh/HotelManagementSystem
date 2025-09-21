using HotelManagement.Application.Features.Guests.DTOs;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Guests.Commands
{
    public record CreateGuestCommand(CreateGuestDto CreateGuestDto) : IRequest<BaseResult<int>>;
}
