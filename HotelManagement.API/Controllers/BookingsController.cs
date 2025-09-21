using HotelManagement.Application.Features.Bookings.Commands;
using HotelManagement.Application.Features.Bookings.DTOs;
using HotelManagement.Application.Features.Bookings.Queries;
using HotelManagement.Domain.Entities;
using HotelManagement.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private ILogger<BookingsController> _logger;

        public BookingsController(IMediator mediator, ILogger<BookingsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }


        [HttpPost]
        public async Task<ActionResult<BaseResult<int>>> CreateBooking([FromBody] CreateBookingDto createBookingDto)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new CreateBookingCommand(createBookingDto));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }


        [HttpPatch("CancelBooking/{bookingId}")]
        public async Task<ActionResult<BaseResult<bool>>> CancelBooking([FromRoute] int bookingId)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new CancelBookingCommand(bookingId));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }


        [HttpPatch("CheckInGuest/{bookingId}")]
        public async Task<ActionResult<BaseResult>> CheckInGuest([FromRoute] int bookingId)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new CheckInGuestCommand(bookingId));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }

        [HttpPatch("CheckOutGuest/{bookingId}")]
        public async Task<ActionResult<BaseResult<bool>>> CheckOutGuest([FromRoute] int bookingId)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new CheckOutGuestCommand(bookingId));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }

        [HttpGet("GetBookingsByDateRange")]
        public async Task<ActionResult<BaseResult<IEnumerable<Booking>>>> GetBookingsByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new GetBookingsByDateRangeQuery(startDate, endDate));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }

        [HttpGet("GetBookingsByGuest/{guestId}")]
        public async Task<ActionResult<BaseResult<IEnumerable<Booking>>>> GetBookingsByGuest([FromRoute] int guestId)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new GetBookingsByGuestQuery(guestId));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }


        [HttpGet("GetBookingsByRoom/{roomId}")]
        public async Task<ActionResult<BaseResult<IEnumerable<Booking>>>> GetBookingsByRoom([FromRoute] int roomId)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new GetBookingsByRoomQuery(roomId));

            if (!result.Success)
            {
                _logger.LogError("");
                return result;
            }

            return result;
        }
    }
}
