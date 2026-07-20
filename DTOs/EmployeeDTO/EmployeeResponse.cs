namespace CheckInProApiService.DTOs.EmployeeDTO
{
    public class EmployeeResponse
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public string? Username { get; set; }

        public int? DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public string? FullName { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public DateOnly? HireDate { get; set; }

        public string? Status { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}

