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
    public record GetRoomsByTypeQuery(int RoomTypeId) : IRequest<BaseResult<IEnumerable<Room>>>;
}
