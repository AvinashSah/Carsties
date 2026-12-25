<div align="center">

# 🚗 Carsties

**A real-time car auction platform built with .NET microservices and Next.js**

List a car, bid against other users, and watch prices and results update live.

New to microservices? This is a complete, working example you can run with a few commands, explore and change.

![.NET](https://img.shields.io/badge/.NET_11-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Next.js](https://img.shields.io/badge/Next.js_16-000000?style=for-the-badge&logo=nextdotjs&logoColor=white)
![React](https://img.shields.io/badge/React_19-20232A?style=for-the-badge&logo=react&logoColor=61DAFB)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind_4-06B6D4?style=for-the-badge&logo=tailwindcss&logoColor=white)
<br/>
![PostgreSQL](https://img.shields.io/badge/PostgreSQL_16-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ_4-FF6600?style=for-the-badge&logo=rabbitmq&logoColor=white)
![Meilisearch](https://img.shields.io/badge/Meilisearch-FF5CAA?style=for-the-badge&logo=meilisearch&logoColor=white)
![Docker](https://img.shields.io/badge/Docker_Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)

[Architecture](#architecture) • [Tech stack](#tech-stack) • [Services](#services) • [Run with Docker](#run-with-docker) • [Run locally](#run-locally-for-development) • [API](#api-reference) • [Learn from the code](#learn-from-the-code) • [Setup help](#setup-help)

</div>

---

## Features

- **Auctions**: create, edit and delete listings. Only the seller can change a listing, and only before the first bid.
- **Bidding**: each bid is recorded as accepted, accepted below reserve, too low, or placed after the auction finished.
- **Automatic closing**: a durable scheduled message ends each new auction at its end time and picks the winner.
- **Search**: full-text search with filters (live, ending soon, completed), sorting and paging.
- **Live updates**: new auctions, bids and results are pushed to the browser over SignalR.
- **Sign-in**: OpenID Connect with a dedicated identity server, including user registration.

## Architecture

<p align="center">
  <img src="docs/architecture.svg" alt="Carsties architecture: the browser uses a Next.js app, which calls the .NET services through a YARP gateway; the services exchange events through RabbitMQ" width="100%">
</p>

- **One entry point for APIs.** The web app reaches the auction, search, bid and notification services through the gateway. Sign-in goes to IdentityService directly.
- **Each service owns its data.** Services don't read each other's databases. They share changes as events.
- **Events by default, gRPC when needed.** BidService makes a gRPC call to AuctionService only when it receives a bid for an auction it has no local copy of.
- **Transactional outbox.** AuctionService saves an auction and its outgoing event in the same transaction, so an event isn't lost if RabbitMQ is down.

### Component diagram

```mermaid
flowchart LR
    subgraph client["Client"]
        UI["Browser UI<br/>React 19"]
    end

    subgraph web["web-app (Next.js)"]
        SA["Pages and<br/>server actions"]
        BA["better-auth<br/>session cookie"]
    end

    GW["GatewayService<br/>YARP, JWT, CORS"]

    subgraph identity["IdentityService"]
        IDS["Duende IdentityServer<br/>ASP.NET Core Identity"]
    end

    subgraph auction["AuctionService"]
        AC["AuctionsController"]
        AG["gRPC server"]
        AH["Event handlers"]
    end

    subgraph bid["BidService"]
        BE["Bid endpoints"]
        BG["gRPC client"]
        BH["Event handlers and<br/>auction-end scheduler"]
    end

    subgraph search["SearchService"]
        SE["Search endpoints"]
        SH["Event handlers"]
    end

    subgraph notify["NotificationService"]
        NH["Event handlers"]
        HUB["SignalR hub"]
    end

    MQ{{"RabbitMQ"}}
    IDB[("identity<br/>PostgreSQL")]
    ADB[("auctions<br/>PostgreSQL")]
    BDB[("bids<br/>PostgreSQL")]
    MS[("items<br/>Meilisearch")]

    UI --> SA
    SA --> BA
    BA -- "OIDC" --> IDS
    SA -- "REST + JWT" --> GW
    UI <-- "SignalR" --> GW

    GW --> AC
    GW --> BE
    GW --> SE
    GW <--> HUB

    BE --> BG
    BG -- "gRPC" --> AG

    IDS --> IDB
    AC --> ADB
    AG --> ADB
    AH --> ADB
    BE --> BDB
    BH --> BDB
    SE --> MS
    SH --> MS
    NH --> HUB

    AC -. "publish" .-> MQ
    BE -. "publish" .-> MQ
    BH -. "publish" .-> MQ
    MQ -. "consume" .-> AH
    MQ -. "consume" .-> BH
    MQ -. "consume" .-> SH
    MQ -. "consume" .-> NH
```

### What happens when someone bids

```mermaid
sequenceDiagram
    actor User
    participant Web as web-app
    participant GW as GatewayService
    participant Bid as BidService
    participant Auc as AuctionService
    participant MQ as RabbitMQ
    participant Search as SearchService
    participant Notify as NotificationService

    User->>Web: Place bid
    Web->>GW: POST /bids (JWT)
    GW->>Bid: POST /api/bids
    opt Auction not in the local database
        Bid->>Auc: gRPC GetAuction
        Auc-->>Bid: End time, seller, reserve price
    end
    Bid->>Bid: Set bid status and save
    Bid-)MQ: BidPlaced
    Bid-->>Web: Bid result
    par Fan out to every subscriber
        MQ-)Auc: Update current high bid
    and
        MQ-)Search: Update search index
    and
        MQ-)Notify: Forward to the SignalR hub
        Notify-)User: Live bid update
    end
```

### Events

| Event | Published by | Consumed by |
|---|---|---|
| `AuctionCreated` | AuctionService | BidService, SearchService, NotificationService |
| `AuctionUpdated` | AuctionService | SearchService |
| `AuctionDeleted` | AuctionService | SearchService |
| `BidPlaced` | BidService | AuctionService, SearchService, NotificationService |
| `AuctionFinished` | BidService | AuctionService, SearchService, NotificationService |

## Tech stack

<p align="center">
  <img src="https://skillicons.dev/icons?i=dotnet,cs,nextjs,react,ts,tailwind,nodejs,postgres,rabbitmq,docker" alt=".NET, C#, Next.js, React, TypeScript, Tailwind CSS, Node.js, PostgreSQL, RabbitMQ and Docker icons">
</p>

| Area | Technology | Used for |
|---|---|---|
| **Frontend** | Next.js 16 (App Router), React 19, TypeScript | Pages, server actions and UI |
| | Tailwind CSS 4, shadcn, Base UI | Styling and components |
| | better-auth | Session and OpenID Connect client |
| | @microsoft/signalr | Live updates |
| **Backend** | ASP.NET Core on .NET 11 (.NET 10 for IdentityService) | All backend services |
| | YARP | API gateway and reverse proxy |
| | Duende IdentityServer 8, ASP.NET Core Identity | Sign-in, tokens and user accounts |
| | WolverineFx | Messaging, outbox and scheduled messages |
| | gRPC | Direct BidService to AuctionService calls |
| | SignalR | WebSocket push to browsers |
| | Mapster | Object mapping |
| **Data** | PostgreSQL 16 | Auctions, bids and users |
| | EF Core | Data access in AuctionService and IdentityService |
| | Dapper, DbUp | Data access and SQL migrations in BidService |
| | Meilisearch | Search index |
| **Infrastructure** | RabbitMQ 4 | Event bus |
| | Docker Compose | Runs the whole solution |

## Services

| Service | What it does | Storage | URL |
|---|---|---|---|
| [**web-app**](specs/web-app.md) | The website. Renders pages, keeps the user session, and calls the APIs from the server with the user's token. | None | http://localhost:3000 |
| [**GatewayService**](specs/gateway-service.md) | Routes API and SignalR traffic to the right service. Requires a JWT on auction and bid writes. | None | http://localhost:6001 |
| [**IdentityService**](specs/identity-service.md) | Registers users, signs them in, and issues tokens. | PostgreSQL `identity` | http://localhost:5001 |
| [**AuctionService**](specs/auction-service.md) | Owns auctions and car details, and enforces who can change them. Serves auction lookups over gRPC. | PostgreSQL `auctions` | http://localhost:7001 (gRPC: 7777) |
| [**SearchService**](specs/search-service.md) | Keeps a searchable copy of auctions, updated from events. | Meilisearch `items` | http://localhost:7002 |
| [**BidService**](specs/bid-service.md) | Validates and stores bids, closes auctions on time, and picks the winner. | PostgreSQL `bids` | http://localhost:7003 |
| [**NotificationService**](specs/notification-service.md) | Forwards events from RabbitMQ to connected browsers. | None | http://localhost:7004 |
| **ServiceContracts** | Class library with the event types the services share. | None | Not applicable |

## Run with Docker

You need [Git](https://git-scm.com/) and [Docker Desktop](https://www.docker.com/products/docker-desktop/) (or Docker Engine with Compose v2). You don't need .NET or Node.js.

Keep these ports free: 3000, 5001, 5432, 5672, 6001, 7001–7004, 7700, 7777 and 15672.

**1. Clone the repository**

```bash
git clone https://github.com/AvinashSah/Carsties.git
cd Carsties
```

**2. Create the two environment files**

They are ignored by Git, so a fresh clone doesn't include them. Run one of these from the repository root.

<details open>
<summary><b>macOS, Linux or Git Bash</b></summary>

```bash
echo "BETTER_AUTH_SECRET=$(openssl rand -base64 32)" > .env

cat > web-app/.env.production <<'EOF'
NEXT_PUBLIC_ID_URL=http://localhost:5001
NEXT_PUBLIC_BASE_API=http://localhost:6001
EOF
```

</details>

<details>
<summary><b>Windows PowerShell</b></summary>

```powershell
$bytes = New-Object byte[] 32
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
"BETTER_AUTH_SECRET=$([Convert]::ToBase64String($bytes))" | Set-Content .env -Encoding ascii

@"
NEXT_PUBLIC_ID_URL=http://localhost:5001
NEXT_PUBLIC_BASE_API=http://localhost:6001
"@ | Set-Content web-app/.env.production -Encoding ascii
```

</details>

**3. Build and start everything**

```bash
docker compose up -d --build
```

The first build downloads all the images and packages, so it takes longer than later ones. Check progress with `docker compose ps`.

**4. Open http://localhost:3000**

Databases are created and filled with 38 demo cars on first start. Sign in with a demo account, or register your own:

| Username | Password |
|---|---|
| `alice` | `Pass123$` |
| `bob` | `Pass123$` |

> [!TIP]
> To see the full flow, sign in as `alice` and create an auction that ends in a few minutes. Then sign in as `bob` in a private window and bid on it. Both windows update live, and the result appears when the auction ends.

**Stop the app**

```bash
docker compose down      # keep the data
docker compose down -v   # also delete all data, for a clean start
```

### Admin tools

| Tool | URL | Credentials |
|---|---|---|
| RabbitMQ management | http://localhost:15672 | `auctionuser` / `auctionpassword` |
| Meilisearch | http://localhost:7700 | API key `milimasteravikey` |
| PostgreSQL | `localhost:5432` | `postgres` / `auctionpassword` |

> [!WARNING]
> All credentials in this repository are for local development only. Replace them, and the identity server signing key, before deploying anywhere.

## Run locally for development

This runs the databases and RabbitMQ in Docker, and the services on your machine.

You need:

- [.NET 11 SDK](https://dotnet.microsoft.com/download), plus the ASP.NET Core 10 runtime for IdentityService
- [Node.js 24](https://nodejs.org/)
- Docker

**1. Create the root `.env` file** as in [step 2 above](#run-with-docker). Compose needs it even when you start only some containers.

**2. Start the infrastructure**

```bash
docker compose up -d postgres meilisearch rabbitmq
```

**3. Start the backend.** Run each command in its own terminal, from the repository root:

```bash
dotnet run --project IdentityService
dotnet run --project AuctionService
dotnet run --project SearchService
dotnet run --project BidService
dotnet run --project NotificationService
dotnet run --project GatewayService
```

You can also open `Carsties.slnx` in Visual Studio or Rider and start all six together.

**4. Create `web-app/.env`**

```ini
BETTER_AUTH_SECRET=<the value from your root .env>
BETTER_AUTH_URL=http://localhost:3000
BASE_API_URL=http://localhost:6001
ID_URL_INTERNAL=http://localhost:5001
NEXT_PUBLIC_ID_URL=http://localhost:5001
NEXT_PUBLIC_BASE_API=http://localhost:6001
```

**5. Start the web app**

```bash
cd web-app
npm ci
npm run dev
```

Open http://localhost:3000.

## API reference

All paths are relative to the gateway, `http://localhost:6001`.

| Method | Path | Description | Token |
|---|---|---|:---:|
| `GET` | `/auctions` | List all auctions | |
| `GET` | `/auctions/{id}` | Get one auction | |
| `POST` | `/auctions` | Create an auction | 🔒 |
| `PUT` | `/auctions/{id}` | Update your auction, if it has no bids | 🔒 |
| `DELETE` | `/auctions/{id}` | Delete your auction, if it has no bids | 🔒 |
| `GET` | `/search` | Search auctions | |
| `GET` | `/bids/{auctionId}` | List bids for an auction | |
| `POST` | `/bids?auctionId={id}&amount={amount}` | Place a bid | 🔒 |
| `WS` | `/notifications` | SignalR hub | |

`/search` accepts `searchTerm`, `seller`, `winner`, `filterBy` (`live`, `endingSoon`, `finished`), `orderBy` (`make`, `model`, `new`, `endingSoon`), `pageNumber` and `pageSize` (up to 50).

## Project structure

```text
Carsties/
├── AuctionService/        Auctions API and gRPC server
├── BidService/            Bids API and auction closing
├── GatewayService/        YARP reverse proxy
├── IdentityService/       Duende IdentityServer
├── NotificationService/   SignalR hub
├── SearchService/         Meilisearch-backed search API
├── ServiceContracts/      Shared event types
├── web-app/               Next.js frontend
├── docs/                  Architecture diagram
├── specs/                 Detailed spec for each service
├── docker-compose.yml
└── Carsties.slnx
```

## Learn from the code

Each part of the project shows a pattern you'll meet in real systems. Pick one and start with the file listed.

| If you want to learn about | Start here |
|---|---|
| **API gateway**: one front door for many services | [GatewayService/appsettings.json](GatewayService/appsettings.json) |
| **Publishing events**: telling other services what changed | [AuctionsController.cs](AuctionService/Controllers/AuctionsController.cs) |
| **Consuming events**: keeping a search index up to date | [SearchService/Handler](SearchService/Handler) |
| **Transactional outbox**: saving data and its event together | [AuctionService/Program.cs](AuctionService/Program.cs) |
| **Scheduled messages**: closing an auction at the right time | [AuctionCreatedHandler.cs](BidService/Handlers/AuctionCreatedHandler.cs) and [CheckAuctionEndedHandler.cs](BidService/Handlers/CheckAuctionEndedHandler.cs) |
| **gRPC**: a fast, typed call between two services | [auction.proto](AuctionService/Protos/auction.proto) and [AuctionGrpcClient.cs](BidService/Services/AuctionGrpcClient.cs) |
| **Real-time updates**: from a message queue to the browser | [NotificationService/Handlers](NotificationService/Handlers) and [SignalRContext.tsx](web-app/src/contexts/SignalRContext.tsx) |
| **OpenID Connect sign-in**: tokens, clients and scopes | [IdentityService/Config.cs](IdentityService/Config.cs) and [auth.ts](web-app/src/lib/auth.ts) |
| **Two styles of data access**: EF Core and Dapper | [AuctionService/Data](AuctionService/Data) and [BidService/Data](BidService/Data) |

**Things to try**

1. Keep the [RabbitMQ management page](http://localhost:15672) open while you place a bid, and watch the messages move through the queues.
2. Stop one service with `docker compose stop search-svc`, create an auction, then run `docker compose start search-svc`. The auction appears in search once the service catches up.
3. Add a field to an event in `ServiceContracts` and follow it through to the website.

## Setup help

| What you see | What to do |
|---|---|
| `required variable BETTER_AUTH_SECRET is missing a value` | Create the `.env` file next to `docker-compose.yml`. See [step 2](#run-with-docker). |
| The Login or Register link contains `undefined` | Create `web-app/.env.production` as in [step 2](#run-with-docker), then run `docker compose up -d --build web-app`. |
| `port is already allocated` | Another program is using that port. Close it and start the app again. |
| You want to start over with fresh demo data | Run `docker compose down -v`, then `docker compose up -d`. |

## Contributing

Questions, ideas and pull requests are welcome. If you're exploring and something is unclear, [open an issue](https://github.com/AvinashSah/Carsties/issues).

## License

Released under the [MIT License](LICENSE.txt). Duende IdentityServer has its own [license terms](https://duendesoftware.com/products/identityserver), which can require a paid license for production use.
