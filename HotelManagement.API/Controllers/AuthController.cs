using HotelManagement.Application.Features.Auth.Commands;
using HotelManagement.Application.Features.Auth.DTOs;
using HotelManagement.Application.Features.Auth.Queries;
using HotelManagement.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMediator _mediator;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IHttpContextAccessor httpContextAccessor, IMediator mediator, ILogger<AuthController> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _mediator = mediator;
            _logger = logger;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<BaseResult<bool>>> Register([FromBody] RegisterDto registerDto)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new RegisterCommand(registerDto));

            if (!result.Success)
            {
                _logger.LogInformation("");
                return BadRequest(result);
            }

            return Ok(result);
        }


        // POST: api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<BaseResult<string>>> Login([FromBody] LoginDto loginDto)
        {
            _logger.LogInformation("");
            var result = await _mediator.Send(new LoginCommand(loginDto));

            if (!result.Success)
            {
                _logger.LogInformation("");
                return Unauthorized(result);
            }

            return Ok(result);
        }

        // GET: api/auth/me
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<BaseResult<StaffDto?>>> GetCurrentStaff()
        {
            _logger.LogInformation("");

            var user = _httpContextAccessor.HttpContext?.User;
            var staffIdClaim = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _logger.LogWarning($"{staffIdClaim} user ID in token");

            if (string.IsNullOrEmpty(staffIdClaim) || !int.TryParse(staffIdClaim, out var staffId))
            {
                _logger.LogWarning("Invalid or missing user ID in token");
                return BadRequest(new BaseResult
                {
                    Success = false,
                    Message = "Invalid or missing user ID in token"
                });
            }

            var result = await _mediator.Send(new GetCurrentStaffQuery(staffId));

            if (!result.Success)
            {
                _logger.LogInformation("");
                return Unauthorized(result);
            }

            return Ok(result);
        }
    }
}
