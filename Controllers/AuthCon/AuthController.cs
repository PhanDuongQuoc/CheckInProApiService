using CheckInProApiService.DTOs.AuthDTO;
using CheckInProApiService.Interfaces.IAuth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CheckInProApiService.Controllers.AuthCon
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(string email, ChangePasswordRequest request)
        {
            var tokenEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var changePassword = await _service.ChangePasswordAsync(tokenEmail ?? string.Empty, email, request);

            if (!changePassword.Success)
            {
                return BadRequest(changePassword);
            }

            return Ok(changePassword);
        }

        [HttpPost("login")]
        public async Task<IActionResult> login(LoginRequest request)
        {
            var login = await _service.LoginAsync(request);

            if (login == null)
            {
                return Unauthorized(new
                {
                    message = "Email hoac mat khau khong dung!"
                });
            }

            return Ok(login);
        }

        [HttpPost("register")]
        public async Task<IActionResult> register(RegisterRequest request)
        {
            var register = await _service.RegisterAsync(request);
            if (register == null)
            {
                return Unauthorized(
                new
                {
                    message = "Email hoac mat khau khong dung!"
                });
            }

            return Ok(new { register, message = "Dang nhap thanh cong!" });
        }
    }
}
