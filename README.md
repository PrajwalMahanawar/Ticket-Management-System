# ASP.NET Core Ticket Management System

This project is a simple ticket management system built with C#, ASP.NET Core MVC, Entity Framework Core, and SQL Server. It supports user login, ticket creation, ticket assignment, status updates, role-based access, and persistent storage in a SQL Server database.

The project is intentionally kept small and easy to understand, making it suitable for learning, academic submission, demos, and as a base for a larger helpdesk or support-management application.

## Core Features

- Login with cookie-based authentication
- Role-based authorization for Admin, Agent, and User accounts
- Create support tickets
- View ticket list
- View ticket details
- Assign tickets to agents
- Update ticket status
- Store users and tickets in SQL Server
- Use Entity Framework Core for database access
- Razor views for server-rendered UI

## Tech Stack

| Layer | Technology | Purpose |
| --- | --- | --- |
| Programming Language | C# | Main backend language used to build controllers, models, view models, and application logic |
| Web Framework | ASP.NET Core MVC | Handles routing, controllers, Razor views, authentication middleware, and request processing |
| UI Rendering | Razor Views | Generates dynamic HTML pages from server-side C# models |
| ORM | Entity Framework Core | Maps C# model classes to SQL Server tables and handles database queries |
| Database | SQL Server | Stores users, tickets, assignments, ticket status, and priority data |
| Authentication | ASP.NET Core Cookie Authentication | Keeps users logged in through secure authentication cookies |
| Authorization | ASP.NET Core Role Authorization | Restricts ticket assignment and status updates based on user role |
| Styling | CSS | Provides the layout and visual design for the application |

## High-Level Architecture

The application follows the ASP.NET Core MVC pattern. MVC separates the application into Models, Views, and Controllers so that business data, UI, and request-handling logic remain organized.

```mermaid
flowchart TD
    Browser["User Browser"] --> Routing["ASP.NET Core Routing"]
    Routing --> Auth["Authentication & Authorization Middleware"]
    Auth --> Controller["MVC Controllers"]
    Controller --> ViewModel["View Models"]
    Controller --> DbContext["ApplicationDbContext"]
    DbContext --> EF["Entity Framework Core"]
    EF --> SQL["SQL Server Database"]
    Controller --> Razor["Razor Views"]
    Razor --> Browser
```

### Architecture Explanation

The browser sends HTTP requests to the ASP.NET Core application. Routing decides which controller action should handle the request. Authentication middleware checks whether the user is logged in, and authorization checks whether the user has permission to access the requested feature.

Controllers contain the request-handling logic. They read data from the database through `ApplicationDbContext`, prepare data for the UI using models or view models, and return Razor views. Razor views generate HTML that is sent back to the browser.

## Project Folder Structure

```text
ticket management system/
├── Controllers/
│   ├── AccountController.cs
│   └── TicketsController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Database/
│   └── schema.sql
├── Models/
│   ├── AppUser.cs
│   └── Ticket.cs
├── ViewModels/
│   ├── LoginViewModel.cs
│   ├── TicketAssignViewModel.cs
│   ├── TicketCreateViewModel.cs
│   └── TicketStatusViewModel.cs
├── Views/
│   ├── Account/
│   ├── Shared/
│   └── Tickets/
├── wwwroot/
│   └── css/
├── Program.cs
├── appsettings.json
└── TicketManagementSystem.csproj
```

### Folder Responsibilities

| Folder/File | Responsibility |
| --- | --- |
| `Controllers` | Contains request-handling classes. Controllers receive browser requests and return responses. |
| `Data` | Contains the EF Core database context used to communicate with SQL Server. |
| `Database` | Contains a SQL script for manually creating and seeding the database. |
| `Models` | Contains database entity classes such as `AppUser` and `Ticket`. |
| `ViewModels` | Contains classes designed specifically for form input and view data. |
| `Views` | Contains Razor UI pages rendered by controller actions. |
| `wwwroot` | Contains static files such as CSS. |
| `Program.cs` | Configures services, middleware, routing, authentication, and application startup. |
| `appsettings.json` | Stores configuration values such as the SQL Server connection string. |
| `TicketManagementSystem.csproj` | Defines the .NET project and NuGet package dependencies. |

## MVC Flow

```mermaid
flowchart LR
    Request["HTTP Request"] --> Controller["Controller Action"]
    Controller --> Model["Model / ViewModel"]
    Controller --> Database["Database via EF Core"]
    Database --> Controller
    Controller --> View["Razor View"]
    View --> Response["HTML Response"]
```

### MVC Components Used

**Models**

Models represent the core data of the system. This project has two main models:

