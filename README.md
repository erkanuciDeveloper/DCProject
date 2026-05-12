# DCProject

Small user API on **.NET 10**. Folders are split the usual way (Domain / Application / Infrastructure / API), with MediatR and EF Core in the middle — I won’t bore you with the diagram; the repo is self-explanatory.

## Easiest way to run it (Docker)

You need **Docker Desktop** (or whatever Docker matches your machine) installed, otherwise `docker compose` won’t work.

Open a terminal in the **repo root** and run:

```bash
docker compose up -d --build
```

`-d` runs it in the background. If you want to watch logs: `docker compose logs -f api`. To stop everything: `docker compose down`.

When it’s up, open Swagger in the browser (**HTTP**, not HTTPS):

**http://localhost:5080/swagger/index.html**

From there you can poke every endpoint. SQL Server runs inside Compose; if you connect from the host it’s around `localhost:14333`, user `sa`, password is whatever you put in `docker-compose.yml` — change that before anything serious.

## If you don’t want Docker

You still need the **.NET 10 SDK**. Then:

```bash
dotnet run --project DCService.API/DCService.API.csproj
```

Ports are in `launchSettings.json`; Swagger shows up in Development.

## Tests

```bash
dotnet test DCService.Test/DCService.Test.csproj
```

## Adding a migration

```bash
dotnet ef migrations add WhateverName --project DCService.Infrastructure --startup-project DCService.API --context DcServiceDbContext
```

## License

None listed — add one if you publish this somewhere public.
