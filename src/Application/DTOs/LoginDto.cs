namespace Application.DTOs
{
    public class LoginDto
    {
        /// <summary>The username or the email address</summary>
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
