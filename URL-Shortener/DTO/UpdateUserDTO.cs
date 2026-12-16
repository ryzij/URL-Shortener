using System.ComponentModel.DataAnnotations;

namespace URL_Shortener.DTO
{
    public class UpdateUserDTO
    {
        [RegularExpression(@"^[a-zA-Z0-9_-]+$"), MaxLength(32)]
        public string? Name { get; set; }

        [EmailAddress, MaxLength(128)]
        public string? Email { get; set; }

        [MaxLength(512)]
        public string? Password { get; set; }
    }
}
