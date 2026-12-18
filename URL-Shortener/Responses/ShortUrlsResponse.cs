using URL_Shortener.Models;

namespace URL_Shortener.Responses
{
    public record ShortUrlsResponse
    {
        public long? UserId { get; set; }

        public int Page { get; set; }

        public int Count { get; set; }

        public IEnumerable<ShortUrl> ShortUrls { get; set; } = null!;
    }
}
