# VMM PO Governance — .NET 8 (Blazor Server + Web API)

This is the .NET rebuild of the VMM PO Governance tool (Python + browser version v1.1.4, kept unchanged in
`legacy/python-app/` for reference). It follows the clean-architecture layout of the QPS solution:
**two web applications** — the portal (`Admin`, Blazor Server) and the API (`POGovApi`) — on top of
`Domain`, `DecisionEngine`, `Application` and `Infrastructure` class libraries. The API also serves the **SAP R/3
integration API** (`/api/sap/v1`, SAP API specification v1.4) — see `docs/sap/README.md`.

The main change from v1.1.4: **the decision rules now run on the server**, not in each user's browser.
They were ported function by function, and the C# results are checked against the original JavaScript (see Testing).

**v1.1.6 (4–5 Nov 2026)** is ported too (source of truth: `legacy/v1.1.6` — the v1.1.6 page patches, the built page,
`explain.js` and `RELEASE-NOTES-v1.1.6.txt`). Single concept only: "No Plan Available" (New PO request Hold, PO Assessment
"No Plan – Review"), days left in the month count today, no F3 sale → Watch List, late PO at the window start, Article Master
required for a New PO request, "Why introduce this colour?" for a single concept Watch List, the later-PO caution (Step 6),
Generic Article description / vendor, "How was this number worked out?" (steps + Excel with formulas), the BOBs sibling list,
"Late PO counts until day" (1–28) in the Parameters panel, and Attribute Analysis / AI Insights removed from the Planner tabs.
Multi concept is unchanged.

**Multi concept rule, Step 1 (19 Nov 2026)** — changed on purpose after v1.1.6, for articles not in the Universe Master
(`DecisionEngine/Tool1/Tool1EngineA.cs`, also used by PO Assessment and SAP `/decisions`; single concept unchanged):

* Peer group: same **Brand**, MC, MRP and Flag (Brand added; a peer's brand is its BSR "Brand Type", else the Article
  Master / Universe Master / F2 brand), WOF ≥ gate, current seasons with fallback.
* Ranked on AVG PERDAY SELL THRU%: **Q1 (top 25 %) → Allow, Q2 / Q3 / Q4 → Block** (replaced by percentile bands in Step 3, below). No Watch List and no border zone for
  multi concept (the Border Zone % parameter is kept but not used).
* BOBs (new colour of an existing option): every other colour with WOF ≥ gate must rank Q1, else Block; no other colours,
  or none with 4 weeks on floor → Allow.
* Unchanged: WOF below the gate → Allow, no peer pool → Allow, absolute block (< 1 %/day after 4+ weeks, even for Q1),
  new articles → Allow.
* PO Assessment: Allow → Retain, Block → Cancel. SAP: `PEER_Q1` / `BOBS_SIBLINGS_OK` ALLOW, BLOCK with rule ids
  `BLOCK-PEER` / `BLOCK-BOBS` / `BLOCK-ABS`; the old `PEER_Q2/Q3/Q4` and `BOBS_SIBLING_LOW` codes are no longer sent
  (`docs/sap/README.md`).
* **Entry / Mid / Fashion Mapping** — new Data Setup upload (dataset `emf`, Multi Concept MRP inputs): Brand × MC × Flag ×
  MRP → Entry, Mid or Fashion. Each upload replaces the mapping; rows with any other tag (or a missing key field, or one
  key tagged two ways) are rejected and listed under the slot (`Application/Services/V1/Ingest/EmfImport.cs`,
  `DecisionEngine/Common/EmfMapping.cs`).

**Multi concept rule, Step 2 (20 Nov 2026)** — a Q1 is allowed only when it also meets the minimum per-day sell-thru (first
3 weeks) of its Entry / Mid / Fashion type: **Entry 2.0 %, Mid 1.5 %, Fashion 1.5 %/day** ("at least"; `EmfMapping.MinPdstr`).
Q1 below the minimum → **Block**; the option's Brand × MC × Flag × MRP not in the mapping → **Hold** "Planner has not
maintained this MC-MRP in the master." BOBs: (since 30 Nov 2026) the minimum is checked on the
**average** of the other colours (see Step 3). Q2–Q4, WOF below the gate, no peer pool and new articles are not checked (Block /
Allow as before). The flag NON-BOGO of the data files matches the mapping's "Normal". PO Assessment: not maintained →
Cannot Validate, below the minimum → Cancel. SAP: HOLD `EMF_NOT_MAINTAINED` (EMF-00), BLOCK rule id `BLOCK-EMF-MIN`.
**Upload the mapping before deploying Step 2** — without it every multi concept Q1 is a Hold.

