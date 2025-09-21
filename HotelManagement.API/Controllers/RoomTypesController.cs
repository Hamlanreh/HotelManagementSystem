using HotelManagement.Application.Features.RoomTypes.Commands;
using HotelManagement.Application.Features.RoomTypes.DTOs;
using HotelManagement.Application.Features.RoomTypes.Queries;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<RoomTypesController> _logger;

        public RoomTypesController(IMediator mediator, ILogger<RoomTypesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<ActionResult<BaseResult<int>>> CreateRoomType([FromBody] CreateRoomTypeDto roomTypeDto)
        {
            _logger.LogInformation("Creating room type");
            var result = await _mediator.Send(new CreateRoomTypeCommand(roomTypeDto));

            if (!result.Success)
            {
                _logger.LogError("Room type creation failed.");
                return BadRequest(result);
            }

            return Ok(result);
        }

        //[Authorize(Policy = "StaffAccess")]
        [AllowAnonymous]
        [HttpGet("GetAvailableRoomTypes")]
        public async Task<ActionResult<BaseResult<IEnumerable<RoomType>>>> GetAvailableRoomTypes()
        {
            _logger.LogInformation("Getting available room types");
            var result = await _mediator.Send(new GetAvailableRoomTypesQuery());

            if (!result.Success)
            {
                _logger.LogError("Available room types failed.");
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
