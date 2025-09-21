using HotelManagement.Application.Features.Guests.Commands;
using HotelManagement.Application.Features.Guests.DTOs;
using HotelManagement.Application.Features.Guests.Queries;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace HotelManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<GuestsController> _logger;

        public GuestsController(IMediator mediator, ILogger<GuestsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<BaseResult<int>>> CreateGuest([FromBody] CreateGuestDto createGuestDto)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new CreateGuestCommand(createGuestDto));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }

        [HttpGet("GetByEmail/{email}")]
        public async Task<ActionResult<BaseResult<Guest>>> GetByEmail([FromRoute] string email)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new GetByEmailQuery(email));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }

        [HttpGet("GetGuestsWithBookings")]
        public async Task<ActionResult<BaseResult<IEnumerable<Guest>>>> GetGuestsWithBookings()
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new GetGuestsWithBookingsQuery());

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }
    }
}
