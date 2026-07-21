using CheckInProApiService.Interfaces.IAuth;
using CheckInProApiService.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckInProApiService.Repositories.AuthRepository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly CheckinprodbContext _context;
        public AuthRepository(CheckinprodbContext context)
        {
            _context = context;
        }
        public async Task CreateUserAsync(User user)
        {
            await _context.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<Role?> GetRoleByNameAsync(string name)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(s => s.Name.Equals(name));
            return role;
        }


        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var user = await _context.Users.Include(s => s.Role).FirstOrDefaultAsync(s => s.Email.Equals(email));
            return user;
        }


        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var user = await _context.Users.Include(s => s.Role).FirstOrDefaultAsync(s => s.Username.Equals(username));
            return user;
        }

        public async Task UpdateChangePasswordAsync(int userId, string NewPassword)
        {
            var user = await _context.Users.Include(s => s.Role).FirstOrDefaultAsync(s => s.Id == userId);
            if (user != null)
            {
                user.PasswordHash = NewPassword;
            }
            await _context.SaveChangesAsync();
        }


        public async Task UpdateLastLoginAsync(int userId)
        {
            var user = await _context.Users.Include(s => s.Role).FirstOrDefaultAsync(s => s.Id == userId);
            if (user != null)
            {
                user.LastLogin = DateTime.Now;
            }
            await _context.SaveChangesAsync();
        }

    }

}