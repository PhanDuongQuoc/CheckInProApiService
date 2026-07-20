using CheckInProApiService.DTOs.DepartmentDTO;
using CheckInProApiService.Models;

namespace CheckInProApiService.Interfaces.IDepartment
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department?> GetByIdAsync(int id);
        Task<Department?> CreateAsync(CreateDepartmentRequest request);
        Task<Department?> UpdateAsync(int id, UpdateDepartmentRequest request);
        Task<bool> DeleteAsync(int id);
    }
}

