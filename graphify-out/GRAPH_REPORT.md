# Graph Report - senyth  (2026-09-11)

## Corpus Check
- 77 files · ~355,677 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 262 nodes · 331 edges · 41 communities (16 shown, 21 thin omitted)
- Extraction: 99% EXTRACTED · 1% INFERRED · 0% AMBIGUOUS · INFERRED: 3 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- Database Schema Migrations
- Service Order API
- Frontend Interaction Layer
- Entity Framework Data Model
- Customer Management API
- Application Controller Structure
- Development Launch Settings
- Authentication and Access
- Service Catalog API
- Project Dependencies
- Order Status Migration
- User Access Migration
- Order Image Migration
- Image Schema Migration
- Service Portal Features
- Oracle Persistence Stack
- Static Web Assets
- Theme Preference Toggle
- Senyth Brand Identity
- Red Brown Fluid Artwork
- Purple Wave Artwork
- Purple Nebula Artwork
- Ringed Planet Scene
- Mountain Landscape Artwork
- Purple Cosmic Nebula
- Purple Wave Background
- Liquid Abstract Artwork
- Crescent Mountain Scene
- Planet Spacecraft Scene
- Purple Nebula
- Night Sky Artwork
- Red Black Liquid Texture
- Purple Curved Background
- Planet Spacecraft Artwork
- Mountain Lake Artwork
- Purple Modern Background
- Purple Wavy Background

## God Nodes (most connected - your core abstractions)
1. `Os` - 18 edges
2. `AppDbContext` - 17 edges
3. `senyth.Migrations` - 17 edges
4. `senyth.Data` - 15 edges
5. `OsController` - 10 edges
6. `OsImagem` - 9 edges
7. `Cliente` - 9 edges
8. `Servico` - 8 edges
9. `render()` - 8 edges
10. `senyth.Models` - 8 edges

## Surprising Connections (you probably didn't know these)
- `OsController` --references--> `AppDbContext`  [EXTRACTED]
  Controllers/OsController.cs → Data/AppDbContext.cs
- `AppDbContext` --references--> `Os`  [EXTRACTED]
  Data/AppDbContext.cs → Models/Os.cs
- `ClienteController` --references--> `AppDbContext`  [EXTRACTED]
  Controllers/ClienteController.cs → Data/AppDbContext.cs
- `ServicoController` --references--> `AppDbContext`  [EXTRACTED]
  Controllers/ServicoController.cs → Data/AppDbContext.cs
- `AppDbContext` --references--> `Cliente`  [EXTRACTED]
  Data/AppDbContext.cs → Models/Cliente.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Service Management Workflow** — wwwroot_index_client_registry, wwwroot_index_service_catalog, wwwroot_index_service_order_management [EXTRACTED 1.00]

## Communities (41 total, 21 thin omitted)

### Community 0 - "Database Schema Migrations"
Cohesion: 0.07
Nodes (17): senyth.Migrations, Migration, MigrationBuilder, ModelBuilder, inicial, MigrationBuilder, ModelBuilder, initial2 (+9 more)

### Community 1 - "Service Order API"
Cohesion: 0.11
Nodes (22): HttpGet, HttpPost, HttpPut, IActionResult, List, Task, OsController, IFormFile (+14 more)

### Community 2 - "Frontend Interaction Layer"
Cohesion: 0.17
Nodes (18): api(), edit(), empty(), escapeHtml(), formatDateTime(), formatMoney(), goTo(), labels (+10 more)

### Community 3 - "Entity Framework Data Model"
Cohesion: 0.12
Nodes (15): ModelBuilder, AppDbContext, ClienteDB, OsDB, OsImagemDB, ServicoDB, AppDbContextFactory, DbContext (+7 more)

### Community 4 - "Customer Management API"
Cohesion: 0.15
Nodes (13): ControllerBase, HttpGet, HttpPost, HttpPut, IActionResult, Task, ClienteController, Cliente (+5 more)

