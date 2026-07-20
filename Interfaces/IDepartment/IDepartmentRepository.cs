using CheckInProApiService.Models;

namespace CheckInProApiService.Interfaces.IDepartment
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task<Department?> GetByIdAsync(int id);
        Task<Department?> GetByNameAsync(string name);
        Task AddAsync(Department department);
        Task UpdateAsync(Department department);
        Task DeleteAsync(Department department);
        Task<bool> IsDepartmentInUseAsync(int departmentId);
    }
}

