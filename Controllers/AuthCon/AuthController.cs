using CheckInProApiService.DTOs.AuthDTO;
using CheckInProApiService.Interfaces.IAuth;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost("login")]
        public async Task<IActionResult> login(LoginRequest request)
        {
            var login = await _service.LoginAsync(request);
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
                    message = "Email hoáº·c máº­t kháº©u khÃ´ng Ä‘Ãºng!"
                });
            }
            return Ok(new{register, message = "ÄÄƒng nháº­p thÃ nh cÃ´ng!"});
        }

    }
}

