using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Umbraco.Content.Trace.Data;

namespace Umbraco.Content.Trace.Controllers;

[ApiController]
[Route("backoffice/api/content-trace")]
[Authorize(AuthenticationSchemes = Umbraco.Cms.Core.Constants.Security.BackOfficeAuthenticationType)]
public class ContentTraceApiController : ControllerBase
{
    private readonly ContentTraceDbContext _dbContext;

    public ContentTraceApiController(ContentTraceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("activity")]
    public async Task<IActionResult> GetActivity(
        [FromQuery] string? userId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.ActivityLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(userId))
        {
            query = query.Where(a => a.UserId == userId);
        }

        var results = await query
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync(cancellationToken);

        return Ok(results);
    }
}
