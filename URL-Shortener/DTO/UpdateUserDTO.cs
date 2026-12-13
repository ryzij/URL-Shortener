using System.ComponentModel.DataAnnotations;

namespace URL_Shortener.DTO
{
    public class UpdateUserDTO
    {
        [RegularExpression(@"^[a-zA-Z0-9_-]+$")]
        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Password { get; set; }
    }
}
