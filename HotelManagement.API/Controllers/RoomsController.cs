using HotelManagement.Application.Features.Rooms.Commands;
using HotelManagement.Application.Features.Rooms.DTOs;
using HotelManagement.Application.Features.Rooms.Queries;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<RoomsController> _logger;

        public RoomsController(IMediator mediator, ILogger<RoomsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<BaseResult<int>>> CreateRoom([FromBody] CreateRoomDto createRoomDto)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new CreateRoomCommand(createRoomDto));
            
            if(!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }

        [HttpGet("GetAvailableRooms")]
        public async Task<ActionResult<BaseResult<IEnumerable<Room>>>> GetAvailableRooms([FromQuery] AvailableRoomsDto availableRoomsDto)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new GetAvailableRoomsQuery(availableRoomsDto));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }

        [HttpGet("GetRoomsByType/{roomTypeId}")]
        public async Task<ActionResult<BaseResult<IEnumerable<Room>>>> GetRoomsByType([FromRoute] int roomTypeId)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new GetRoomsByTypeQuery(roomTypeId));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }
    }
}
