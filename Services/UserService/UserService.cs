using CheckInProApiService.DTOs.UserDTO;
using CheckInProApiService.Helpers;
using CheckInProApiService.Interfaces.IUser;
using CheckInProApiService.Models;

namespace CheckInProApiService.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repos;

        public UserService(IUserRepository repos)
        {
            _repos = repos;
        }

        public async Task<UserResponse?> CreateAsync(CreateUserRequest request)
        {
            if (request == null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return null;
            }

            var usernameExists = await _repos.GetByUsernameAsync(request.Username.Trim());
            if (usernameExists != null)
            {
                return null;
            }

            var emailExists = await _repos.GetByEmailAsync(request.Email.Trim());
            if (emailExists != null)
            {
                return null;
            }

            var role = await _repos.GetRoleByIdAsync(request.RoleId);
            if (role == null)
            {
                return null;
            }

            var user = new User
            {
                Username = request.Username.Trim(),
                Email = request.Email.Trim(),
                PasswordHash = PasswordHelper.Hash(request.Password.Trim()),
                RoleId = request.RoleId,
                IsActive = true
            };

            await _repos.AddAsync(user);

            var createdUser = await _repos.GetByIdAsync(user.Id);
            return MapToResponse(createdUser);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _repos.GetByIdAsync(id);
            if (user == null)
            {
                return false;
            }

            user.IsActive = false;
            await _repos.UpdateAsync(user);

            return true;
        }

        public async Task<IEnumerable<UserResponse>> GetAllAsync()
        {
            var users = await _repos.GetAllAsync();
            return users.Select(user => MapToResponse(user)!);
        }

        public async Task<UserResponse?> GetByIdAsync(int id)
        {
            var user = await _repos.GetByIdAsync(id);
            return MapToResponse(user);
        }

        public async Task<UserResponse?> UpdateAsync(int id, UpdateUserRequest request)
        {
            if (request == null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Email))
            {
                return null;
            }

            var user = await _repos.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }

            var usernameExists = await _repos.GetByUsernameAsync(request.Username.Trim());
            if (usernameExists != null && usernameExists.Id != id)
            {
                return null;
            }

            var emailExists = await _repos.GetByEmailAsync(request.Email.Trim());
            if (emailExists != null && emailExists.Id != id)
            {
                return null;
            }

            var role = await _repos.GetRoleByIdAsync(request.RoleId);
            if (role == null)
            {
                return null;
            }

            user.Username = request.Username.Trim();
            user.Email = request.Email.Trim();
            user.RoleId = request.RoleId;

            if (string.IsNullOrWhiteSpace(request.Password) == false)
            {
                user.PasswordHash = PasswordHelper.Hash(request.Password.Trim());
            }

            await _repos.UpdateAsync(user);

            var updatedUser = await _repos.GetByIdAsync(id);
            return MapToResponse(updatedUser);
        }

        private static UserResponse? MapToResponse(User? user)
        {
            if (user == null)
            {
                return null;
            }

            return new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role?.Name,
                IsActive = user.IsActive,
                LastLogin = user.LastLogin,
                CreatedAt = user.CreatedAt
            };
        }
    }
}

