using System.ComponentModel.DataAnnotations;

namespace URL_Shortener.DTO
{
    public class CreateShortUrlDto
    {
        [Required, Url]
        public string OriginalUrl { get; set; } = string.Empty;

        [RegularExpression(@"^[a-zA-Z0-9_-]+$"), MaxLength(512)]
        public string? UrlName { get; set; }

        public DateTime? ExpirationDateTime { get; set; } = null;

        public int ClickLimit { get; set; } = 0;
    }
}
