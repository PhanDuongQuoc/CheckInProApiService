using CheckInProApiService.Interfaces.IEmployee;
using CheckInProApiService.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckInProApiService.Repositories.EmployeeRepository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly CheckinprodbContext _context;

        public EmployeeRepository(CheckinprodbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task<Department?> GetDepartmentByIdAsync(int departmentId)
        {
            var department = await _context.Departments.FirstOrDefaultAsync(department => department.Id == departmentId);
            return department;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            var employees = await _context.Employees
                .Include(employee => employee.Department)
                .Include(employee => employee.User)
                .ToListAsync();

            return employees;
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            var employee = await _context.Employees
                .Include(employee => employee.Department)
                .Include(employee => employee.User)
                .FirstOrDefaultAsync(employee => employee.Id == id);

            return employee;
        }

        public async Task<Employee?> GetByUserIdAsync(int userId)
        {
            var employee = await _context.Employees
                .Include(employee => employee.Department)
                .Include(employee => employee.User)
                .FirstOrDefaultAsync(employee => employee.UserId == userId);

            return employee;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(user => user.Id == userId);
            return user;
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }
    }
}