**Multi concept rule, Step 3 (23 Nov 2026)** — percentile bands replace Q1–Q4: the option's position = share of its peers
selling at or below it (`BsrPeerRank.Band`; `quartile_` now holds the band).
* **Top 20 %** (above the 80th percentile) and the Entry / Mid / Fashion minimum → **Allow** (Step 2 checks unchanged).
* **20–30 %** (above the 70th, up to the 80th) → **"Exception — B&M Head"**: the buyer raises it with a reason (the colour
  reason dialog, "Don't raise" saves nothing); it waits on the Approvals page for the **B&M Head** —
  `PoGovSettings:BmHeadEmail` / `BmHeadName` in `POGovApi/appsettings.json` (empty = an admin decides) — and only the B&M Head
  and admins can approve or reject it. **From 27 Nov 2026 it must meet the Entry / Mid / Fashion minimum first** (below →
  Block `BLOCK-EMF-MIN`, not mapped → Hold `EMF_NOT_MAINTAINED`); the < 1 %/day absolute
  block still applies. Card view (reference image, 27 Nov): "Step 3 — Rank in peer group (P percentile — N styles, Brand +
  MC + MRP + Flag)", a Block / Exception / Allow bar (0–70 / 70–80 / 80–100), "Step 4 — EMF minimum" box; the exception is orange.
* **Below the top 30 %** → **Block**.
* BOBs — **revised rule, 30 Nov 2026** (agreed with Karthik): the **simple average** of the first-3-weeks per-day sell-thru
  of the other colours with WOF ≥ 4w is ranked in the same peer group (Brand + MC + MRP + Flag) and checked against the
  minimum: top 20 % + minimum → Allow, 20–30 % + minimum → Exception (B&M Head), below the top 30 % or below the minimum →
  Block, not mapped → Hold. The card's Step 2 tile reads "Other Colours Avg PDSTR"; `rankNote` / `emfOn` name the colours
  averaged. Each colour's own band is still listed in the sibling table.
* PO Assessment: action "Exception — B&M Head". SAP: **HOLD `PEER_EXCEPTION` (EXC-L8) with `bm_head_required` = true and
  `route_to` = BMHEAD** (MRA Level 8); other codes keep their names with texts in bands.
* GRC back-testing and the colour recommendations keep their own quartile measures (reports, not decisions).

**SAP Interface and MRA Queues — view, audit and reporting (4 Dec 2026; decision logic unchanged):**
* **Decisions tab item by item:** `PRO_SAP_DECISION_GET` `ITEMS` (one row per decision item, a NOT_CHECKED answer = one row)
  → `SapInsightsService` / `SapInsights.Enrich` adds the Article Master group (Brand Type, Division, MC Cd, MC Desc, MRP,
  Flag) and vendor (`Vendor`, `VENDOR NAME`) by generic article (last 10 digits) and the SCR owners. Search by PO, request,
  decision, MRA number, article, colour, MC or vendor (comma-separated values = any); verdict filter incl. EXCEPTION;
  ⬇ Excel = what is on screen. API `SapDecisionItems` (`PO_SAP_DECISION_ITEMS`).
* **🕵 Audit (admin):** multi concept Block / Exception items whose key (Brand + MC + MRP + Flag + Colour, + Vendor with
  "same vendor") turns up within the look-ahead (default 90 days) under a **different** generic article that was allowed
  (incl. Allow – new article), or as an MRA of such an article (MRA file + live). One pair per (blocked option, new
  option), the latest block before it. Report only. API `SapAudit` (`PO_SAP_AUDIT`).
* **📊 Analytics (admin):** each option (GA + colour) once, on its latest decision in the range; Allow, Reduce, Watch List,
  Block, Hold (HOLD) and Exception (Exception – B&M Head) each in their own column, Not allowed % = Block + Hold +
  Exception ÷ Options; view by Brand › Division, buyer, Division Head or
  Category Head (SCR); a number opens those decisions in the Decisions tab. API `SapAnalytics` (`PO_SAP_ANALYTICS`).
