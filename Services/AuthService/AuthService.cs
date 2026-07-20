using CheckInProApiService.DTOs.AuthDTO;
using CheckInProApiService.Helpers;
using CheckInProApiService.Interfaces.IAuth;
using CheckInProApiService.Models;

namespace CheckInProApiService.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repos;
        private readonly GenerateTokenHelper _tokenHelper;

        public AuthService(IAuthRepository repos, GenerateTokenHelper tokenHelper)
        {
            _repos = repos;
            _tokenHelper = tokenHelper;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            if(request == null)
            {
                return null;
            }
            if(string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password)){
                return null;
            }

            var user = await _repos.GetUserByEmailAsync(request.Email);
            if(user == null)
            {
                return null;
            }


            if(user.IsActive == false)
            {
                return null;
            }

            bool checkPassword = PasswordHelper.Verify(request.Password, user.PasswordHash);
            if(checkPassword == false)
            {
                return null;
            }
        
           await _repos.UpdateLastLoginAsync(user.Id);
            var token  = _tokenHelper.GenerateJwtToken(request.Email,user.Role.Name);
            var loginResponse = new LoginResponse
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role.Name,
                Token = token,
                LastLogin = user.LastLogin
            };

            return loginResponse;

        }

        public async Task<RegisterResponse?> RegisterAsync(RegisterRequest request)
        {
            if (request == null)
            {
                return null;
            }
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return null;
            }

            var role = await _repos.GetRoleByNameAsync("Employee");
            if (role == null)
            {
                return null;
            }

            var passwordHash = PasswordHelper.Hash(request.Password);
            var user = new User
            {
                Username = request.Username,


                Email = request.Email,

                PasswordHash = passwordHash,


                RoleId = role.Id,


                IsActive = true
            };

            await _repos.CreateUserAsync(user);


            return new RegisterResponse
            {

                UserId = user.Id,
                Username = user.Username,
                Message = "Register success !"

            };
        }
    }
}

