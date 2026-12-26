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
<br/>
![OAuth 2.0 with PKCE](https://img.shields.io/badge/OAuth_2.0_+_PKCE-EB5424?style=for-the-badge)
![OpenID Connect](https://img.shields.io/badge/OpenID_Connect-F78C40?style=for-the-badge&logo=openid&logoColor=white)
![JWT](https://img.shields.io/badge/JWT_Bearer-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
<br/>
![REST](https://img.shields.io/badge/REST-0F766E?style=for-the-badge)
![gRPC](https://img.shields.io/badge/gRPC-244C5A?style=for-the-badge)
![Pub/sub events](https://img.shields.io/badge/Pub%2FSub_Events-B45309?style=for-the-badge)
![SignalR](https://img.shields.io/badge/SignalR-512BD4?style=for-the-badge)

[Architecture](#architecture) • [Authorization](#authentication-and-authorization) • [Data integration](#data-integration) • [Tech stack](#tech-stack) • [Services](#services) • [Run with Docker](#run-with-docker) • [Run locally](#run-locally-for-development) • [API](#api-reference) • [Learn from the code](#learn-from-the-code) • [Setup help](#setup-help)

</div>

---

## Features

- **Auctions**: create, edit and delete listings. Only the seller can change a listing, and only before the first bid.
- **Bidding**: each bid is recorded as accepted, accepted below reserve, too low, or placed after the auction finished.
- **Automatic closing**: a durable scheduled message ends each new auction at its end time and picks the winner.
- **Search**: full-text search with filters (live, ending soon, completed), sorting and paging.
- **Live updates**: new auctions, bids and results are pushed to the browser over SignalR.
- **Sign-in**: OpenID Connect and OAuth 2.0 with a dedicated identity server, including user registration.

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

## Authentication and authorization

IdentityService signs users in and issues tokens. The gateway, AuctionService and BidService each validate those tokens themselves.

| Standard | How Carsties uses it | Where |
|---|---|---|
| **OAuth 2.0 authorization code flow** ([RFC 6749](https://datatracker.ietf.org/doc/html/rfc6749)) | The web app (`nextApp` client) gets an access token with the `auctionApp` scope. | [Config.cs](IdentityService/Config.cs) |
| **PKCE** ([RFC 7636](https://datatracker.ietf.org/doc/html/rfc7636)) | Ties the authorization code to the client that asked for it. The web app sends it, and IdentityServer requires it by default. | [auth.ts](web-app/src/lib/auth.ts) |
| **OpenID Connect** ([Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)) | Adds user identity through the `openid` and `profile` scopes, the discovery document and the user info endpoint. | [Config.cs](IdentityService/Config.cs), [auth.ts](web-app/src/lib/auth.ts) |
| **JWT** ([RFC 7519](https://datatracker.ietf.org/doc/html/rfc7519)) | The access token format, signed with RS256. A custom `username` claim identifies the user. | [CustomProfileService.cs](IdentityService/Services/CustomProfileService.cs) |
| **Bearer tokens** ([RFC 6750](https://datatracker.ietf.org/doc/html/rfc6750)) | The Next.js server sends the token to the gateway in the `Authorization` header. | [fetch-wrapper.ts](web-app/src/lib/fetch-wrapper.ts) |

A second client, `bruno`, uses the resource owner password grant so you can get a token from an API testing tool. It is for local testing only: [RFC 9700](https://datatracker.ietf.org/doc/html/rfc9700) says that grant must not be used.

**What is checked, and where**

| Layer | Check |
|---|---|
| **GatewayService** | Auction and bid writes need a valid token. Auction and bid reads, search and the SignalR hub are public. |
| **AuctionService** | `[Authorize]` on writes, then an ownership check: only the seller can update or delete an auction. |
| **BidService** | `RequireAuthorization()` on placing a bid, then a rule that sellers can't bid on their own auctions. |

> [!NOTE]
> This setup is simplified for learning. The APIs don't check the token's audience or its `auctionApp` scope, there are no roles, access tokens last 30 days with no refresh token, and the internal gRPC call is not authenticated. Tighten these, and use HTTPS, before a real deployment.

## Data integration

The services share data in several ways, each chosen for a different need.

| Style | Technology | Timing | Used for |
|---|---|---|---|
| **Request/response** | REST over HTTP, through YARP | Synchronous | The web app reading and changing auctions, bids and search results |
| **Service-to-service call** | gRPC with Protocol Buffers | Synchronous | BidService looking up an auction it has no local copy of |
| **Publish/subscribe** | RabbitMQ fanout exchanges, WolverineFx | Asynchronous | Telling every interested service about a change |
| **Transactional outbox** | WolverineFx with EF Core and PostgreSQL | Asynchronous | Saving an auction and its event in one transaction |
| **Scheduled message** | WolverineFx, stored in PostgreSQL | Delayed | Closing an auction at its end time |
| **Server push** | SignalR | Real time | Sending new auctions, bids and results to browsers |

Events also keep **local copies** of data, so services don't query each other's databases:

| Copy | Source | Kept current by |
|---|---|---|
| Search index in Meilisearch | AuctionService and BidService | All five events |
| Auction end time, seller and reserve price in the `bids` database | AuctionService | `AuctionCreated` |
| Current high bid and result in the `auctions` database | BidService | `BidPlaced`, `AuctionFinished` |

These copies are **eventually consistent**: a new bid can take a moment to appear in search.

BidService saves a bid with Dapper and then publishes `BidPlaced` as a separate step. Unlike AuctionService, a crash between the two could lose the event.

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
| | ASP.NET Core JWT bearer authentication | Token validation in the gateway, AuctionService and BidService |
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
docker compose build    # build the service images
docker compose up -d    # start everything in the background
```

Or do both in one command:

```bash
docker compose up -d --build
```

The first build downloads all the images and packages, so it takes longer than later ones. Check progress with `docker compose ps`.

After that, choose the command that fits:

| Command | What it does |
|---|---|
| `docker compose up` | Starts the whole app from the images you already built, with logs in your terminal. `Ctrl+C` stops it. |
| `docker compose up -d` | The same, in the background |
| `docker compose up -d --build` | Rebuilds after a code change, then replaces the containers that changed |
| `docker compose up -d --build bid-svc` | Rebuilds and restarts one service |
| `docker compose up -d postgres meilisearch rabbitmq` | Starts only the databases and RabbitMQ |
| `docker compose logs -f bid-svc` | Follows the logs of one service |

The `-d` (detached) flag belongs to `up`. `docker compose build` doesn't have one.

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

### Scale the services

You can run several copies of AuctionService, SearchService and BidService. Each one publishes a fixed port on your machine, which only one container can use, so remove those ports first. The gateway still reaches the services over the Docker network.

**1. Create `docker-compose.scale.yml`** next to `docker-compose.yml`. The `!reset` tag needs Docker Compose 2.24.4 or later.

```yaml
services:
  auction-svc:
    ports: !reset []
  search-svc:
    ports: !reset []
  bid-svc:
    ports: !reset []
```

**2. Start the app once without scaling**, as in [step 3 above](#run-with-docker), so that only one copy of each service creates and fills its database.

**3. Scale up**

```bash
docker compose -f docker-compose.yml -f docker-compose.scale.yml up -d --scale search-svc=3 --scale bid-svc=2
```

To go back to one copy of each, run `docker compose up -d`.

Copies of a service share the same RabbitMQ queues, so each event is handled by one of them. Docker's DNS spreads the gateway's new connections across the copies, but the gateway reuses open connections, so requests may not be split evenly.

| Service | Can you add copies? |
|---|---|
| `auction-svc`, `search-svc`, `bid-svc` | Yes, with the file above. Copies can process events for the same auction at the same time, and the handlers don't guard against overlapping updates. |
| `notification-svc` | Not yet. Each event reaches one copy, so browsers connected to the others would miss it. It needs a SignalR backplane, such as Redis. |
| `gateway-svc`, `web-app`, `identity-svc` | Not as configured. Browsers use their fixed ports, so they need a load balancer in front. IdentityService copies would also need to share their data protection keys. |
| `postgres`, `rabbitmq`, `meilisearch` | No. Copies would share one data volume. These need their own clustering or replication. |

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

### Language and library features

The minimum version is the first one that supports the feature. Although the services target .NET 11, the C# features listed here need only C# 12 or earlier.

| Feature | Minimum version | Example |
|---|---|---|
| Primary constructors | C# 12 (.NET 8) | [AuctionsController.cs](AuctionService/Controllers/AuctionsController.cs) |
| Collection expressions, `[a, b]` | C# 12 (.NET 8) | [Config.cs](IdentityService/Config.cs) |
| `required` members | C# 11 (.NET 7) | [BidPlaced.cs](ServiceContracts/BidPlaced.cs) |
| Raw string literals, `"""` | C# 11 (.NET 7) | SQL in [BidRepository.cs](BidService/Data/BidRepository.cs) |
| `IExceptionHandler` | ASP.NET Core 8 | [GlobalExceptionHandler.cs](AuctionService/Errors/GlobalExceptionHandler.cs) |
| `proxy.ts`, which replaces `middleware.ts` | Next.js 16 | [proxy.ts](web-app/src/proxy.ts) |
| `cacheComponents` and stable `reactCompiler` options | Next.js 16 | [next.config.ts](web-app/next.config.ts) |
| `partialPrefetching` option | Next.js 16.3 | [next.config.ts](web-app/next.config.ts) |

### Interesting types

| Type | Why it is used |
|---|---|
| `IDbContextOutbox<AuctionDbContext>` (WolverineFx) | Saves EF Core changes and outgoing events in one transaction. |
| `IMessageBus` (WolverineFx) | Publishes events, and schedules one for later with `ScheduleAsync`, so no polling job is needed to close auctions. |
| `record CheckAuctionEnded` | A small message that never changes, so a one-line record fits. |
| `DateTimeOffset` | Gives the scheduler an exact UTC moment, so a server's time zone can't shift the end of an auction. |
| `IProfileService` (Duende) | The extension point for adding the `username` claim to tokens. |
| `ClaimsPrincipal` | Gives the bid endpoint the signed-in user from the validated token, so the bidder's name never comes from the request. |
| `FetchResult<T>` (TypeScript) | A union of success and failure. The compiler makes callers check `ok` before they use `data`. |

### Things to try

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
