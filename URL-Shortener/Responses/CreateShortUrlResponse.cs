namespace URL_Shortener.Responses;

public record CreateShortUrlResponse(
    long Id,
    long UserId,
    string UserName,
    string OriginalUrl,
    string ShortCode,
    string? UrlName
);