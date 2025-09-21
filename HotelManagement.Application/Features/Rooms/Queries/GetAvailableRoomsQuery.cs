using HotelManagement.Application.Features.Rooms.DTOs;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Rooms.Queries
{
    public record GetAvailableRoomsQuery(AvailableRoomsDto AvailableRoomsDto) : IRequest<BaseResult<IEnumerable<Room>>>;
}
