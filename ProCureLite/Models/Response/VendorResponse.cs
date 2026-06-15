namespace ProCureLite.Models.Response
{
    public class VendorRegisterResponse
    {
        public int VendorId { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
  
    }
}