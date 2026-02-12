using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Content.Trace.Data;

namespace Umbraco.Content.Trace.NotificationHandlers;

public class RunContentTraceMigrations
    : INotificationAsyncHandler<UmbracoApplicationStartingNotification>
{
    private readonly ContentTraceDbContext _dbContext;
    private readonly ILogger<RunContentTraceMigrations> _logger;

    public RunContentTraceMigrations(
        ContentTraceDbContext dbContext,
        ILogger<RunContentTraceMigrations> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task HandleAsync(
        UmbracoApplicationStartingNotification notification,
        CancellationToken cancellationToken)
    {
        if (notification.RuntimeLevel < RuntimeLevel.Run)
        {
            return;
        }

        try
        {
            _logger.LogInformation("ContentTrace: Applying database migrations...");
            await _dbContext.Database.MigrateAsync(cancellationToken);
            _logger.LogInformation("ContentTrace: Database migrations applied successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ContentTrace: Failed to apply database migrations.");
            throw;
        }
    }
}
