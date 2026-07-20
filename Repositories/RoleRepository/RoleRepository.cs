using CheckInProApiService.Interfaces.IRole;
using CheckInProApiService.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckInProApiService.Repositories.RoleRepository
{
    public class RoleRepository : IRoleRepository
    {
        private readonly CheckinprodbContext _context;
        public RoleRepository(CheckinprodbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Role role)
        {
            await _context.AddAsync(role);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Role role)
        {
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            var roles = await _context.Roles.ToListAsync();
            return roles;
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(s => s.Id == id);
            return role;
        }

        public async Task<Role?> GetByNameAsync(string name)
        {
            var role = await _context.Roles.FirstOrDefaultAsync(s=>s.Name.Equals(name));
            return role;
        }

        public async Task<bool> IsRoleInUseAsync(int roleId)
        {
            var isUsed = await _context.Users.AnyAsync(user => user.RoleId == roleId);
            return isUsed;
        }

        public async Task UpdateAsync(Role role)
        {
            _context.Roles.Update(role);
            await _context.SaveChangesAsync();
        }

    }
}

