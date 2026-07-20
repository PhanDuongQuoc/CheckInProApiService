using CheckInProApiService.DTOs.AuthDTO;

namespace CheckInProApiService.Interfaces.IAuth
{
    public interface IAuthService
    {
        Task<RegisterResponse?> RegisterAsync(RegisterRequest request);
        Task<LoginResponse?> LoginAsync(LoginRequest request);

    }
}

