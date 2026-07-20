using CheckInProApiService.DTOs.DepartmentDTO;
using CheckInProApiService.Interfaces.IDepartment;
using CheckInProApiService.Models;

namespace CheckInProApiService.Services.DepartmentService
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repos;

        public DepartmentService(IDepartmentRepository repos)
        {
            _repos = repos;
        }

        public async Task<Department?> CreateAsync(CreateDepartmentRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                return null;
            }

            var departmentExists = await _repos.GetByNameAsync(request.Name.Trim());
            if (departmentExists != null)
            {
                return null;
            }

            var department = new Department
            {
                Name = request.Name.Trim(),
                Description = request.Description?.Trim()
            };

            await _repos.AddAsync(department);
            return department;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _repos.GetByIdAsync(id);
            if (department == null)
            {
                return false;
            }

            var departmentInUse = await _repos.IsDepartmentInUseAsync(id);
            if (departmentInUse)
            {
                return false;
            }

            await _repos.DeleteAsync(department);
            return true;
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            var departments = await _repos.GetAllAsync();
            return departments;
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            var department = await _repos.GetByIdAsync(id);
            return department;
        }

        public async Task<Department?> UpdateAsync(int id, UpdateDepartmentRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
            {
                return null;
            }

            var department = await _repos.GetByIdAsync(id);
            if (department == null)
            {
                return null;
            }

            var departmentExists = await _repos.GetByNameAsync(request.Name.Trim());
            if (departmentExists != null && departmentExists.Id != id)
            {
                return null;
            }

            department.Name = request.Name.Trim();
            department.Description = request.Description?.Trim();

            await _repos.UpdateAsync(department);
            return department;
        }
    }
}

