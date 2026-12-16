using System.ComponentModel.DataAnnotations;

namespace URL_Shortener.DTO
{
    public class RegisterUserDTO
    {
        [Required, RegularExpression(@"^[a-zA-Z0-9_-]+$"), MaxLength(32)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(128)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(512)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string CaptchaToken { get; set; } = string.Empty;
    }
}
