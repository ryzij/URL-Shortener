using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using URL_Shortener.Models;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("/go")]
    public class RedirectController(AppDbContext db) : ControllerBase
    {
        private readonly AppDbContext _db = db;

        [HttpGet("{shortCode}")]
        public async Task<IActionResult> RedirectToOriginalAsync(string shortCode, CancellationToken cancellationToken = default)
        {
            var shortUrl = await _db.ShortUrls.FirstOrDefaultAsync(s => s.ShortCode == shortCode, cancellationToken);
            return await RedirectAsync(shortUrl, cancellationToken);
        }

        [HttpGet("{userName}/{shortUrlName}")]
        public async Task<IActionResult> RedirectByNameAsync(
            [FromRoute] string userName,
            [FromRoute] string shortUrlName,
            CancellationToken cancellationToken = default
        )
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Name == userName, cancellationToken);
            if (user == null)
                return NotFound("User not found");

            var shortUrl = await _db.ShortUrls
                .FirstOrDefaultAsync(
                    s => s.UserId == user.Id && s.UrlName == shortUrlName,
                    cancellationToken
                );

            return await RedirectAsync(shortUrl, cancellationToken);
        }

        private async Task<IActionResult> RedirectAsync(ShortUrl? shortUrl, CancellationToken cancellationToken = default)
        {
            if (shortUrl == null)
                return NotFound("Short URL not found");

            if (shortUrl.ExpirationDateTime.HasValue && shortUrl.ExpirationDateTime.Value < DateTime.UtcNow ||
                shortUrl.ClickLimit > 0 && shortUrl.TotalClickCount >= shortUrl.ClickLimit)
                return BadRequest("Short URL has expired");

            var clickInfo = new ClickInfo
            {
                ShortUrlId = shortUrl.Id,
                ClickDateTime = DateTime.UtcNow
            };
            shortUrl.TotalClickCount++;
            _db.ClickInfos.Add(clickInfo);
            await _db.SaveChangesAsync(cancellationToken);

            return Redirect(shortUrl.OriginalUrl);
        }
    }
}
