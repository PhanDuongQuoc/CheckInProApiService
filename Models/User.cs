using System;
using System.Collections.Generic;

namespace CheckInProApiService.Models
{
    public partial class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public int RoleId { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? LastLogin { get; set; }

        public DateTime? CreatedAt { get; set; }

        public string? Email { get; set; }

        public virtual Employee? Employee { get; set; }

        public virtual Role Role { get; set; } = null!;
    }
}
