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
    public record GetGuestsWithBookingsQuery() : IRequest<BaseResult<IEnumerable<Guest>>>;
}
