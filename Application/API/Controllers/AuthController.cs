using Application.Application.DTOs.Auth;
using Application.Application.Handlers;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase  //Controller is used when you want to return views, while ControllerBase is used for APIs that return data. Since this is an API controller, we use ControllerBase.
    {
        private readonly AuthHandler _handler;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AuthHandler handler, ILogger<AuthController> logger)
        {
            _handler = handler;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            _logger.LogInformation("Login called");
            return Ok(await _handler.Login(request));
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Register called");
            return Ok(await _handler.Register(request));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnly()
        {
            return Ok("Admin access granted");
        }

        [Authorize]
        [HttpGet("check-role")]
        public IActionResult CheckRole()
        {
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            return Ok(role);
        }
    }
}
