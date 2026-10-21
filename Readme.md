# VLinks

Favorite links + short links (bit.ly-like) with basic click analytics. .NET 10, PostgreSQL, Keycloak (realm VEco).

- API (dev): http://localhost:5210, short links: http://localhost:5210/{code}
- UI (dev): http://localhost:5177 — `cd VLinks.UIReact`, `npm install`, `npm run dev` (API must run on 5210).
- Docker: `vlinks` profile in `D:\Family\Developer\VDocker` (API 5210, UI 5177); see the VDocker README.
- Database: `vlinksdb`, migrations applied on start (non-Production).
- Secrets: `dotnet user-secrets set "ConnectionStrings:VLinksDbConnection" "Host=localhost;Port=5432;Database=vlinksdb;Username=postgres;Password=<password>" --project VLinks.API`
- Keycloak: client `vlinks` with client role `Owner`; the access token audience must contain `vlinks`.
