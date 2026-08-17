# Favour ODEBISI — AI Agency

A premium one-page React website with an ASP.NET Core API, SQL Server data store, JWT-protected administration endpoints and Cloudinary media integration.

## Stack

- **Frontend:** React, Vite, JavaScript, CSS, Axios
- **Backend:** ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT
- **Media:** Cloudinary (server-side credentials only)

## Folder structure

`Frontend/` holds the Vite public website. `Backend/` holds the API, EF Core models, controllers, seeder and Cloudinary service.

## Local setup

1. Install .NET SDK and Node.js.
2. In `Backend`, run `dotnet restore`, then `dotnet ef migrations add InitialCreate` and `dotnet ef database update`.
3. Start the API with `dotnet run --urls http://localhost:5000`.
4. Copy `Frontend/.env.example` to `Frontend/.env` and keep `VITE_API_BASE_URL=http://localhost:5000/api`.
5. In `Frontend`, run `npm install` then `npm run dev`.

The API creates and uses **FavourOdebisiAI** through LocalDB. It does not use, modify, connect to, or create tables in `db_afb308_aciacbt`.

## Admin access

Seeded local admin: `admin@favourodebisi.ai` / `ChangeMe!2026`. Change this immediately for any environment beyond local development. The API supports `POST /api/auth/login`; use the returned bearer token for `/api/admin/*` operations.

## Environment variables

Backend uses standard ASP.NET Core configuration/environment variable conventions:

```
ConnectionStrings__DefaultConnection
JWT__Key
JWT__Issuer
JWT__Audience
CLOUDINARY__CloudName
CLOUDINARY__ApiKey
CLOUDINARY__ApiSecret
FRONTEND_URL
```

Frontend only receives `VITE_API_BASE_URL`. Never include a database string, JWT secret, or Cloudinary secret in it.

## Cloudinary

Set the three `CLOUDINARY__*` values on the API host. Admin media uploads flow through the API, validate image MIME types and size, then persist Cloudinary URLs/public IDs in SQL Server. Media is not permanently saved to the server filesystem.

## Deployment

Deploy `Frontend` to Vercel and set `VITE_API_BASE_URL` to the deployed API URL plus `/api`. Deploy `Backend` to a .NET-compatible host such as Render and configure a hosted SQL Server/Azure SQL connection in `ConnectionStrings__DefaultConnection`, along with `FRONTEND_URL` for the Vercel origin. Run EF migrations against the production database as part of release setup.

`GET /api/health` is available for host health checks.

## Troubleshooting

- LocalDB errors usually mean SQL Server LocalDB is not installed or the connection string was changed.
- CORS errors mean the deployed frontend URL is absent from `FRONTEND_URL`.
- Cloudinary upload errors mean credentials are not configured or the allowed MIME/size checks rejected the file.
