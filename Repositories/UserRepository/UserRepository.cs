using CheckInProApiService.Interfaces.IUser;
using CheckInProApiService.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckInProApiService.Repositories.UserRepository
{
    public class UserRepository : IUserRepository
    {
        private readonly CheckinprodbContext _context;

        public UserRepository(CheckinprodbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            var users = await _context.Users
                .Include(user => user.Role)
                .ToListAsync();

            return users;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var user = await _context.Users
                .Include(user => user.Role)
                .FirstOrDefaultAsync(user => user.Email != null && user.Email.Equals(email));

            return user;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            var user = await _context.Users
                .Include(user => user.Role)
                .FirstOrDefaultAsync(user => user.Id == id);

            return user;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            var user = await _context.Users
                .Include(user => user.Role)
                .FirstOrDefaultAsync(user => user.Username.Equals(username));

            return user;
        }

        public async Task<Role?> GetRoleByIdAsync(int roleId)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(role => role.Id == roleId);
            return role;
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}

