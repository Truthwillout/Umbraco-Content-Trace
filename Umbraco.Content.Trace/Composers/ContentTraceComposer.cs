using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Content.Trace.Data;
using Umbraco.Content.Trace.NotificationHandlers;
using Umbraco.Extensions;

namespace Umbraco.Content.Trace.Composers;

public class ContentTraceComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddUmbracoDbContext<ContentTraceDbContext>(
            (serviceProvider, options, providerName, connectionString) =>
            {
                options.UseUmbracoDatabaseProvider(serviceProvider);
            });

        builder.AddNotificationAsyncHandler<
            UmbracoApplicationStartingNotification,
            RunContentTraceMigrations>();

        builder.AddNotificationAsyncHandler<
            ContentSavedNotification,
            ContentSavedActivityHandler>();

        builder.AddNotificationAsyncHandler<
            ContentPublishedNotification,
            ContentPublishedActivityHandler>();
    }
}
