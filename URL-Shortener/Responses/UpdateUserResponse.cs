namespace URL_Shortener.Responses
{
    public record UpdateUserResponse
    (
        long UserId,
        string UserName,
        string UserEmail,
        string Jwt
    );
}
