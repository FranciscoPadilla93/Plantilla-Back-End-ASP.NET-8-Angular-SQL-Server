using Business.Services;
using Entities.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api_plantilla.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User request)
        {
            if (string.IsNullOrWhiteSpace(request.loginUser) || string.IsNullOrWhiteSpace(request.PasswordHash))
                return BadRequest(new { success = false, message = "Email y contraseña son requeridos." });

            var response = await _authService.LoginAsync(request.loginUser, request.PasswordHash);

            if (!response.Success)
                return Unauthorized(response);

            return Ok(response);
        }
    }
}