* **MRA Queues:** columns Created on, Colour, Brand type, MC Cd, MC Desc, MRP, Flag, Vendor Cd, Vendor Desc (table + Excel);
  filters Concept, Brand type, MC, MRP, Flag, Colour; search by PO number and vendor; date range on MRA created on /
  delivery date (table + Excel, file name carries it). `MraArticleInfo` now has `VendorCd` / `VendorName`.
* **Deploy:** run `05_sap_interface.sql` (new `ITEMS` command) and `04_api_master.sql` (three new `PO_SAP_*` rows).

## Solution layout

| Project | What it holds |
|---|---|
| `Domain` | Constants (roles, app constants), store entities, exceptions, records, settings — no business rules; `Entities/Sap` = the SAP contract classes (snake_case, as the YAML) and the SAP monitoring DTOs, `AppSettings/SapInterfaceSettings` |
| `DecisionEngine` | **The core business-logic layer, BCL only (no project / package references).** Every verdict algorithm as synchronous, side-effect-free engines: `Tool1` (New Request decisions), `Tool2` (PO Assessment), `Recommendation`, `Grc` (back-testing, season selection), `Analytics` (attribute analysis, insights dashboards, AI prompt context, help values); the data model (`Model`: `EngineData`, `EngineParams`, `SheetRow`, dataset keys, decision labels), JS-semantics helpers (`Common`: `Js`, `JsObjectMap` …) and the result models (`Results`); `Sap` = the SAP /decisions verdict (`SapDecisionEngine` over Tool 1, `SapVerdictMap`, input normalisation). See `DecisionEngine/README.md` |
| `Application` | Interfaces for IO (`Interfaces/V1`: dataset cache, request ledger, clock, store …), the use-case services in `Services/V1` that load data and call the engines (`Tool1`, `Tool2`, `Recommendation`, `Analytics`), `Ingest` (Excel / ZIP / raw-export import), `Platform` (accounts, requests ledger, approvals, history, runs, params, feedback, audit, backups), `Sap` (decisions, events, technical-user Basic auth, monitoring — `Interfaces/V1/Sap`, `Services/V1/Sap`), `Mapping` (our own object mapper — replaces the AutoMapper package, see *Object mapping*), DI registration (`DIResolver`) |
| `Infrastructure` | SQL Server store (`Utilitys/DapperHelper` + `PRO_*` procedures) and PostgreSQL store, dataset cache, password hashing, Excel reader / writers, AI client, backups, middleware (`StaticTokenMiddleware`, exceptions, `SapInterfaceMiddleware`: IP allow-list / SAP error bodies), the `SapBasic` authentication scheme, `Repositories/SapSqlServerRepository` (`PRO_SAP_*`), the portal's HTTP client (`Services/V1/APICallService`, QPS), DI registration |
| `POGovApi` | REST API, `Controllers/V1/*`, QPS routes `api/v1/[Action]` (Swagger at `/swagger` in Development) — see *API conventions*; `Controllers/Sap/SapController` = the SAP-facing `/api/sap/v1/{ping, reason-codes, events, decisions}` (routes fixed by the spec, Basic auth, not in the API master) |
| `Admin` | The portal (MudBlazor). Talks only to the API, by task name through the API master (`IAPICall.CallingAPI(AllApiNames.X, req)`); uses the `DecisionEngine.Results` models as its view models |
| `tests/POGovernance.Tests` | xUnit unit + parity tests; `tests/parity/*` are the Node harnesses that run the original JavaScript |

## Screens

| View | Screen | Route |
|---|---|---|
| Planner | 📂 Data Setup (uploads, parameters, season selection) | `/planner/data` |
| Planner | 📋 PO Assessment (Tool 2) | `/planner/assessment` |
| Planner | 📈 GRC Back Testing | `/planner/grc` |
| Planner | 🔎 Attribute Analysis (v1.1.6: no tab — the screen stays, not reachable from the planner tabs) | `/planner/attributes` |
| Planner | 🤖 AI Insights + Planner dashboard (v1.1.6: no tab, as above) | `/planner/ai-insights`, `/planner/dashboard` |
| Category | ✏️ New Request (Tool 1) + 📊 Recommendation | `/category/request` |
| Category | 📄 Today's requests, 📊 Insights, 🎬 Video, ❓ How it works | `/category/requests`, `/category/insights`, `/category/video`, `/category/how-it-works` |
| Both | ✅ Approvals, 🗂 History | `/approvals`, `/history` |
| Admin | 👥 Users & Security (users, SCR import, audit, backups, feedback) | `/admin/users`, `/admin/audit`, `/admin/backups`, `/admin/feedback` |
| Admin | 🔌 SAP Interface (overview / feed lag, decisions item by item with group + vendor + JSON, events, technical users, reason codes, test decision, 🕵 Audit, 📊 Analytics) — user menu | `/admin/sap` |

