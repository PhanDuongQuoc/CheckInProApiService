namespace CheckInProApiService.DTOs.AuthDTO
{
    public class LoginResponse
    {

        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public string? Token { get; set; }
        public DateTime? LastLogin { get; set; }


    }

}