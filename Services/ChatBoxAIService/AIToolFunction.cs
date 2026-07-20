using System.Text;
using CheckInProApiService.Interfaces.IDepartment;
using CheckInProApiService.Interfaces.IEmployee;
using ToolConfigModel = CheckInProApiService.Models.ToolConfig;


namespace CheckInProApiService.Services.ChatBoxAIService
{
    public class AIToolFunction
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        public AIToolFunction(IEmployeeService employeeService, IDepartmentService departmentService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
        }

        public async Task<string?> GetAIAllEmployeesAsync(string question, ToolConfigModel tools)
        {
            var hasGetAllEmployeesTool = tools.Tools.Any(tool => tool.Name == "get_all_employees");

            if (hasGetAllEmployeesTool == false)
            {
                return null;
            }

            if (question.Contains("danh sách nhân viên", StringComparison.OrdinalIgnoreCase) == false &&
                question.Contains("danh sach nhan vien", StringComparison.OrdinalIgnoreCase) == false)
            {
                return null;
            }

            var employees = await _employeeService.GetAllAsync();

            if (employees.Any() == false)
            {
                return "Khong co nhan vien nao trong he thong.";
            }

            var builder = new StringBuilder();
            builder.AppendLine("Danh sach nhan vien:");

            foreach (var employee in employees)
            {
                builder.Append("ID: ")
                    .Append(employee.Id);

                builder.Append("| Ho Ten: ")
                    .Append(employee.FullName);

                if (string.IsNullOrWhiteSpace(employee.DepartmentName) == false)
                {
                    builder.Append(" | Phong ban: ")
                        .Append(employee.DepartmentName);
                }

                if (string.IsNullOrWhiteSpace(employee.Status) == false)
                {
                    builder.Append(" | Trang thai: ")
                        .Append(employee.Status);
                }

                builder.AppendLine();
            }

            return builder.ToString().Trim();
        }


          public async Task<string?> GetAIAllDepartmentsAsync(string question, ToolConfigModel tools)
        {
            var hasGetAllDepratmentsTool = tools.Tools.Any(tool => tool.Name == "get_all_departments");

            if (hasGetAllDepratmentsTool == false)
            {
                return null;
            }

            if (question.Contains("danh sách phòng ban", StringComparison.OrdinalIgnoreCase) == false &&
                question.Contains("danh sach phong ban", StringComparison.OrdinalIgnoreCase) == false)
            {
                return null;
            }

            var departments = await _departmentService.GetAllAsync();

            if (departments.Any() == false)
            {
                return "Khong co phong ban nao trong he thong.";
            }

            var builder = new StringBuilder();
            builder.AppendLine("Danh sach phong ban:");

            foreach (var department in departments)
            {
                builder.Append("ID: ")
                    .Append(department.Id);

                builder.Append("| Ho Ten: ")
                    .Append(department.Name);

                if (string.IsNullOrWhiteSpace(department.Description) == false)
                {
                    builder.Append(" | Phong ban: ")
                        .Append(department.CreatedAt);
                }


                builder.AppendLine();
            }

            return builder.ToString().Trim();
        }



    }
}