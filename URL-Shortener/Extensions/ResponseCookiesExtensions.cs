namespace URL_Shortener.Extensions
{
    public static class ResponseCookiesExtensions
    {
        public static void AppendAccessToken(this IResponseCookies cookies, string jwt, TimeSpan tokenExpires)
        {
            cookies.Append("access_token", jwt, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.Add(tokenExpires)
            });
        }
    }
}
