using HotelManagement.Application.Features.Bookings.DTOs;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Bookings.Commands
{
    public record CreateBookingCommand(CreateBookingDto CreateBookingDto) : IRequest<BaseResult<int>>;
}
