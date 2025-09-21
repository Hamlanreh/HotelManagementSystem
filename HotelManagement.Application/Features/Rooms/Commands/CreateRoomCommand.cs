using HotelManagement.Application.Features.Rooms.DTOs;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Rooms.Commands
{
    public record CreateRoomCommand(CreateRoomDto CreateRooomDto) : IRequest<BaseResult<int>>;
}