- `AppUser`: Represents a system user.
- `Ticket`: Represents a support ticket.

**Views**

Views are Razor `.cshtml` files. They display forms, tables, details pages, and buttons to the user. For example:

- `Views/Account/Login.cshtml` displays the login form.
- `Views/Tickets/Index.cshtml` displays all visible tickets.
- `Views/Tickets/Create.cshtml` displays the create-ticket form.
- `Views/Tickets/Assign.cshtml` displays the assignment form.
- `Views/Tickets/UpdateStatus.cshtml` displays the status update form.

**Controllers**

Controllers receive requests and decide what should happen.

- `AccountController` handles login and logout.
- `TicketsController` handles ticket listing, creation, details, assignment, and status updates.

## Authentication Flow

The application uses ASP.NET Core Cookie Authentication. When a user logs in successfully, the application creates a set of claims and stores them in an authentication cookie.

```mermaid
sequenceDiagram
    participant User
    participant Browser
    participant AccountController
    participant Database
    participant CookieAuth

    User->>Browser: Enters email and password
    Browser->>AccountController: POST /Account/Login
    AccountController->>Database: Find matching user
    Database-->>AccountController: Return user record
    AccountController->>CookieAuth: Create claims and sign in
    CookieAuth-->>Browser: Send authentication cookie
    Browser->>AccountController: Future requests include cookie
```

### Login Details

The login form sends the email and password to `AccountController.Login`. The controller checks the `Users` table through `ApplicationDbContext`. If a matching user is found, the application creates claims for:

- User ID
- Name
- Email
- Role

These claims are stored in a cookie. The cookie allows ASP.NET Core to identify the user on later requests without requiring the user to log in again.

## Authorization and Roles

The system has three roles:

| Role | Permissions |
| --- | --- |
| User | Can log in, create tickets, view their own tickets, and view ticket details for their own tickets |
| Agent | Can view tickets, view details, and update ticket status |
| Admin | Can view tickets, assign tickets, and update ticket status |

Authorization is enforced using ASP.NET Core role attributes such as:

```csharp
[Authorize(Roles = "Admin")]
```

and:

```csharp
[Authorize(Roles = "Admin,Agent")]
```

This keeps restricted actions protected at the controller level.

## Ticket Creation Flow

```mermaid
sequenceDiagram
    participant User
    participant Browser
    participant TicketsController
    participant EFCore
    participant SQLServer

    User->>Browser: Opens Create Ticket page
    Browser->>TicketsController: GET /Tickets/Create
    TicketsController-->>Browser: Return create form
    User->>Browser: Submits ticket details
    Browser->>TicketsController: POST /Tickets/Create
    TicketsController->>EFCore: Add new Ticket entity
    EFCore->>SQLServer: INSERT ticket record
    SQLServer-->>EFCore: Save successful
    TicketsController-->>Browser: Redirect to ticket details
```

When a ticket is created, the system stores:

- Title
- Description
- Priority
- Initial status as `Open`
- Created date
- User who created the ticket

## Ticket Assignment Flow

Only Admin users can assign tickets.

```mermaid
flowchart TD
    Admin["Admin User"] --> AssignPage["Open Assign Ticket Page"]
    AssignPage --> LoadAgents["Load Admin and Agent Users"]
    LoadAgents --> SelectAgent["Select Assigned Agent"]
    SelectAgent --> Save["Save Assignment"]
    Save --> UpdateTicket["Update Ticket.AssignedToId"]
    UpdateTicket --> SQL["Save Changes in SQL Server"]
```

The assignment page loads users whose role is `Agent` or `Admin`. The selected user is saved into the ticket's `AssignedToId` field.

## Ticket Status Update Flow

Admin and Agent users can update ticket status.

```mermaid
stateDiagram-v2
    [*] --> Open
    Open --> InProgress
    InProgress --> Resolved
    Resolved --> Closed
    InProgress --> Closed
    Open --> Closed
```

The supported ticket statuses are:

- `Open`
- `InProgress`
- `Resolved`
- `Closed`

The status is stored as an enum in C# and as an integer in SQL Server.

## Database Design

The database has two main tables:

- `Users`
- `Tickets`

```mermaid
erDiagram
    Users {
        int Id PK
        nvarchar Name
        nvarchar Email
        nvarchar Password
        int Role
    }

    Tickets {
        int Id PK
        nvarchar Title
        nvarchar Description
        int Status
        int Priority
        datetime CreatedAt
        datetime UpdatedAt
        int CreatedById FK
        int AssignedToId FK
    }

    Users ||--o{ Tickets : creates
    Users ||--o{ Tickets : assigned_to
```

