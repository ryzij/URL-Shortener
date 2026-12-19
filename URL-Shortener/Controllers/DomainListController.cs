using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using URL_Shortener.Settings;

namespace URL_Shortener.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DomainListController(IOptions<LinksDomainsSettings> options) : ControllerBase
{
    private readonly string[]? _domains = options.Value.Domains;

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            count = _domains?.Length ?? 0,
            data = _domains
        });
    }
}