### Community 5 - "Application Controller Structure"
Cohesion: 0.17
Nodes (7): senyth.Controllers, senyth.Data, senyth.Models, DateTime, ModelBuilder, AppDbContextModelSnapshot, ModelSnapshot

### Community 6 - "Development Launch Settings"
Cohesion: 0.13
Nodes (15): ASPNETCORE_ENVIRONMENT, applicationUrl, commandName, dotnetRunMessages, environmentVariables, launchBrowser, applicationUrl, commandName (+7 more)

### Community 7 - "Authentication and Access"
Cohesion: 0.19
Nodes (11): AllowAnonymous, Authorize, HttpGet, HttpPost, IActionResult, Task, AuthController, LoginRequest (+3 more)

### Community 8 - "Service Catalog API"
Cohesion: 0.18
Nodes (11): HttpGet, HttpPost, HttpPut, IActionResult, Task, ServicoController, Servico, Descricao (+3 more)

### Community 9 - "Project Dependencies"
Cohesion: 0.22
Nodes (8): net10.0, Microsoft.AspNetCore.Authentication.JwtBearer (10.0.12), Microsoft.AspNetCore.OpenApi (10.0.12), Microsoft.EntityFrameworkCore (10.0.12), Microsoft.EntityFrameworkCore.Tools (10.0.12), Oracle.EntityFrameworkCore (10.23.26301), Swashbuckle.AspNetCore (10.2.3), Microsoft.NET.Sdk.Web

### Community 10 - "Order Status Migration"
Cohesion: 0.25
Nodes (4): MigrationBuilder, DateTime, ModelBuilder, statusOS

### Community 11 - "User Access Migration"
Cohesion: 0.25
Nodes (4): MigrationBuilder, DateTime, ModelBuilder, AdicionarUsuariosAcesso

### Community 12 - "Order Image Migration"
Cohesion: 0.29
Nodes (3): MigrationBuilder, ModelBuilder, AdicionarImagensOs

### Community 13 - "Image Schema Migration"
Cohesion: 0.29
Nodes (3): MigrationBuilder, ModelBuilder, imagens

### Community 14 - "Service Portal Features"
Cohesion: 0.29
Nodes (7): Client Registry, Login Authentication, Service Management Dashboard, Order Image Attachments, Order Status Tracking, Service Catalog, Service Order Management

### Community 15 - "Oracle Persistence Stack"
Cohesion: 0.50
Nodes (4): Oracle 19c Database Service, Persistent Oracle Data Volume, Debug Build Artifact Manifest, Oracle Entity Framework Provider

## Knowledge Gaps
- **76 isolated node(s):** `DataFinalizacao`, `Id`, `IdCliente`, `IdServico`, `Imagens` (+71 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 120 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **21 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `senyth.Data` connect `Application Controller Structure` to `Database Schema Migrations`, `Entity Framework Data Model`, `Order Status Migration`, `User Access Migration`, `Order Image Migration`, `Image Schema Migration`?**
  _High betweenness centrality (0.243) - this node is a cross-community bridge._
- **Why does `AppDbContext` connect `Entity Framework Data Model` to `Service Catalog API`, `Service Order API`, `Customer Management API`, `Application Controller Structure`?**
  _High betweenness centrality (0.161) - this node is a cross-community bridge._
- **Why does `OsController` connect `Service Order API` to `Entity Framework Data Model`, `Customer Management API`, `Application Controller Structure`?**
  _High betweenness centrality (0.074) - this node is a cross-community bridge._
- **What connects `DataFinalizacao`, `Id`, `IdCliente` to the rest of the system?**
  _76 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Database Schema Migrations` be split into smaller, more focused modules?**
  _Cohesion score 0.07057057057057058 - nodes in this community are weakly interconnected._
- **Should `Service Order API` be split into smaller, more focused modules?**
  _Cohesion score 0.10582010582010581 - nodes in this community are weakly interconnected._
- **Should `Entity Framework Data Model` be split into smaller, more focused modules?**
  _Cohesion score 0.12418300653594772 - nodes in this community are weakly interconnected._