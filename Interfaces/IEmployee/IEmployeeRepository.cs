using CheckInProApiService.Models;

namespace CheckInProApiService.Interfaces.IEmployee
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee?> GetByUserIdAsync(int userId);
        Task<Department?> GetDepartmentByIdAsync(int departmentId);
        Task<User?> GetUserByIdAsync(int userId);
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
    }
}

