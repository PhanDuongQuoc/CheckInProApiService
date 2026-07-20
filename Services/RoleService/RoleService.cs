using CheckInProApiService.DTOs.RoleDTO;
using CheckInProApiService.Interfaces.IRole;
using CheckInProApiService.Models;

namespace CheckInProApiService.Services.RoleService
{
    public class RoleService : IRoleService
    {

        private readonly IRoleRepository _repos;
    
        public RoleService(IRoleRepository repos)
        {
            _repos = repos;
        }

        public async Task<Role?> CreateAsync(CreateRoleRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                return null;
            }

            var roleExists = await _repos.GetByNameAsync(request.Name.Trim());
            if (roleExists != null)
            {
                return null;
            }

            var role = new Role
            {
                Name = request.Name.Trim(),
                Description = request.Description?.Trim()
            };

            await _repos.AddAsync(role);
            return role;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var role = await _repos.GetByIdAsync(id);
            if (role == null)
            {
                return false;
            }

            var roleInUse = await _repos.IsRoleInUseAsync(id);
            if (roleInUse)
            {
                return false;
            }

            await _repos.DeleteAsync(role);
            return true;
        }

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            var roles = await _repos.GetAllAsync();
            return roles;
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            var role = await _repos.GetByIdAsync(id);
            return role;
        }

        public async Task<Role?> UpdateAsync(int id, UpdateRoleRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                return null;
            }

            var role = await _repos.GetByIdAsync(id);
            if (role == null)
            {
                return null;
            }

            var roleExists = await _repos.GetByNameAsync(request.Name.Trim());
            if (roleExists != null && roleExists.Id != id)
            {
                return null;
            }

            role.Name = request.Name.Trim();
            role.Description = request.Description?.Trim();

            await _repos.UpdateAsync(role);
            return role;
        }

    }
}