### Entity Relationships

Each ticket must have a creator. This is stored through `CreatedById`.

Each ticket may optionally have an assigned user. This is stored through `AssignedToId`.

The `CreatedById` relationship is required because every ticket needs a creator. The `AssignedToId` relationship is optional because a ticket may start as unassigned.

## Entity Framework Core Usage

Entity Framework Core is used as the Object Relational Mapper. Instead of writing SQL queries directly inside controllers, the application works with C# objects.

For example, the application can query tickets like this:

```csharp
var tickets = _context.Tickets
    .Include(ticket => ticket.CreatedBy)
    .Include(ticket => ticket.AssignedTo)
    .OrderByDescending(ticket => ticket.CreatedAt);
```

EF Core translates this into SQL queries for SQL Server.

### ApplicationDbContext

`ApplicationDbContext` inherits from `DbContext`. It exposes two `DbSet` properties:

```csharp
public DbSet<AppUser> Users => Set<AppUser>();
public DbSet<Ticket> Tickets => Set<Ticket>();
```

These represent the database tables.

The context also configures:

- Unique email addresses for users
- Ticket creator relationship
- Ticket assignee relationship
- Seed data for demo users

## SQL Server Usage

SQL Server is the persistent database for the application. The connection string is stored in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TicketManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

If your SQL Server instance uses a different server name, username, or password, update this connection string before running the project.

## Request Lifecycle

```mermaid
flowchart TD
    Start["Browser sends request"] --> Middleware["ASP.NET Core Middleware Pipeline"]
    Middleware --> StaticFiles["Static Files Middleware"]
    StaticFiles --> Routing["Routing Middleware"]
    Routing --> Authentication["Authentication Middleware"]
    Authentication --> Authorization["Authorization Middleware"]
    Authorization --> Controller["Controller Action"]
    Controller --> EFCore["Entity Framework Core"]
    EFCore --> Database["SQL Server"]
    Database --> EFCore
    EFCore --> Controller
    Controller --> Razor["Razor View"]
    Razor --> End["HTML sent to browser"]
```

The middleware pipeline is configured in `Program.cs`. The important middleware calls are:

```csharp
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
```

The order matters. Authentication must run before authorization so the application knows who the user is before checking permissions.

## Demo Users

| Role | Email | Password |
| --- | --- | --- |
| Admin | admin@example.com | admin123 |
| Agent | agent@example.com | agent123 |
| User | user@example.com | user123 |

## Setup Instructions

### Prerequisites

Install:

- .NET 8 SDK
- SQL Server
- SQL Server command-line tools or SQL Server Management Studio

### Option 1: Create Database with SQL Script

Run:

```bash
sqlcmd -S localhost -i Database/schema.sql
```

This creates the `TicketManagementDb` database, creates the required tables, and inserts demo users.

### Option 2: Create Database with EF Core Migrations

Install the EF Core CLI tool:

```bash
dotnet tool install --global dotnet-ef
```

Create and apply the migration:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Run the Application

```bash
dotnet restore
dotnet run
```

Then open the localhost URL shown in the terminal.

## Main Application Files

### `Program.cs`

Configures:

- MVC controllers and views
- SQL Server database connection
- Cookie authentication
- HTTP request pipeline
- Default route

### `AccountController.cs`

Handles:

- Login page
- Login form submission
- Cookie sign-in
- Logout

### `TicketsController.cs`

Handles:

- Ticket list
- Ticket details
- Ticket creation
- Ticket assignment
- Ticket status updates

### `AppUser.cs`

Represents a user account. It contains:

- ID
- Name
- Email
- Password
- Role

### `Ticket.cs`

Represents a support ticket. It contains:

- ID
- Title
- Description
- Status
- Priority
- Created date
- Updated date
- Creator
- Assigned user

## Security Notes

This project uses plain-text passwords only to keep the sample easy to understand. In a production application, passwords should never be stored as plain text.

For production, replace the simple login implementation with:

- ASP.NET Core Identity
- Password hashing
- Password reset support
- Account lockout
- Email confirmation
- Stronger role and permission management

## Possible Future Enhancements

- Add user registration
- Add password hashing
- Add comments on tickets
- Add file attachments
- Add ticket categories
- Add email notifications
- Add dashboard charts
- Add search and filtering
- Add pagination
- Add audit logs
- Add unit and integration tests

## Summary

This project demonstrates how to build a database-backed ASP.NET Core MVC application using C#, Razor views, Entity Framework Core, SQL Server, cookie authentication, and role-based authorization. It shows the complete flow from browser request to controller, database access, Razor rendering, and response back to the user.
