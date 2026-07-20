using CheckInProApiService.DTOs.EmployeeDTO;
using CheckInProApiService.Interfaces.IEmployee;
using CheckInProApiService.Models;

namespace CheckInProApiService.Services.EmployeeService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repos;

        public EmployeeService(IEmployeeRepository repos)
        {
            _repos = repos;
        }

        public async Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FullName))
            {
                return null;
            }

            if (request.DepartmentId.HasValue)
            {
                var department = await _repos.GetDepartmentByIdAsync(request.DepartmentId.Value);
                if (department == null)
                {
                    return null;
                }
            }

            if (request.UserId.HasValue)
            {
                var user = await _repos.GetUserByIdAsync(request.UserId.Value);
                if (user == null)
                {
                    return null;
                }

                var employeeByUser = await _repos.GetByUserIdAsync(request.UserId.Value);
                if (employeeByUser != null)
                {
                    return null;
                }
            }

            var employee = new Employee
            {
                UserId = request.UserId,
                DepartmentId = request.DepartmentId,
                FullName = request.FullName.Trim(),
                Phone = request.Phone?.Trim(),
                Address = request.Address?.Trim(),
                HireDate = request.HireDate,
                Status = "ACTIVE"
            };

            await _repos.AddAsync(employee);

            var createdEmployee = await _repos.GetByIdAsync(employee.Id);
            return MapToResponse(createdEmployee);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _repos.GetByIdAsync(id);
            if (employee == null)
            {
                return false;
            }

            employee.Status = "INACTIVE";
            await _repos.UpdateAsync(employee);

            return true;
        }

        public async Task<IEnumerable<EmployeeResponse>> GetAllAsync()
        {
            var employees = await _repos.GetAllAsync();
            return employees.Select(employee => MapToResponse(employee)!);
        }

        public async Task<EmployeeResponse?> GetByIdAsync(int id)
        {
            var employee = await _repos.GetByIdAsync(id);
            return MapToResponse(employee);
        }

        public async Task<EmployeeResponse?> UpdateAsync(int id, UpdateEmployeeRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FullName))
            {
                return null;
            }

            var employee = await _repos.GetByIdAsync(id);
            if (employee == null)
            {
                return null;
            }

            if (request.DepartmentId.HasValue)
            {
                var department = await _repos.GetDepartmentByIdAsync(request.DepartmentId.Value);
                if (department == null)
                {
                    return null;
                }
            }

            if (request.UserId.HasValue)
            {
                var user = await _repos.GetUserByIdAsync(request.UserId.Value);
                if (user == null)
                {
                    return null;
                }

                var employeeByUser = await _repos.GetByUserIdAsync(request.UserId.Value);
                if (employeeByUser != null && employeeByUser.Id != id)
                {
                    return null;
                }
            }

            employee.UserId = request.UserId;
            employee.DepartmentId = request.DepartmentId;
            employee.FullName = request.FullName.Trim();
            employee.Phone = request.Phone?.Trim();
            employee.Address = request.Address?.Trim();
            employee.HireDate = request.HireDate;

            if (string.IsNullOrWhiteSpace(request.Status) == false)
            {
                employee.Status = request.Status.Trim();
            }

            await _repos.UpdateAsync(employee);

            var updatedEmployee = await _repos.GetByIdAsync(id);
            return MapToResponse(updatedEmployee);
        }

        private static EmployeeResponse? MapToResponse(Employee? employee)
        {
            if (employee == null)
            {
                return null;
            }

            return new EmployeeResponse
            {
                Id = employee.Id,
                UserId = employee.UserId,
                Username = employee.User?.Username,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department?.Name,
                FullName = employee.FullName,
                Phone = employee.Phone,
                Address = employee.Address,
                HireDate = employee.HireDate,
                Status = employee.Status,
                CreatedAt = employee.CreatedAt
            };
        }
    }
}

