using CheckInProApiService.Models;

namespace CheckInProApiService.Interfaces.IAuth
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User?> GetUserByEmailAsync(string email);
        Task<Role?> GetRoleByNameAsync(string name);
        Task CreateUserAsync(User user);
        Task UpdateLastLoginAsync(int userId);
        Task UpdateChangePasswordAsync(int userId, string NewPassword);
    
    }   
}
