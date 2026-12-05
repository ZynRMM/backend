# Zyn Server

Zyn Server is the backend of Zyn. It does two jobs:

- **gRPC (port 8081):** receives a report from each Zyn Exporter (the agent) every few seconds and stores it.
- **HTTP API (port 8080):** serves the Zyn Portal (the web console) with devices.

```text
Exporter (each machine) ◄──gRPC──► Zyn Server ◄──HTTPS── Portal (browser)
                                      │
                                  PostgreSQL
```

## Projects

| Project       | What it is                                                                                   |
| ------------- | -------------------------------------------------------------------------------------------- |
| `src/API`   | ASP.NET Core host: REST controllers, the gRPC `DeviceGRPC.Ping` service, OpenAPI |
| `src/Infra` | EF Core (PostgreSQL), entities, migrations, repositories and services                        |

Requires .NET 10 and PostgreSQL 18.

## Run it

```bash
cp .env.example .env              # fill in the values below
docker compose -f docker/compose.yml up -d   # PostgreSQL (and Redis); needs docker/.env, see docker/.env.docker.example
make migrate                      # apply the database migrations
make server                       # API on :8080, gRPC on :8081
```

### Configuration (`.env`)

| Key                                                    | Meaning                                                                         |
| ------------------------------------------------------ | ------------------------------------------------------------------------------- |
| `ConnectionStrings__PostgreSQL`                      | PostgreSQL connection string                                                    |
| `Kestrel__Endpoints__Http__Url`                      | HTTP listener, default `http://+:8080`                                        |
| `Kestrel__Endpoints__Grpc__Url`                      | gRPC listener, default `http://+:8081` (HTTP/2)                               |
| `ASPNETCORE_ENVIRONMENT`                             | Set `Development` to turn on Swagger UI at `/swagger`                       |

## API

There is no authentication yet; every endpoint is open.

| Method | Endpoint                                                  |
| ------ | --------------------------------------------------------- |
| GET    | `/devices`, `/devices/{id}`, `/devices/{id}/processes`    |
| PATCH  | `/devices/{id}` (alias)                                   |

Responses are wrapped as `{ "data": ... }` on success and `{ "error": ... }` on failure.

## gRPC

`device.DeviceGRPC/Ping` takes one report per call (identity, hardware, usage, every process). The server creates the
device on the first call and updates it after that. The contract lives in `src/API/Protos/Device.proto` and must stay
identical to `proto/device.proto` in the exporter repo; change both together.

The gRPC port has no TLS and does not check who calls it yet.

## Database

`make migration Name=Something` adds a migration; `make migrate` applies it.

## Docker

```bash
docker build -t zyn-server .
```

The image applies migrations (`efbundle`) on start, then runs `Zyn.API`. It exposes 8080 and 8081.
