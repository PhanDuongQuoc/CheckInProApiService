namespace CheckInProApiService.DTOs.UserDTO
{
    public class UserResponse
    {
        public int Id { get; set; }

        public string? Username { get; set; }

        public string? Email { get; set; }

        public string? Role { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? LastLogin { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}

