using System;
using System.Collections.Generic;

namespace CheckInProApiService.Models
{
    public partial class Attendance
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public DateOnly WorkDate { get; set; }

        public DateTime? CheckIn { get; set; }

        public DateTime? CheckOut { get; set; }

        public string? Status { get; set; }

        public string? Note { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual Employee Employee { get; set; } = null!;
    }
}
