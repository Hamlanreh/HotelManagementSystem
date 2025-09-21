using HotelManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagement.Application.Features.Rooms.DTOs
{
    public class CreateRoomDto
    {
        public required string RoomNumber { get; set; }
        public int RoomTypeId { get; set; }
        public RoomStatus Status { get; set; }
    }
}
