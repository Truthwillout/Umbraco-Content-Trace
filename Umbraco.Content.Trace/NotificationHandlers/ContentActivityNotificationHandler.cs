using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Security;
using Umbraco.Content.Trace.Data;
using Umbraco.Content.Trace.Models;

namespace Umbraco.Content.Trace.NotificationHandlers;

public class ContentSavedActivityHandler
    : INotificationAsyncHandler<ContentSavedNotification>
{
    private readonly ContentTraceDbContext _dbContext;
    private readonly IBackOfficeSecurityAccessor _backOfficeSecurityAccessor;
    private readonly ILogger<ContentSavedActivityHandler> _logger;

    public ContentSavedActivityHandler(
        ContentTraceDbContext dbContext,
        IBackOfficeSecurityAccessor backOfficeSecurityAccessor,
        ILogger<ContentSavedActivityHandler> logger)
    {
        _dbContext = dbContext;
        _backOfficeSecurityAccessor = backOfficeSecurityAccessor;
        _logger = logger;
    }

    public async Task HandleAsync(
        ContentSavedNotification notification,
        CancellationToken cancellationToken)
    {
        try
        {
            var currentUser = _backOfficeSecurityAccessor.BackOfficeSecurity?.CurrentUser;
            var userId = currentUser?.Key.ToString() ?? "unknown";
            var userName = currentUser?.Name ?? "Unknown";

            foreach (var content in notification.SavedEntities)
            {
                var log = new ActivityLog
                {
                    UserId = userId,
                    UserName = userName,
                    ContentNodeId = content.Id,
                    ContentNodeKey = content.Key.ToString(),
                    ContentNodeName = content.Name ?? "Unnamed",
                    Action = "Save",
                    Timestamp = DateTime.UtcNow
                };

                _dbContext.ActivityLogs.Add(log);

                _logger.LogDebug(
                    "ContentTrace: Logged Save for '{ContentName}' (ID: {ContentId}) by '{UserName}'",
                    content.Name, content.Id, userName);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "ContentTrace: Could not log activity — table may not exist yet.");
        }
    }
}

public class ContentPublishedActivityHandler
    : INotificationAsyncHandler<ContentPublishedNotification>
{
    private readonly ContentTraceDbContext _dbContext;
    private readonly IBackOfficeSecurityAccessor _backOfficeSecurityAccessor;
    private readonly ILogger<ContentPublishedActivityHandler> _logger;

    public ContentPublishedActivityHandler(
        ContentTraceDbContext dbContext,
        IBackOfficeSecurityAccessor backOfficeSecurityAccessor,
        ILogger<ContentPublishedActivityHandler> logger)
    {
        _dbContext = dbContext;
        _backOfficeSecurityAccessor = backOfficeSecurityAccessor;
        _logger = logger;
    }

    public async Task HandleAsync(
        ContentPublishedNotification notification,
        CancellationToken cancellationToken)
    {
        try
        {
            var currentUser = _backOfficeSecurityAccessor.BackOfficeSecurity?.CurrentUser;
            var userId = currentUser?.Key.ToString() ?? "unknown";
            var userName = currentUser?.Name ?? "Unknown";

            foreach (var content in notification.PublishedEntities)
            {
                var log = new ActivityLog
                {
                    UserId = userId,
                    UserName = userName,
                    ContentNodeId = content.Id,
                    ContentNodeKey = content.Key.ToString(),
                    ContentNodeName = content.Name ?? "Unnamed",
                    Action = "Publish",
                    Timestamp = DateTime.UtcNow
                };

                _dbContext.ActivityLogs.Add(log);

                _logger.LogDebug(
                    "ContentTrace: Logged Publish for '{ContentName}' (ID: {ContentId}) by '{UserName}'",
                    content.Name, content.Id, userName);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "ContentTrace: Could not log activity — table may not exist yet.");
        }
    }
}
