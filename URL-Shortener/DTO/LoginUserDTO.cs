using System.ComponentModel.DataAnnotations;

namespace URL_Shortener.DTO
{
    public class LoginUserDTO
    {
        [Required, EmailAddress, MaxLength(128)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(512)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string CaptchaToken { get; set; } = string.Empty;
    }
}
