namespace CheckInProApiService.DTOs.AuthDTO
{
    public class ChangePasswordResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}