Roles are the same as v1.1.4: admin, planner, cathead, buyer. The API enforces them; the portal only hides what a role can't use.

## Running it

Requirements: .NET 8 SDK (runtime only on the server) and **SQL Server** (default; tables + `PRO_POGOV_*` stored
procedures from `database/sqlserver/*.sql`, QPS style — see `database/sqlserver/README.md`). PostgreSQL (the v1.1.4
database on .37) still works with `PoGovSettings:Storage = postgres`; `tools/PgToSqlServer` migrates it to SQL Server.

```bash
# 0. Database (once): database/sqlserver/00_create_database.sql in master, then 01..05 in POGovernance
#    (04_api_master.sql = the API master list; set @ApiEnv / @ApiBase in it to this server's environment and API URL first;
#     05_sap_interface.sql = the SAP R/3 interface tables + PRO_SAP_* procedures, schema v3)
sqlcmd -S . -E -i database/sqlserver/00_create_database.sql
sqlcmd -S . -E -d POGovernance -i database/sqlserver/01_tables.sql -i database/sqlserver/02_procedures.sql -i database/sqlserver/03_seed.sql -i database/sqlserver/04_api_master.sql -i database/sqlserver/05_sap_interface.sql

# 1. API — set the connection string (appsettings.json, environment variable or user secrets)
export ConnectionStrings__DefaultConnection="Server=.;Database=POGovernance;User Id=vmm_app;Password=<My_Encode(pw)>;TrustServerCertificate=True"
dotnet run --project POGovApi --urls http://localhost:5080

# 2. Portal — finds the API through MasterApiSettings:Api_Url (GetAllApi), then the API_MASTER rows
export MasterApiSettings__Api_Url=http://localhost:5080/api/v1/GetAllApi
dotnet run --project Admin --urls http://localhost:5090
```

**In Visual Studio:** right-click the solution → *Configure Startup Projects…* → *Multiple startup projects* →
set **POGovApi** and **Admin** to *Start*. Both launch profiles use fixed ports: the API on `http://localhost:5080`
(`https://localhost:7080`, Swagger at `/swagger`) and the portal on `http://localhost:5090` (`https://localhost:7090`).
The portal finds the API through `MasterApiSettings:Api_Url` in `Admin/appsettings.json` (default
`http://localhost:5080/api/v1/GetAllApi`; `Admin/appsettings.Staging.json` for staging) and then uses the URLs of the
`API_MASTER` rows: path of the row + base URL of the API's environment from `API_BASE_URL` (Development = localhost,
Staging, Production — see *Base URL per environment* in `database/sqlserver/README.md`). "Cannot reach the server (…)" on the
sign-in page means the portal got no answer from that address — the API isn't running, or the URL is wrong (the portal log
says "Could not load the API master list …" at start-up). If the API is running but the database isn't reachable, the
message is "The database is not reachable right now" instead: check `ConnectionStrings:DefaultConnection`.

First sign-in: the `AdminEmail` in `POGovApi/appsettings.json` (`PoGovSettings`) with the default password `1234`; you are asked to choose
a new password. Then upload the data files on **Data Setup**. Uploading the SCR products file creates logins for buyers and category heads, as before.

**Important:** don't run the Python v1.1.4 server and this API against the same PostgreSQL database at the same time (each keeps its own write lock).
On SQL Server the write lock is a database application lock (`sp_getapplock`), so several API instances can share one database.

### Configuration

