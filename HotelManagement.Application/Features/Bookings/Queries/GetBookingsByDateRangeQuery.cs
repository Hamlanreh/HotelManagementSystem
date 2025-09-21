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
    public record GetBookingsByDateRangeQuery(DateTime StartDate, DateTime EndDate) : IRequest<BaseResult<IEnumerable<Booking>>>;
}
