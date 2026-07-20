namespace CheckInProApiService.DTOs.EmployeeDTO
{
    public class CreateEmployeeRequest
    {
        public int? UserId { get; set; }

        public int? DepartmentId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public DateOnly? HireDate { get; set; }
    }
}

