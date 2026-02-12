# Umbraco.Content.Trace

Content activity tracking for Umbraco 17. Logs save and publish actions on content nodes and displays them in a backoffice dashboard.

## Features

- Automatically logs all content **Save** and **Publish** actions
- Records the user, content node, action type, and timestamp
- Backoffice dashboard in the Content section with a sortable activity table
- Clickable content node links to navigate directly to the editor
- REST API endpoint for programmatic access
- Automatic database migration on startup (no manual setup required)

## Installation

```bash
dotnet add package Umbraco.Content.Trace --prerelease
```

## Setup

Add `MapControllers()` in your `Program.cs` endpoint configuration. This is required for the API controller to work:

```csharp
app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.EndpointRouteBuilder.MapControllers(); // Required for Content Trace
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });
```

That's it. The package auto-registers its services via an Umbraco Composer and runs database migrations on startup.

## Usage

After installation, navigate to the **Content** section in the Umbraco backoffice. You'll see a new **Content Trace** dashboard tab that displays a log of all save and publish actions.

## API Reference

### GET `/api/content-trace/activity`

Returns all activity log entries, ordered by most recent first.

**Query Parameters:**

| Parameter | Type   | Description                          |
|-----------|--------|--------------------------------------|
| `userId`  | string | Optional. Filter results by user ID. |

**Response:**

```json
[
  {
    "id": 1,
    "userId": "a1b2c3d4-...",
    "userName": "Admin",
    "contentNodeId": 1234,
    "contentNodeKey": "e5f6g7h8-...",
    "contentNodeName": "Home",
    "action": "Publish",
    "timestamp": "2026-02-12T10:30:00Z"
  }
]
```

## Compatibility

- Umbraco 17.x
- .NET 10

## License

MIT - see [LICENSE](LICENSE) for details.
