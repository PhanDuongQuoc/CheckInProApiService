using CheckInProApiService.Models;

namespace CheckInProApiService.Interfaces.IUser
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<Role?> GetRoleByIdAsync(int roleId);
        Task AddAsync(User user);
        Task UpdateAsync(User user);
    }
}