`POGovApi/appsettings.json`:
- `JwtSettings:SecretKey` — the static API token, `My_Encode`d (QPS); the same text goes into `MasterApiSettings:Api_Authorization` (portal) and `API_MASTER.Api_Authorization`. Change it for production (`StaticTokenMiddleware.EncodeToken("<new token>")`). `Cors:AllowBlazorApp` — browser origins allowed to call the API. `ApiMaster:BaseUrl` — the base URL written into API_BASE_URL (for the API's environment) when the API creates the schema; `ApiMaster:Environment` — overrides `ASPNETCORE_ENVIRONMENT` for choosing the API_BASE_URL / API_AUTHORIZATION rows (token per API per environment, see `database/sqlserver/README.md`).
- `ConnectionStrings:DefaultConnection` — SQL Server (QPS name); its password is decoded with `MyNewEncDec` (`New_Enc_Dec.My_Decode`) when `PoGovSettings:EncryptedDbPassword` is `true`.
- `PoGovSettings:Storage` — `sqlserver` (default) or `postgres` (then `ConnectionStrings:PoGov`); `PoGovSettings:SqlServerCreateSchema` — create the SQL Server schema at start-up when missing.
- `PoGovSettings` — the old `config.json` settings: `AdminEmail`, `DefaultPassword`, `PasswordMinLength`, `SessionIdleHours`, `MaxFailedLogins`, `LockoutMinutes`, `RestrictToOwnMcs`, `BackupDir` / `BackupHour` / `BackupKeepDays`, `MaxUploadMb`, `HistoryRetentionDays`, `AnthropicApiKey` / `AnthropicModel`, `GroqApiKey` / `GroqModel`, `OutboundProxy`, `BusinessTimeZone` (Asia/Kolkata).
- `SapInterface` — the SAP R/3 interface (`/api/sap/v1`): `Enabled`, `Environment`, `EnforceIpAllowList` (optional IP check, default `false` =
  technical user + password only) and `AllowedIps` (required when the check is on: CIDR list of the SAP application servers), `TrustedProxies`, `OnlyOnPort`, `RulesVersion`, `DecisionTimeoutMs` (2500),
  `EventsLagLimitSeconds` (60), `DefaultMode`, `BlockVerdict` (`BLOCK` default | `HOLD`), `UnknownItemPolicy` (`REJECT` | `WATCH`),
  `BmHead`, lockout / password length / batch limits, `VerdictLink` (the `view_url` of a decision: `Enabled`, `ValidDays`, `BaseUrlKey` = `POGOV_PORTAL` in API_BASE_URL, optional `PortalBaseUrl`). HTTPS on 8443: `_KestrelHttpsExample` (rename to `Kestrel` in production).
  Technical users are managed on `/admin/sap`. Full description: `docs/sap/README.md`.
- `Tool1:ReducedLabel` — `false` (default) labels breaches exactly like the running v1.1.4 page; `true` uses "Recommend Reduced Qty" as described in the v1.1.4 README.

`Admin/appsettings.json`: `PortalSettings:UseHttps` (`false` for plain `http://host:port`; `true` once the portal is served over https — Secure cookie, HSTS, http→https redirect), `MasterApiSettings` (GetAllApi URL + encoded static token), `ApiNamesSettings` (task names),
`AppConfigurationSettings:ProxyValue` (1 = use the API_MASTER proxy columns) / `UserRevalidateInSeconds`, `PortalSettings:SessionIdleHours`, `StatusPollSeconds`; `Analytics:HowToVideoPath` for the how-to video (`wwwroot/video/how-to.mp4` by default — copy the video there).

### Deployment (Windows VM / IIS)

Publish both apps (`dotnet publish POGovApi -c Release -o out/api`, same for `Admin`), host each as an IIS site
(ASP.NET Core Hosting Bundle 8) or as a Windows service, serve the portal over HTTPS with the company certificate, and keep the API
reachable from the portal only (bind it to localhost or firewall it). Nightly backups are written to `BackupDir` in the v1.1.4 zip layout.

**Version:** set once in `Directory.Build.props` (`<Version>2.0.0</Version>`) for every project, or per build with
`dotnet publish … -p:Version=2.0.1`. It is compiled into the DLLs (file / product version) and shown on the sign-in page and
in the portal's top bar (`AppConstants.AppVersion` reads it from the assembly), next to the environment.

## API conventions (QPS)

The portal and the API talk exactly like QPS (the only exception is the SAP-facing `/api/sap/v1/*`, whose paths, snake_case
JSON, Basic authentication and error body are fixed by the SAP API specification — `docs/sap/README.md`; StaticTokenMiddleware,
X-Session-Token and the API master do not apply there):

* **Routes:** every controller is `[Route("api/v1/[Action]")]` with `[ApiController]`; each action is a `POST` taking a
  typed request object (ids, dates, filters, version… are properties — no route or query-string parameters) and returns
  `Ok(response)` where the response derives from `Domain.Entities.Base.BaseResponse` (`responseCode`, `responseMessage`,
  `recordId`). Data comes in `ApiDataResponse<T>.Data`; `GET` is used only by `GetAllApi` and `Health`. JSON property names
  are the C# names (`PropertyNamingPolicy = null`, as in QPS); the DTOs keep their v1.1.4 camelCase names through
  `[JsonPropertyName]`. Uploads stay `multipart/form-data` (files in `files`, inputs as fields: `IngestFile` takes `Key` /
  `Append`, `DataPut` takes `Key` / `Rows` / `UploadId` / `Label`, `RunSave` takes `Meta`); exports stay binary
  (Excel / CSV / zip, toast text in `X-Export-Message` / `X-Message`).
* **Errors:** `responseCode` = the HTTP status (400, 401, 403, 404, 409, 503…), `responseMessage` = the v1.1.4 text,
  `Data` = the extra payload (e.g. 409 `{conflict, byOthers, seq}`, 403 `{mustChange:true}`). The portal adds its own
  codes: 1000 task name not in the API master, 1001 HTML/XML answer, 1002 empty answer, 1003 API not reachable / timeout,
  1004 any other error.
* **API master:** the portal never builds URLs. At start-up `Admin/Program.cs` calls
  `CallingAPI<ApiMasterRes, …>(AllApiNames.MasterApi, …)` = `GetAllApi` (`MasterApiSettings` in `Admin/appsettings.json`) and
  keeps the rows of `API_MASTER` (`database/sqlserver/04_api_master.sql`, procedure `PRO_GET_ALL_API`) in `AllApi.ApiDetails`.
  If the API is down then, the portal logs it and loads the list on the first call. Every call is
  `ApiMasterService.CallingAPI<ApiDataResponse<T>, TReq>(AllApiNames.PO_…, request)` (`Application/Interfaces/V1/IAPICall.cs`,
  `Infrastructure/Services/V1/APICallService.cs`), plus `CallingAPIUpload` (multipart) and `CallingAPIDownload` (file bytes,
  name, type, X-* headers). The row gives URL, method, content type, timeout (seconds) and, with
  `AppConfigurationSettings:ProxyValue = 1`, the proxy (`Api_Proxy:Api_Port`, `Api_Username` / `Api_Pwd`).
* **Two tokens:** `Authorization: Bearer <static API token>` identifies the portal — `StaticTokenMiddleware` checks it on
  every `api/v1/*` call except `Health` against `JwtSettings:SecretKey` decoded with MyNewEncDec (the same encoded text is
  in `MasterApiSettings:Api_Authorization` and `API_MASTER.Api_Authorization`; the portal decodes it). The signed-in user is
  identified by `X-Session-Token: <session token>` (from `AuthLogin`, kept in the portal's auth cookie claims and read by
  `ISessionTokenAccessor`): `SessionTokenAuthenticationHandler` turns it into the user and roles, so every role check stays
  on the server (401 "Please log in", 403 "Not allowed" / the action's own message, 403 `{mustChange}` until the password is
  changed). The portal re-checks the session (`PO_AUTH_ME`) every `AppConfigurationSettings:UserRevalidateInSeconds`.
* **CORS / origin:** policy `AllowBlazorApp` from `Cors:AllowBlazorApp` (`POGovApi/appsettings.json`); a browser request
  with an `Origin` outside that list gets 403 "Origin not allowed" (the portal calls the API from its server, without `Origin`).
* **Swagger** (`/swagger`, Development): authorise with both the Bearer (static token) and `X-Session-Token`.

### Adding an API

1. **Action** on a controller in `POGovApi/Controllers/V1` (`[HttpPost]`, a request class from `Domain/Entities/Request`
   or `Application/DTOs`, `return Success(data)` / `Ok(response)`; role checks with `RequireStaff()` / `RequireRole(…)`).
2. **API_MASTER row** — add it to the seed list in `database/sqlserver/04_api_master.sql`
   (`(N'<Action>', N'PO_<NAME>', N'<Action>', N'POST', N'application/json', <timeout s>, N'<description>')`) and run the script
   (it only inserts missing task names), or insert the row by hand on each server.
3. **AllApiNames** — `public static string PO_<NAME> { get; set; } = nameof(PO_<NAME>);` in
   `Domain/Entities/Common/AllApiNames.cs` and `public string? PO_<NAME> { get; set; }` in `ApiNames.cs`.
4. **ApiNamesSettings** — `"PO_<NAME>": "PO_<NAME>"` in `Admin/appsettings.json`.
5. Call it from the portal: `ApiMasterService.CallingAPI<ApiDataResponse<T>, TReq>(AllApiNames.PO_<NAME>, req)` and restart
   the portal (it reads API_MASTER at start-up).

`tests/POGovernance.Tests/Architecture/ApiMasterConventionTests` fails when one of steps 1–4 is missing (it also checks that
`POGovApi/Controllers/Sap` serves exactly the four spec paths with the `SapBasic` scheme).

## Object mapping

The solution has **its own small object mapper** in `Application/Mapping` instead of the AutoMapper package (AutoMapper 13.0.1
had known high-severity vulnerabilities — GHSA-rvv3-g6hj-g44x, GHSA-gpwp-5797-mjff, GHSA-6vhm-j9h7-f9gh — and was referenced
but never used). It keeps AutoMapper's everyday API, so code reads the same, with no third-party dependency.

**Declare maps** in a `MapProfile` (public, non-abstract, parameterless constructor):

```csharp
using Application.Mapping;

public sealed class UserProfile : MapProfile
{
    public UserProfile()
    {
        CreateMap<AppUser, UserDto>()
            .ForMember(d => d.DisplayName, o => o.MapFrom(s => s.Name ?? s.Email))   // computed member
            .ForMember(d => d.PasswordHash, o => o.Ignore())                         // left alone
            .AfterMap((s, d) => d.Summary = $"{d.DisplayName} ({d.Role})");        // after the members
        CreateMap<Address, AddressDto>().ReverseMap();                               // both directions
        CreateMap<Money, string>().ConvertUsing(m => m.ToString());                  // whole-type converter
    }
}
```

**Use it** through DI — the API registers it in `POGovApi/Program.cs` with `builder.Services.AddMapping()`
(`Application/DIResolver/MappingRegistration.cs`; pass assemblies to scan others: `AddMapping(typeof(X).Assembly)`):

```csharp
public sealed class UsersService(IMapper mapper) { … mapper.Map<UserDto>(user) … mapper.Map<List<UserDto>>(users) … mapper.Map(src, existing) … }
```

`AddMapping` finds the profiles, **validates them at start-up** (`AssertConfigurationIsValid`: a destination member with no
source of the same name and no `ForMember`, a nested type without a map, a `ForMember` for a member that does not exist, a
destination that cannot be constructed — all problems in one error, the API does not start) and registers `MapperConfiguration`
and `IMapper` as singletons (thread-safe, the plan per map is built once). Outside DI:
`new MapperConfiguration(new UserProfile()).CreateMapper()` or `new MapperConfiguration(cfg => cfg.CreateMap<A, B>())`.

**Rules** (`Application/Mapping/Mapper.cs`):
* Members match **by name, case-insensitive**: public properties / fields of the source → public settable (or `init`)
  properties / non-readonly fields of the destination. A destination without a parameterless constructor (records, immutable
  classes) is built through the public constructor with the most parameters that all match source members (or have defaults).
* Values are converted to the destination type: a declared map (nested objects, also for a base type / interface of the
  source) → a new object; collections (array, `List`, `IList`, `ICollection`, `IEnumerable`, `IReadOnlyList`,
  `IReadOnlyCollection`, `HashSet`, `ISet`) → a **new** collection, element by element; `null` → empty collection or `default`;
  anything → `string` (invariant culture); `T` ↔ `T?` (blank string → null); enums from a name (case-insensitive) or a number,
  enum → enum by name then number; string → `Guid`; `DateTime` → `DateTimeOffset`; other numbers / `IConvertible` with
  `Convert.ChangeType` (invariant culture). An assignable value of a non-collection type is copied **by reference**.
* Errors are `MappingException` with the map and member in the message ("No map from User to UserDto - add
  CreateMap<User, UserDto>() to a MapProfile", "User -> UserDto, member 'Limit': …"). A reference cycle stops after 64 levels.
* Not supported (on purpose — keep it small): flattening (`Customer.Name` → `CustomerName`, use `MapFrom`), `ProjectTo` /
  `IQueryable`, value resolver / type converter classes (use `MapFrom` / `ConvertUsing` lambdas), conditions, mapping into
  existing nested objects (nested members get a new object), dictionaries (copied by reference when assignable).

Do not add the AutoMapper package (or `AutoMapper.Extensions.*`) again: `tests/POGovernance.Tests/Architecture/NoAutoMapperTests`
fails if any project references it.

## Testing

```bash
dotnet test
# + the SQL Server store tests (skipped otherwise; each run creates and drops its own database):
POGOV_SQLSERVER_TEST="Server=localhost,1433;User Id=sa;Password=…;TrustServerCertificate=True" dotnet test
```

Most tests are **parity tests**: a Node script in `tests/parity/<area>/` runs the original functions extracted
from `legacy/python-app/app/index.html` (Tool 1, Tool 2 and Recommendation: from the v1.1.6 page `legacy/v1.1.6/app/index.html`)
on a fixture dataset and writes the expected results; the xUnit tests check that the C# port
(the `DecisionEngine` layer) returns the same decisions, quantities, reasons, texts and Excel output. To regenerate the expected results after a deliberate rule change, run the
harness again (each harness has the command in its header comment). The multi concept rule was changed on purpose
after v1.1.6: `tests/parity/rules/multi-concept.js` is its JavaScript reference (a new `runEngineA` plus exact text changes
in the result painters), loaded on top of the legacy page by the Tool 1 and Tool 2 harnesses. `tests/POGovernance.Tests/Architecture` checks that
`DecisionEngine` stays dependency-free. `tests/POGovernance.Tests/Sap` covers the SAP interface: the verdict mapping (every engine
outcome, Block → HOLD / BLOCK), input normalisation, idempotency / 409 / timeout → 503, events (parking, duplicates, LATE), the
IP allow-list, and contract tests that compare the classes and real answers with `po-governance-sap-api.yaml` (YamlDotNet, test
project only); `tests/POGovernance.Tests/SqlServer/SapSqlServerTests` runs the PRO_SAP_* procedures on SQL Server.
`tests/POGovernance.Tests/Mapping/MapperTests` covers the object mapper (conventions, conversions, nested maps, collections,
records, `ForMember` / `ReverseMap` / `AfterMap` / `ConvertUsing`, errors, validation, DI registration).
`tests/POGovernance.Tests/Tool1/MultiConceptStep1Tests` / `Step2Tests` / `Step3Tests` and `Platform/ExceptionApprovalTests` cover the multi concept rule beyond the shared
fixture (several brands, absolute block on a Q1, BOBs, the Entry / Mid / Fashion minimum and the Hold); `Ingest/EmfUploadTests` and `Portal/EmfRejectedBoxTests` the Entry / Mid / Fashion upload.

## Documents

- `docs/user-manual/PO-Governance-User-Manual.md` (+ `.pdf`) — user manual for buyers, category heads, planners and admins.
- `docs/security/Login-Process-By-Role.md` (+ `.pdf`) — sign-in and first screens of each role (buyer, category head, planner, admin, built-in admin) with every stored procedure call, step by step.
- `docs/data-setup/Data-Setup-Process.md` (+ `.pdf`) — the current data source and structure: datasets, tables, manifest, upload / clear / restore / parameter steps with their stored procedures, columns per dataset, and how to switch to a real-time source keeping the structure.
- `docs/security/Login-Flow.md` (+ `.pdf`) — the sign-in flow step by step: registration, sign-in, checks while working, how a session ends, messages, troubleshooting.
- `docs/security/HRMS-Login.md` (+ `.pdf`) — employee sign-in with Employee ID + HRMS password (only registered employees; QPS gaps found and how they are closed; HRMS set-up).
- `docs/data-automation/Data-Setup-Automation-Design.md` (+ `.pdf`) — design for replacing the manual Data Setup uploads with direct pulls from the source systems (SQL Server linked server or API) and the live SAP position.
- `docs/sap/SAP-API-Reference.md` (+ `.pdf`) — the SAP endpoints with requests and responses, for SAP programmers.
- `docs/database/er-diagram.png` — the database entity diagram.
- `docs/CONVERSION-GUIDE.md` — conventions used for the port.
- `docs/ui/*.md` — screen specifications (what each screen shows and where it comes from).
- `docs/sap/README.md` — the SAP R/3 interface for the SAP / ABAP team and admins (connection, technical users, IP allow-list, examples, verdict mapping, reason codes, shadow / live, timing, pending items).
- `database/README.md` — database setup and moving from v1.1.4.
- `legacy/python-app/DEVELOPER-HANDOVER.md` — the v1.1.4 handover (business rules, SAP / BW plans).
