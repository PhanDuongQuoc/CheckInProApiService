using CheckInProApiService.Interfaces.IDepartment;
using CheckInProApiService.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckInProApiService.Repositories.DepartmentRepository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly CheckinprodbContext _context;

        public DepartmentRepository(CheckinprodbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Department department)
        {
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Department department)
        {
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            var departments = await _context.Departments.ToListAsync();
            return departments;
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            var department = await _context.Departments.FirstOrDefaultAsync(department => department.Id == id);
            return department;
        }

        public async Task<Department?> GetByNameAsync(string name)
        {
            var department = await _context.Departments.FirstOrDefaultAsync(department => department.Name.Equals(name));
            return department;
        }

        public async Task<bool> IsDepartmentInUseAsync(int departmentId)
        {
            var isUsed = await _context.Employees.AnyAsync(employee => employee.DepartmentId == departmentId);
            return isUsed;
        }

        public async Task UpdateAsync(Department department)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
        }
    }
}

