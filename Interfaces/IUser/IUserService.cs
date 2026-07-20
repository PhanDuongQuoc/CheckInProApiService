using CheckInProApiService.DTOs.UserDTO;

namespace CheckInProApiService.Interfaces.IUser
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponse>> GetAllAsync();
        Task<UserResponse?> GetByIdAsync(int id);
        Task<UserResponse?> CreateAsync(CreateUserRequest request);
        Task<UserResponse?> UpdateAsync(int id, UpdateUserRequest request);
        Task<bool> DeleteAsync(int id);
    }
}

