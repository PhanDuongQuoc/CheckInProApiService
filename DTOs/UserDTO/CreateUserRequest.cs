namespace CheckInProApiService.DTOs.UserDTO
{
    public class CreateUserRequest
    {
        public string? Username { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }

        public int RoleId { get; set; }
    }
}

