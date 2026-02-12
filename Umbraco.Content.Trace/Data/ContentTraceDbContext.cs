using Microsoft.EntityFrameworkCore;
using Umbraco.Content.Trace.Models;

namespace Umbraco.Content.Trace.Data;

public class ContentTraceDbContext : DbContext
{
    public ContentTraceDbContext(DbContextOptions<ContentTraceDbContext> options)
        : base(options)
    {
    }

    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasIndex(e => e.UserId)
                  .HasDatabaseName("IX_activity_log_user_id");

            entity.HasIndex(e => e.Timestamp)
                  .HasDatabaseName("IX_activity_log_timestamp");

            entity.HasIndex(e => e.ContentNodeId)
                  .HasDatabaseName("IX_activity_log_content_node_id");
        });
    }
}
