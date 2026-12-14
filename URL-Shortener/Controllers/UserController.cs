using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using URL_Shortener.DTO;
using URL_Shortener.Enums;
using URL_Shortener.Extensions;
using URL_Shortener.Models;
using URL_Shortener.Responses;
using URL_Shortener.Services;
using URL_Shortener.Settings;

namespace URL_Shortener.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(AppDbContext db, JwtService jwtService, IOptions<AuthSettings> authSettings) : ControllerBase
    {
        private readonly TimeSpan _tokenExpires = authSettings.Value.Expires;

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAsync(long id, CancellationToken cancellationToken = default)
        {
            if (!User.IsInRole(UserRoles.Admin) && User.FindFirst(ClaimTypes.NameIdentifier)?.Value != id.ToString())
                return Forbid();

            var user = await db.Users.FindAsync([id], cancellationToken);
            if (user == null)
                return NotFound();

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email,
                user.RegisterDate,
                user.LastLoginDate
            });
        }

        [HttpPatch("{id:long}")]
        public async Task<ActionResult<UpdateUserResponse>> UpdateUserAsync(long id, UpdateUserDTO dto, CancellationToken cancellationToken = default)
        {
            var claimId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            if (!User.IsInRole(UserRoles.Admin) && claimId != id)
                return Forbid();

            var user = await db.Users.FindAsync([id], cancellationToken);
            if (user == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Name))
            {
                var old = await db.Users.FirstOrDefaultAsync(u => u.Name == dto.Name, cancellationToken);
                if (old != null)
                    return BadRequest($"The name \"{dto.Name}\" is taken");

                user.Name = dto.Name;
            }

            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.Email = dto.Email;

            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.HashedPassword = new PasswordHasher<User>().HashPassword(user, dto.Password);

            await db.SaveChangesAsync(cancellationToken);

            string jwt;
            if (claimId == id)
            {
                jwt = jwtService.GenerateToken(user);
                Response.Cookies.AppendAccessToken(jwt, _tokenExpires);
            }
            else jwt = string.Empty;

            return Ok(new UpdateUserResponse(
                user.Id,
                user.Name,
                user.Email,
                jwt
            ));
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteUserAsync(long id, CancellationToken cancellationToken = default)
        {
            if (!User.IsInRole(UserRoles.Admin) && User.FindFirst(ClaimTypes.NameIdentifier)?.Value != id.ToString())
                return Forbid();

            await db.Users.Where(u => u.Id == id).ExecuteDeleteAsync(cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}
