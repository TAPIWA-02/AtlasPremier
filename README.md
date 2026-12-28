# AtlasPremier

A multi-tenant site for travel agencies, built with ASP.NET Core MVC (.NET 10), EF Core and SQL Server.
Each agency gets its own subdomain, branding, tour catalog, travelers and inquiries.

## Run it

You need the .NET 10 SDK, `dotnet-ef` and SQL Server or LocalDB.

```bash
cd AtlasPremier
dotnet ef database update
dotnet run --launch-profile http
```

Open http://localhost:5248, register, and choose **Start Your Agency**. An agency with the subdomain
`safari` then lives at http://safari.localhost:5248. Sign in there to manage it.

With Docker: copy `.env.example` to `.env`, set a password, run `docker compose up --build` and open
http://localhost:8080. On first use, choose **Apply Migrations** on the page that appears.

## Who can do what

| Person | Access |
|---|---|
| Visitor | Browses tours and sends inquiries |
| Agency staff | Manages the one agency in their account's `TenantId`. Whoever creates an agency is linked to it automatically |
| Platform admin | Opens every agency, and the full list at `/Agencies` |

## Settings

| Setting | Meaning |
|---|---|
| `Platform:BaseDomain` | The production domain, e.g. `atlaspremier.com`, so `safari.atlaspremier.com` opens that agency |
| `Platform:AdminEmails` | Emails of platform admins. Keep them out of the repository: |

```bash
dotnet user-secrets set "Platform:AdminEmails:0" "you@example.com"
```
