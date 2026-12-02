# AdUberaba API

## Google Maps geocoding

Enable the Google Maps Geocoding API and billing for a server-side API key. Keep the key out of source control and restrict it to the Geocoding API.

For local development, set it with User Secrets from this directory:

```powershell
dotnet user-secrets set "GoogleMaps:ApiKey" "YOUR_API_KEY"
```

In production, provide the `GoogleMaps__ApiKey` environment variable. The congregation form uses the key only through the authenticated API; it is never sent to the browser.

## Instagram feed

The automatic feed uses Meta's Instagram Graph API v27.0 for the linked professional account. Configure a long-lived user access token with `instagram_basic` and `pages_read_engagement`, and the account's Instagram user ID. Long-lived tokens expire and must be renewed before expiry.

For local development, set these values with User Secrets from this directory:

```powershell
dotnet user-secrets set "Instagram:InstagramUserId" "YOUR_INSTAGRAM_USER_ID"
dotnet user-secrets set "Instagram:AccessToken" "YOUR_LONG_LIVED_ACCESS_TOKEN"
```

In production, use `Instagram__InstagramUserId` and `Instagram__AccessToken` environment variables. The secret token is used only by the API. Until credentials are configured, the API explicitly serves the manually supplied post URL.

## Database migrations

Apply pending migrations to the configured local database from this directory:

```powershell
dotnet ef database update --configuration Release
```

## Member documents

Member photos and attachments (JPG, PNG, GIF, WEBP, or PDF; up to 10 MB per file) are stored outside `wwwroot` in `App_Data/member-documents`, while their metadata is stored in SQL Server. Keep this directory persistent and include it in backups when deploying the API.

## Minister documents

Minister photos and attachments use the same accepted formats and 10 MB per-file limit. Files are stored outside `wwwroot` in `App_Data/minister-documents`; metadata is stored in SQL Server. The admin-only `/api/ministers/{id}/documents` routes list, upload, view, and delete files. Keep this directory persistent and include it in backups when deploying the API.

## Prayer requests

Public submissions may be anonymous. Only authenticated ministers and administrators can read them; completing a request deletes it permanently.

## Prayer circles

The public `GET /api/prayer-circles` endpoint lists circles by neighborhood. Authenticated ministers and administrators can create, edit, and delete entries. Each entry contains a name and neighborhood, with optional meeting schedule, address, and description.
