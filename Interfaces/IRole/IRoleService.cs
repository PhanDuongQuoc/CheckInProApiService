using CheckInProApiService.DTOs.RoleDTO;
using CheckInProApiService.Models;

namespace CheckInProApiService.Interfaces.IRole
{
    public interface IRoleService
    {
        Task<IEnumerable<Role>> GetAllAsync();
        Task<Role?> GetByIdAsync(int id);
        Task<Role?> CreateAsync(CreateRoleRequest request);
        Task<Role?> UpdateAsync(int id, UpdateRoleRequest request);
        Task<bool> DeleteAsync(int id);
    }
}

