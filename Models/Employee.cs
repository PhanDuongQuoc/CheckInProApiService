using System;
using System.Collections.Generic;

namespace CheckInProApiService.Models
{
    public partial class Employee
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public int? DepartmentId { get; set; }

        public string FullName { get; set; } = null!;

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public DateOnly? HireDate { get; set; }

        public string? Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

        public virtual Department? Department { get; set; }

        public virtual User? User { get; set; }
    }
}
