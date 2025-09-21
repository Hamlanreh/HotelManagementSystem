using HotelManagement.Application.Features.RoomTypes.DTOs;
using HotelManagement.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.RoomTypes.Commands
{
    public record CreateRoomTypeCommand(CreateRoomTypeDto RoomTypeDto) : IRequest<BaseResult<int>>;
}
