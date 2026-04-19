# Learnings.md — DocumentManagementSystem Deep Technical Reference

> **Purpose**: This document is a complete learning guide for every file, every code approach, and every design decision in this system. It explains the *what*, *why*, *how*, and *where* for each file — including line-by-line logic, related files, and data flows.

---

## Table of Contents

1. [System Overview](#1-system-overview)
2. [Technology Stack](#2-technology-stack)
3. [Project Structure](#3-project-structure)
4. [Application Flow Diagrams](#4-application-flow-diagrams)
5. [Root Configuration Files](#5-root-configuration-files)
6. [Components — Core Shell](#6-components--core-shell)
7. [Components — Layout](#7-components--layout)
8. [Components — Pages](#8-components--pages)
9. [Components — Dialogs](#9-components--dialogs)
10. [Features — Data Layer](#10-features--data-layer)
11. [Features — Repository Layer](#11-features--repository-layer)
12. [Features — Service Layer](#12-features--service-layer)
13. [Features — Authentication Helpers](#13-features--authentication-helpers)
14. [Static Assets](#14-static-assets)
15. [Architecture Patterns Explained](#15-architecture-patterns-explained)
16. [Complete Login Flow (Step-by-Step)](#16-complete-login-flow-step-by-step)
17. [Complete CRUD Flow (Step-by-Step)](#17-complete-crud-flow-step-by-step)
18. [Role-Based Access Control](#18-role-based-access-control)

---

## 1. System Overview

**DocumentManagementSystem** is a web application for managing digital documents with role-based access control. Users can create, read, update, and delete documents, categories, and user accounts.

**Two roles exist:**
- **Admin** — Full CRUD on all modules (Documents, Categories, Users)
- **Staff** — Can only see and manage documents assigned to their account

**Key capabilities:**
- Cookie-based authentication via ASP.NET Core
- Role-based menu visibility (sidebar shows different items per role)
- MudBlazor UI component library for all visual elements
- MySQL database via Entity Framework Core + Pomelo provider
- MudThemeProvider for centralized theming from MainLayout.razor

---

## 2. Technology Stack

| Technology | Version | Purpose |
|---|---|---|
| .NET | 9.0 | Runtime framework |
| Blazor Server | Interactive | UI rendering mode — server-side rendering with SignalR |
| MudBlazor | 9.2.0 | UI component library (tables, dialogs, forms, navigation) |
| Entity Framework Core | 9.0.5 | ORM for database access |
| Pomelo.EntityFrameworkCore.MySql | 9.0.0 | MySQL provider for EF Core |
| MySQL (XAMPP) | — | Relational database |
| Cookie Authentication | Built-in | Session-based auth via `Microsoft.AspNetCore.Authentication.Cookies` |

**Why MudBlazor?** It provides pre-built Material Design components (MudTable, MudDialog, MudDrawer, MudAppBar, etc.) so all UI is consistent without writing raw HTML/CSS for complex widgets.

**Why Blazor Server (not WebAssembly)?** The app needs direct database access. Blazor Server runs C# on the server and sends UI diffs to the browser via SignalR — no API layer needed.

---

## 3. Project Structure

```
DocumentManagementSystem/
│
├── Components/                        ← ALL UI / RAZOR FILES
│   ├── App.razor                      ← HTML shell (head, body, scripts)
│   ├── Routes.razor                   ← Router + auth route handling
│   ├── _Imports.razor                 ← Global @using statements
│   │
│   ├── Layout/
│   │   ├── MainLayout.razor           ← CORE: theme, sidebar, appbar, content
│   │   ├── EmptyLayout.razor          ← Minimal layout for login/register
│   │   └── NavMenu.razor              ← Sidebar navigation links (role-based)
│   │
│   ├── Pages/
│   │   ├── Home.razor                 ← Landing page with metrics
│   │   ├── Dashboard.razor            ← Data overview page
│   │   ├── Login.razor                ← Sign-in form (HTML form POST)
│   │   ├── Register.razor             ← Account registration
│   │   ├── Logout.razor               ← Redirect-to-logout trigger
│   │   ├── DocumentManagement.razor   ← CRUD for documents
│   │   ├── CategoryManagement.razor   ← CRUD for categories (Admin only)
│   │   ├── UserManagement.razor       ← CRUD for users (Admin only)
│   │   └── Error.razor                ← Error display page
│   │
│   └── Dialogs/
│       ├── DocumentDialog.razor       ← Add/Edit document form
│       ├── CategoryDialog.razor       ← Add/Edit category form
│       ├── CategoryDetailsDialog.razor← View category details
│       ├── UserDialog.razor           ← Add/Edit user form
│       ├── ConfirmDialog.razor        ← Delete confirmation
│       └── MessageDialog.razor        ← Welcome/Logout confirmation
│
├── Features/                          ← ALL BACKEND LOGIC
│   ├── Data/
│   │   ├── AppDbContext.cs            ← EF Core DbContext + seed data
│   │   ├── Models/
│   │   │   ├── Document.cs            ← Document entity
│   │   │   ├── Category.cs            ← Category entity
│   │   │   └── User.cs                ← User entity
│   │   └── Enums/
│   │       └── UserRole.cs            ← Admin/Staff enum
│   │
│   ├── Repositories/
│   │   ├── Interfaces/
│   │   │   ├── IDocumentRepository.cs
│   │   │   ├── ICategoryRepository.cs
│   │   │   └── IUserRepository.cs
│   │   └── Implementations/
│   │       ├── DocumentRepository.cs
│   │       ├── CategoryRepository.cs
│   │       └── UserRepository.cs
│   │
│   ├── Services/
│   │   ├── Interfaces/
│   │   │   ├── IDocumentService.cs
│   │   │   ├── ICategoryService.cs
│   │   │   └── IUserService.cs
│   │   └── Implementations/
│   │       ├── DocumentService.cs
│   │       ├── CategoryService.cs
│   │       └── UserService.cs
│   │
│   └── Helpers/
│       ├── CustomAuthenticationStateProvider.cs
│       ├── AuthSessionKeys.cs
│       ├── AuthenticatedUserSession.cs
│       ├── LoginFormRequest.cs
│       └── RedirectToLogin.razor
│
├── Program.cs                         ← App entry point, DI, middleware, endpoints
├── appsettings.json                   ← Connection string + logging
├── DocumentManagementSystem.csproj     ← NuGet packages
└── wwwroot/
    ├── app.css                        ← Global styles
    └── favicon.png                    ← Site icon
```

**Why this structure?** It follows a **Feature-Sliced** approach: UI lives in `Components/`, all backend logic lives in `Features/`. Within Features, it follows clean architecture: Models → Repositories → Services. Each layer depends only on the layer below it.

---

## 4. Application Flow Diagrams

### Request Lifecycle

```
Browser → SignalR (Blazor Server) → Razor Component → Service → Repository → AppDbContext → MySQL
                                                                                    ↓
Browser ← SignalR (UI diff)      ← Razor Component ← Service ← Repository ← EF Core Result
```

### Authentication Flow

```
Login.razor (HTML form POST)
    → /auth/login (Program.cs endpoint)
        → UserService.AuthenticateAsync()
            → UserRepository.GetByUsernameAsync()
        → Cookie sign-in (HttpContext.SignInAsync)
        → Session storage (HttpContext.Session.SetString)
        → Redirect to home with ?welcome=FirstName
            → MainLayout.razor shows welcome dialog
```

### Page Rendering Flow

```
Request → Router (Routes.razor)
    → AuthorizeRouteView checks authentication
        → Authenticated? → MainLayout.razor wraps the page
            → MudAppBar (header)
            → MudDrawer (sidebar with NavMenu.razor)
            → MudMainContent → The actual page content
        → Not authenticated? → EmptyLayout.razor → RedirectToLogin.razor → /login
```

---

## 5. Root Configuration Files

### `DocumentManagementSystem.csproj` (Lines 1–24)

**Purpose**: MSBuild project file that defines the .NET SDK, target framework, and NuGet package dependencies.

**Key lines:**
- **Line 4** `<TargetFramework>net9.0</TargetFramework>` — Targets .NET 9
- **Lines 10–20** — Five NuGet packages:
  - `Microsoft.EntityFrameworkCore` — ORM core
  - `Microsoft.EntityFrameworkCore.Design` — Migration tooling (build-time only, `PrivateAssets=all`)
  - `Microsoft.EntityFrameworkCore.Tools` — CLI migration commands (build-time only)
  - `MudBlazor` — UI components
  - `Pomelo.EntityFrameworkCore.MySql` — MySQL database driver for EF Core

**Why Pomelo instead of Oracle's MySQL connector?** Pomelo has better EF Core integration, supports more MySQL features, and is the community-recommended provider.

**Related files**: Every `.cs` file depends on this for package resolution.

---

### `appsettings.json` (Lines 1–13)

**Purpose**: Application configuration. Contains the MySQL connection string used by EF Core.

**Key lines:**
- **Line 3** — Connection string: `server=localhost;port=3306;database=document_management_system;user=root;password=;`
  - Connects to XAMPP MySQL on default port 3306
  - Database name: `document_management_system`
  - Root user with no password (typical XAMPP default)

**Related files**: Read by `Program.cs` (line 46–47) via `builder.Configuration.GetConnectionString("DefaultConnection")`.

---

### `Program.cs` (Lines 1–143)

**Purpose**: The application entry point. Configures ALL services (DI), middleware, authentication, and HTTP endpoints.

**This is the most critical file in the system — it wires everything together.**

#### Service Registration (Lines 18–58)

| Lines | What it registers | Why |
|---|---|---|
| 20–21 | `AddRazorComponents().AddInteractiveServerComponents()` | Enables Blazor Server interactive rendering |
| 23 | `AddCascadingAuthenticationState()` | Makes auth state available to all components via `<CascadingAuthenticationState>` |
| 24 | `AddHttpContextAccessor()` | Allows Blazor components to access `HttpContext` (for session/cookies) |
| 26–32 | `AddSession()` | Configures session cookies with 8-hour timeout |
| 33–39 | `AddAuthentication().AddCookie()` | Sets up cookie-based auth. Login path = `/login` |
| 41 | `AddMudServices()` | Registers MudBlazor's dialog, snackbar, and popover services |
| 42 | `AddScoped<ProtectedSessionStorage>()` | Browser session storage (encrypted) for Blazor interactive state |
| 43–44 | `AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>()` | **Key**: Replaces the default auth state provider with our custom one. Line 44 also registers it as itself so pages can inject `CustomAuthenticationStateProvider` directly |
| 49–50 | `AddDbContext<AppDbContext>()` | EF Core with MySQL using `ServerVersion.AutoDetect` |
| 52–58 | Six `AddScoped` calls | Registers all 3 repository pairs + 3 service pairs for DI |

#### Database Migration (Lines 62–66)

```csharp
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}
```

**Why?** Automatically applies pending migrations on startup. No need to manually run `Update-Database`.

#### Middleware Pipeline (Lines 68–78)

Order matters! Each middleware runs in the order registered:
1. `UseRouting()` — URL matching
2. `UseSession()` — Session middleware (must be before auth)
3. `UseAuthentication()` — Reads auth cookies
4. `UseAuthorization()` — Checks `[Authorize]` attributes
5. `UseAntiforgery()` — CSRF protection

#### Login Endpoint (Lines 80–115)

```
POST /auth/login
```

This is a **Minimal API endpoint**, not a Razor page. It receives form data via `[FromForm] LoginFormRequest`.

**Flow:**
1. **Line 85**: Calls `UserService.AuthenticateAsync()` — looks up user by username, compares password
2. **Line 86–90**: If null → redirect back to `/login?error=1`
3. **Lines 92–98**: Creates claims (NameIdentifier, Name, GivenName, Surname, Role)
4. **Lines 101–104**: Signs in with cookie authentication
5. **Lines 106–110**: Stores session data using `AuthSessionKeys` constants
6. **Lines 112–114**: Redirects to target URL with `?welcome=FirstName` query parameter

**Why a raw POST endpoint instead of Blazor form?** Blazor Server can't do HTTP redirects or set cookies directly because it runs over SignalR. The login form uses `data-enhance="false"` to force a standard HTML form submission outside of Blazor.

#### Logout Endpoint (Lines 117–122)

```
GET /auth/logout
```

Signs out the cookie, clears the session, redirects to `/login`.

**Related files**: Login.razor (submits to this), MainLayout.razor (logout button navigates here), LoginFormRequest.cs (form model), UserService.cs (AuthenticateAsync), AuthSessionKeys.cs (session key constants).

---

## 6. Components — Core Shell

### `App.razor` (Lines 1–24)

**Purpose**: The outermost HTML document. This is the `<html>` tag itself.

**Key lines:**
- **Line 8**: Loads MudBlazor CSS: `_content/MudBlazor/MudBlazor.min.css`
- **Line 9**: Loads app CSS: `@Assets["app.css"]` (fingerprinted for cache-busting)
- **Lines 16–18**: Wraps `<Routes>` in `<CascadingAuthenticationState>` so every component in the tree can read auth state
- **Line 17**: `@rendermode="InteractiveServer"` — enables Blazor Server interactivity
- **Line 19**: Loads MudBlazor JS (required for popovers, dialogs, etc.)
- **Line 20**: Loads Blazor framework JS (SignalR connection)

**Why CascadingAuthenticationState wraps Routes?** It provides `AuthenticationState` as a cascading parameter. Without it, `<AuthorizeView>`, `[Authorize]`, and `AuthenticationStateProvider` would not work.

**Related files**: Routes.razor (rendered inside), MainLayout.razor (used as default layout), app.css (loaded here).

---

### `Routes.razor` (Lines 1–29)

**Purpose**: The application router. Maps URLs to page components and handles auth redirects.

**Key lines:**
- **Line 3**: `AuthorizeRouteView` — wraps route matching with authorization checks. Uses `MainLayout` as the default layout.
- **Lines 4–8**: `<NotAuthorized>` — when a user isn't authenticated, renders `EmptyLayout` with `<RedirectToLogin />` which navigates to `/login`
- **Lines 9–15**: `<Authorizing>` — while auth state is loading, shows a `MudProgressCircular` spinner
- **Lines 19–27**: `<NotFound>` — 404 page with "Go home" button

**Why AuthorizeRouteView instead of RouteView?** It automatically checks `[Authorize]` attributes on pages. If the user isn't authenticated, it triggers the `<NotAuthorized>` template instead of rendering the page.

**Related files**: App.razor (renders this), MainLayout.razor (default layout), EmptyLayout.razor (auth/error layout), RedirectToLogin.razor (redirect logic).

---

### `_Imports.razor` (Lines 1–20)

**Purpose**: Global `@using` statements shared by ALL `.razor` files in the `Components/` directory.

**Key namespaces:**
- **Line 3**: `Microsoft.AspNetCore.Authorization` — enables `[Authorize]` attribute
- **Line 4**: `Microsoft.AspNetCore.Components.Authorization` — enables `<AuthorizeView>`
- **Line 10**: `Microsoft.JSInterop` — JS interop (available but not currently used)
- **Line 11**: `MudBlazor` — all MudBlazor components (MudTable, MudButton, etc.)
- **Lines 14–19**: Project-specific namespaces — Dialogs, Layout, Enums, Models, Helpers, Service interfaces

**Why here?** Without `_Imports.razor`, every `.razor` file would need to repeat these `@using` statements. This is the Blazor equivalent of a `global using` file.

---

## 7. Components — Layout

### `MainLayout.razor` (Lines 1–237)

**Purpose**: The MOST IMPORTANT UI file. It defines:
1. The **MudBlazor theme** (all colors for the entire app)
2. The **MudAppBar** (top header with logo, user info, logout button)
3. The **MudDrawer** (collapsible sidebar)
4. The **MudMainContent** (where page content renders)

#### Theme System (Lines 12–37)

Defines CSS custom properties (`--dms-primary`, `--dms-sidebar`, etc.) from the `ThemeColors` class. These are used in `Style="..."` attributes throughout the app for consistent colors.

**Why inline `<style>` with Razor interpolation?** This allows Blazor to inject C# theme values directly into CSS variables at render time. If you change a color in `ThemeColors`, it propagates everywhere.

#### MudAppBar (Lines 42–58)

- **Line 42**: `Fixed="true"` — sticks to the top during scroll
- **Line 43–48**: Hamburger menu button → calls `ToggleDrawer()`
- **Lines 49–51**: App logo and title
- **Lines 55–57**: `<AuthorizeView>` — only shows role badge, user name, and logout button when authenticated

#### MudDrawer (Lines 60–67)

- **Line 61**: `@bind-Open="_drawerOpen"` — two-way binding controls open/close state
- **Line 62**: `DrawerVariant.Responsive` — on desktop it pushes content aside; on mobile it overlays
- **Line 64**: `ClipMode="DrawerClipMode.Always"` — the AppBar clips on top of the drawer. **This is the key setting that prevents header/sidebar overlap.**

#### Theme Configuration (Lines 89–138)

The `MudTheme` object maps `ThemeColors` values to MudBlazor's `PaletteLight`:
- `Primary`, `Secondary`, `Tertiary` → button/accent colors
- `AppbarBackground` → header background (uses `Navbar` color)
- `DrawerBackground` → sidebar background (uses `Sidebar` color — dark navy)
- `DrawerWidthLeft = "280px"` → sidebar width

#### Welcome Dialog (Lines 145–173)

After login, `Program.cs` redirects with `?welcome=FirstName`. `OnAfterRenderAsync` checks for this query parameter and shows a `MessageDialog` with "Welcome {name}!". After dismissal, it strips the `?welcome` parameter from the URL to prevent re-showing on refresh.

#### ThemeColors Class (Lines 210–235)

All 22 colors are defined here as properties. This is the single source of truth for the entire app's color system.

**Related files**: NavMenu.razor (rendered inside drawer), every Page (rendered inside MudMainContent), MessageDialog.razor (welcome/logout dialogs), app.css (visual styling).

---

### `EmptyLayout.razor` (Lines 1–14)

**Purpose**: A minimal layout used for Login, Register, and error pages — no sidebar, no header.

**Structure**: Just MudBlazor providers + an `auth-shell` container with a gradient backdrop and centered card.

**Why a separate layout?** Login/Register should not show the authenticated sidebar/header. Pages opt into this via `@layout EmptyLayout`.

**Related files**: Login.razor, Register.razor, Routes.razor (uses this for NotAuthorized/NotFound states).

---

### `NavMenu.razor` (Lines 1–16)

**Purpose**: The sidebar navigation menu. Shows different links based on user role.

**Structure:**
- **Lines 2–5**: "Workspace" section — Home, Dashboard, Documents (visible to ALL authenticated users)
- **Lines 7–13**: `<AuthorizeView Roles="Admin">` — "Administration" section only visible to Admin users: CategoryManagement, UserManagement

**Why AuthorizeView for role filtering?** MudBlazor's `MudNavLink` doesn't have built-in auth. `<AuthorizeView Roles="Admin">` checks the current user's `ClaimTypes.Role` claim. If it's not "Admin", the entire block doesn't render — Staff users literally cannot see admin links.

**Related files**: MainLayout.razor (renders this inside MudDrawer), Routes.razor (provides auth state).

---

## 8. Components — Pages

### `Login.razor` (Lines 1–67)

**Purpose**: Sign-in page.

**Key design decisions:**
- **Line 2**: `@attribute [AllowAnonymous]` — accessible without authentication
- **Line 3**: `@layout EmptyLayout` — uses the clean layout (no sidebar)
- **Line 18**: `<form method="post" action="/auth/login" data-enhance="false">` — standard HTML form, NOT a Blazor form. `data-enhance="false"` prevents Blazor's enhanced navigation from intercepting the POST.

**Why not use EditForm/MudForm?** Because login requires setting an HTTP-only auth cookie and performing a full HTTP redirect. Blazor Server runs over SignalR and cannot do these operations. A standard HTML form POST to the `/auth/login` minimal API endpoint is the only reliable approach.

- **Line 19**: `<AntiforgeryToken />` — CSRF protection token
- **Lines 29–38**: Password field with Show/Hide toggle button
- **Lines 51–55**: Query parameter binding for `returnUrl` and `error` via `[SupplyParameterFromQuery]`

**Related files**: Program.cs `/auth/login` endpoint (receives form), EmptyLayout.razor (layout), Register.razor (link to).

---

### `Register.razor` (Lines 1–96)

**Purpose**: New account registration form.

**Key approach:**
- Uses **MudBlazor form components** (MudTextField, MudSelect) instead of raw HTML — this is a Blazor interactive form, not an HTML POST
- **Lines 20–23**: `MudSelect<UserRole>` dropdown for Staff/Admin role selection
- **Lines 24–39**: Password and Confirm Password fields with eye-toggle visibility using `Adornment` and `OnAdornmentClick`
- **Lines 56–67**: Client-side validation (empty fields, password match) before calling `UserService.RegisterAsync()`
- **Lines 82–93**: Shows a `MessageDialog` ("Successful Registered!") then navigates to `/login`

**Why MudBlazor form here but raw HTML in Login?** Register doesn't need to set cookies or redirect. It just calls a service method and navigates client-side. Login MUST use HTTP POST for cookie setting.

**Related files**: UserService.cs (`RegisterAsync`), MessageDialog.razor (success dialog), EmptyLayout.razor (layout).

---

### `Home.razor` (Lines 1–60)

**Purpose**: Landing page after login. Shows welcome message and summary metrics.

- **Lines 1–2**: Dual route — responds to both `/` and `/home`
- **Line 3**: `@attribute [Authorize]` — requires authentication
- **Lines 49–55**: Loads metrics: user session, document count (role-filtered), category count
- **Line 47**: `DisplayName` computed property — shows FirstName if available, falls back to Username

**Related files**: DocumentService.cs (`GetVisibleDocumentsAsync`), CategoryService.cs (`CountAsync`), CustomAuthenticationStateProvider (`GetCurrentUserSessionAsync`).

---

### `Dashboard.razor` (Lines 1–58)

**Purpose**: Overview page showing document/category/user counts and access rules summary.

- **Lines 36–40**: `MudList` showing static access rules text
- **Lines 48–55**: Loads counts via services, filtered by the current user's role

**Related files**: Same services as Home.razor.

---

### `DocumentManagement.razor` (Lines 1–158)

**Purpose**: Full CRUD interface for documents.

**Key logic:**
- **Lines 51–56**: Determines if user is Admin by comparing session role string
- **Lines 58–69**: `LoadAsync()` loads documents (all for Admin, only assigned for Staff), categories, and staff users
- **Lines 71–94**: `OpenCreateDialogAsync()` — creates a draft `Document`, opens `DocumentDialog`, then calls `DocumentService.CreateAsync()`
- **Lines 96–123**: `OpenEditDialogAsync()` — creates a copy (to avoid mutating the table data), opens dialog, calls `UpdateAsync()`
- **Lines 125–142**: `DeleteAsync()` — shows `ConfirmDialog`, calls `DeleteAsync()`
- **Lines 144–156**: `ExecuteAsync()` helper — wraps any action in try/catch with snackbar feedback

**Why create a copy for editing?** If you pass the original entity to the dialog and the user cancels, the entity's properties are already modified (two-way binding). Creating a copy prevents unintended data mutation.

**Related files**: DocumentDialog.razor, ConfirmDialog.razor, DocumentService.cs, CategoryService.cs, UserService.cs.

---

### `CategoryManagement.razor` (Lines 1–113)

**Purpose**: CRUD for categories (Admin only).

- **Line 3**: `@attribute [Authorize(Roles = "Admin")]` — only Admin can access
- **Line 31**: Delete button is `Disabled="@(context.Documents.Count > 0)"` — prevents deleting categories that have documents

**Related files**: CategoryDialog.razor, CategoryDetailsDialog.razor, ConfirmDialog.razor, CategoryService.cs.

---

### `UserManagement.razor` (Lines 1–125)

**Purpose**: CRUD for user accounts (Admin only).

- **Line 37**: Delete button is `Disabled="@(_currentUserId == context.Id)"` — prevents deleting your own account
- **Lines 76–86**: Edit dialog receives a copy WITHOUT password (Password defaults to `string.Empty`). If user leaves password blank, existing password is preserved. If user types a new password, it overwrites.

**Related files**: UserDialog.razor, ConfirmDialog.razor, UserService.cs.

---

### `Logout.razor` (Lines 1–18)

**Purpose**: Immediately redirects to `/auth/logout` endpoint.

- **Line 14**: `NavigationManager.NavigateTo("/auth/logout", true)` — the `true` parameter forces a full page reload (HTTP GET), which hits the minimal API endpoint that clears the cookie.

**Related files**: Program.cs `/auth/logout` endpoint.

---

### `Error.razor` (Lines 1–37)

**Purpose**: Generic error display page with request ID for debugging.

---

## 9. Components — Dialogs

All dialogs follow the same MudBlazor pattern:
1. `[CascadingParameter] IMudDialogInstance MudDialogInstance` — provided by MudBlazor's dialog system
2. `MudDialogInstance.Close(DialogResult.Ok(data))` — returns data to the caller
3. `MudDialogInstance.Cancel()` — closes without returning data

### `DocumentDialog.razor` (Lines 1–47)

**Purpose**: Add/Edit form for documents.

- **Lines 7–12**: Category dropdown using `MudSelect<int>` bound to `CategoryId`
- **Lines 13–22**: Admin sees a staff assignment dropdown; Staff sees an info alert

### `CategoryDialog.razor` (Lines 1–23)

**Purpose**: Add/Edit form for categories. Single field: Name.

### `CategoryDetailsDialog.razor` (Lines 1–21)

**Purpose**: Read-only view showing category ID, name, and document count.

### `UserDialog.razor` (Lines 1–46)

**Purpose**: Add/Edit form for users.

- **Lines 9–17**: Password field with eye-toggle. `Required="@RequirePassword"` — required for new users, optional for edits. Helper text explains this.
- **Lines 18–21**: Role dropdown (Admin/Staff)

### `ConfirmDialog.razor` (Lines 1–20)

**Purpose**: Generic delete confirmation. Returns `DialogResult.Ok(true)` on confirm.

### `MessageDialog.razor` (Lines 1–36)

**Purpose**: Flexible info/confirm dialog used for:
- Welcome message after login
- Logout confirmation
- Registration success

Has optional cancel button and configurable confirm color.

---

## 10. Features — Data Layer

### `UserRole.cs` (Lines 1–8)

```csharp
public enum UserRole { Admin = 1, Staff = 2 }
```

**Why numeric values?** EF Core stores enums as integers by default. However, `AppDbContext` converts this to string storage (line 34: `.HasConversion<string>()`), so the database column stores "Admin" or "Staff" as text.

---

### `User.cs` (Lines 1–36)

**Properties**: Id, Username, Email, FirstName, LastName, Password, Role, AssignedDocuments (navigation).

- **Line 29**: Password stored as plain text (max 200 chars). In production, this should be hashed.
- **Line 34**: `AssignedDocuments` — one-to-many navigation. A user can have many documents assigned.

---

### `Document.cs` (Lines 1–27)

**Properties**: Id, Title, Description, CategoryId, CreatedAt, AssignedUserId, Category (nav), AssignedUser (nav).

- **Line 16–17**: `CategoryId` with `[Range(1, int.MaxValue)]` — ensures a category is selected
- **Line 21**: `AssignedUserId` is `int?` (nullable) — documents can be unassigned
- **Line 19**: `CreatedAt` defaults to `DateTime.UtcNow`

---

### `Category.cs` (Lines 1–15)

**Properties**: Id, Name, Documents (navigation collection).

- **Line 13**: `Documents` collection — used by CategoryManagement to show document count and prevent deletion of categories with documents.

---

### `AppDbContext.cs` (Lines 1–98)

**Purpose**: EF Core database context. Defines all DbSets, entity configurations, and seed data.

#### Entity Configurations:
- **Lines 17–25**: Category — unique Name index, 3 seed records (Policies, Operations, Finance)
- **Lines 27–57**: User — unique Username + Email indexes, Role stored as string, 2 seed records (admin/admin123, staff/staff123)
- **Lines 60–94**: Document — relationships configured:
  - **Line 66–69**: Category → Documents = one-to-many with `Restrict` delete (can't delete category if documents exist)
  - **Line 71–74**: User → AssignedDocuments = one-to-many with `SetNull` delete (if user deleted, documents become unassigned)
  - 2 seed documents

**Why seed data?** The `HasData()` calls create initial records during migration so the app is immediately usable without manual database setup.

**Related files**: All Repository implementations depend on this. Program.cs registers it. Migration files are generated from it.

---

## 11. Features — Repository Layer

Repositories handle **database operations only** — no business logic. They are the ONLY classes that touch `AppDbContext` directly.

### `IDocumentRepository.cs` / `DocumentRepository.cs`

**Methods:**
| Method | Lines | What it does |
|---|---|---|
| `GetAllAsync()` | 10–15 | Loads all documents with Category + AssignedUser, ordered by newest first |
| `GetByAssignedUserIdAsync(userId)` | 17–23 | Loads only documents assigned to a specific user (for Staff role) |
| `GetByIdAsync(id)` | 25–29 | Single document by ID with includes |
| `AddAsync(document)` | 31–35 | Insert + save |
| `UpdateAsync(document)` | 37–41 | Mark as modified + save |
| `DeleteAsync(document)` | 43–47 | Remove + save |
| `CountAsync()` | 49 | Total document count |

**Why `.Include(x => x.Category).Include(x => x.AssignedUser)`?** EF Core uses lazy loading by default. Without `Include`, navigation properties would be `null`. Eager loading ensures the data is available when the UI needs to display `context.Category?.Name`.

### `ICategoryRepository.cs` / `CategoryRepository.cs`

Similar pattern. Notable: `GetAllAsync()` uses `.Include(x => x.Documents)` so the document count is available for display and delete-protection logic.

### `IUserRepository.cs` / `UserRepository.cs`

Notable methods:
- `GetByUsernameAsync(username)` — used during login authentication
- `GetByEmailAsync(email)` — used during registration for uniqueness check
- `ExistsWithUsernameAsync(username, excludeUserId)` — uses `AnyAsync()` instead of loading an entity. **This is critical** — it returns a boolean without loading a tracked entity, preventing EF Core tracking conflicts during user updates.
- `ExistsWithEmailAsync(email, excludeUserId)` — same pattern for email uniqueness

---

## 12. Features — Service Layer

Services handle **business logic** — validation, access control, data transformation. They sit between Pages and Repositories.

### `DocumentService.cs` (Lines 1–79)

**Key logic:**
- **`GetVisibleDocumentsAsync` (Lines 10–20)**: Admin sees all; Staff sees only their assigned documents. This is the core RBAC filter.
- **`CreateAsync` (Lines 24–36)**: Trims input, sets `CreatedAt`, forces Staff to assign to themselves
- **`UpdateAsync` (Lines 38–55)**: Fetches existing entity (to preserve server-side data), calls `EnsureAccess()`, only Admin can change assignment
- **`EnsureAccess` (Lines 66–77)**: Private guard method — throws if a Staff user tries to access a document not assigned to them

### `CategoryService.cs` (Lines 1–69)

- **`CreateAsync`**: Normalizes name (trim), checks uniqueness via `GetByNameAsync`
- **`UpdateAsync`**: Checks for duplicate names excluding current ID
- **`DeleteAsync`**: Refuses if category has documents (line 41: `existing.Documents.Any()`)
- **`NormalizeName`**: Trims and validates non-empty

### `UserService.cs` (Lines 1–128)

**Critical methods:**

- **`AuthenticateAsync` (Lines 16–27)**: Looks up user by trimmed username, then compares stored password with trimmed input password. Returns the full `User` entity on success, `null` on failure.

- **`UpdateAsync` (Lines 34–65)**: 
  1. Fetches existing entity by ID
  2. Checks username uniqueness using `ExistsWithUsernameAsync` (returns bool, no entity tracking)
  3. Checks email uniqueness using `ExistsWithEmailAsync` (same approach)
  4. Updates all fields on the tracked entity
  5. Only updates password if the new value is non-empty (allows "leave blank to keep current")

- **`DeleteAsync` (Lines 69–93)**: Prevents self-deletion, prevents deleting the last Admin

- **`CreateInternalAsync` (Lines 95–126)**: Shared by `RegisterAsync` and `CreateAsync`. Validates required fields, checks username/email uniqueness, trims all values.

**Why `ExistsWithUsernameAsync` instead of `GetByUsernameAsync`?** When updating a user, `GetByIdAsync` already loads the entity as a tracked instance. If `GetByUsernameAsync` loads the same user (because username didn't change), EF Core would have two references to the same tracked entity, causing potential state conflicts. `ExistsWithUsernameAsync` uses `AnyAsync()` which returns a boolean without loading any entity.

---

## 13. Features — Authentication Helpers

### `CustomAuthenticationStateProvider.cs` (Lines 1–124)

**Purpose**: The heart of the auth system. Tells Blazor who the current user is.

**How it works — Three data sources (fallback chain):**
1. **HttpContext.Session** (lines 85–100) — Available during HTTP requests (login POST). Reads session values stored by `Program.cs`.
2. **HttpContext.User** (lines 102–121) — Cookie claims. Available when the auth cookie is present.
3. **ProtectedSessionStorage** (lines 50–56) — Blazor's encrypted browser session storage. Used during interactive SignalR sessions.

**`GetAuthenticationStateAsync()` (Line 15)**: Called by Blazor's auth system. Returns a `ClaimsPrincipal` (either authenticated user or anonymous).

**`GetCurrentUserSessionAsync()` (Line 42)**: Called by Pages to get typed session data (UserId, FirstName, Role, etc.).

**`CreatePrincipal()` (Line 71)**: Builds a `ClaimsPrincipal` with 5 claims from the session data:
- `ClaimTypes.NameIdentifier` → UserId
- `ClaimTypes.Name` → Username
- `ClaimTypes.GivenName` → FirstName
- `ClaimTypes.Surname` → LastName
- `ClaimTypes.Role` → Role (used by `[Authorize(Roles = "Admin")]`)

**Related files**: Program.cs (registers as `AuthenticationStateProvider`), every Page that uses `@inject CustomAuthenticationStateProvider`, MainLayout.razor (uses `<AuthorizeView>`), NavMenu.razor (uses `<AuthorizeView Roles="Admin">`).

---

### `AuthSessionKeys.cs` (Lines 1–11)

**Purpose**: String constants for session key names. Prevents typos.

```csharp
public const string UserId = "Auth.UserId";
public const string Username = "Auth.Username";
// etc.
```

Used by `Program.cs` (stores values) and `CustomAuthenticationStateProvider` (reads values).

---

### `AuthenticatedUserSession.cs` (Lines 1–11)

**Purpose**: Plain data class holding the current user's session info. Serialized into ProtectedSessionStorage.

---

### `LoginFormRequest.cs` (Lines 1–9)

**Purpose**: Model class for the login form POST data. Properties: Username, Password, ReturnUrl.

Bound via `[FromForm]` in `Program.cs` line 81.

---

### `RedirectToLogin.razor` (Lines 1–28)

**Purpose**: Component that redirects unauthenticated users to `/login`.

**Logic (Lines 6–26):**
1. Only runs on first render
2. Checks if user IS authenticated → redirect to `/` (prevents authenticated users from seeing the redirect)
3. If not authenticated → builds `/login?returnUrl=...` URL and redirects

**Why `OnAfterRenderAsync` instead of `OnInitialized`?** Navigation in Blazor must happen after the component has rendered. Calling `NavigateTo` during initialization can cause errors.

**Related files**: Routes.razor (uses this in `<NotAuthorized>` template).

---

## 14. Static Assets

### `wwwroot/app.css`

**Purpose**: Global styles that enhance MudBlazor's default appearance.

**Key sections:**
- **Auth/Loading shells** — centered flexbox layouts for login/register pages
- **Glassmorphism panels** — `backdrop-filter: blur(18px)` with semi-transparent backgrounds for cards
- **AppBar glass effect** — frosted glass header with `backdrop-filter: blur(16px)`
- **Sidebar drawer** — dark navy background overriding MudBlazor's default drawer colors
- **Nav menu** — custom link styling with blue active/hover states
- **Table styling** — custom header backgrounds and hover effects

**Why override MudBlazor styles?** MudBlazor provides functional components but its default theme is generic. The CSS overrides create a premium glassmorphism design aesthetic.

---

## 15. Architecture Patterns Explained

### Dependency Injection (DI)

Every service and repository uses **constructor injection** via C# primary constructors:

```csharp
public class UserService(IUserRepository userRepository) : IUserService
```

This is equivalent to:
```csharp
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    public UserService(IUserRepository userRepository) => _userRepository = userRepository;
}
```

**Why DI?** Pages inject `IUserService` (interface), not `UserService` (implementation). This means:
- You can swap implementations without changing pages
- Unit testing can use mock repositories
- The DI container manages lifetimes (Scoped = per-circuit in Blazor Server)

### Repository Pattern

```
Page → Service (business logic) → Repository (data access) → DbContext → Database
```

**Why not call DbContext directly from Services?** The repository abstracts database operations. If you switch from MySQL to PostgreSQL, you only change repository implementations — services and pages stay the same.

### Interface Segregation

Every repository and service has an interface (e.g., `IUserService`) and an implementation (e.g., `UserService`). Pages only reference interfaces.

**Registration in Program.cs:**
```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
```

---

## 16. Complete Login Flow (Step-by-Step)

1. User navigates to any page (e.g., `/documents`)
2. `Routes.razor` → `AuthorizeRouteView` checks auth state
3. `CustomAuthenticationStateProvider.GetAuthenticationStateAsync()` returns anonymous (no cookie)
4. `<NotAuthorized>` template renders → `RedirectToLogin.razor` redirects to `/login?returnUrl=/documents`
5. `Login.razor` renders with `EmptyLayout` (no sidebar)
6. User types username + password, clicks "Sign in"
7. Browser POSTs to `/auth/login` (standard HTTP form, not SignalR)
8. `Program.cs` receives `LoginFormRequest` via `[FromForm]`
9. `UserService.AuthenticateAsync("admin", "admin123")` called
10. `UserRepository.GetByUsernameAsync("admin")` → finds user in MySQL
11. Compares `user.Password == "admin123"` → match → returns User entity
12. `Program.cs` creates ClaimsPrincipal with 5 claims
13. `HttpContext.SignInAsync()` sets the auth cookie
14. `HttpContext.Session.SetString()` stores session values
15. Redirects to `/documents?welcome=System`
16. Browser loads `/documents` with auth cookie
17. `Routes.razor` → `AuthorizeRouteView` → auth state is now valid
18. `MainLayout.razor` renders (sidebar + header + content)
19. `MainLayout.OnAfterRenderAsync` detects `?welcome=System` query param
20. Shows `MessageDialog` with "Welcome System!"
21. User clicks "Continue" → URL cleaned to `/documents`

---

## 17. Complete CRUD Flow (Step-by-Step)

**Example: Admin creates a new document**

1. User clicks "Add document" button on `DocumentManagement.razor` (line 18)
2. `OpenCreateDialogAsync()` creates a draft `Document` object with default CategoryId
3. `DialogService.ShowAsync<DocumentDialog>()` opens the dialog
4. User fills Title, Description, selects Category, assigns Staff member
5. User clicks "Save" → `MudDialogInstance.Close(DialogResult.Ok(Model))` returns the model
6. `dialog.Result` resolves with the document data
7. `DocumentService.CreateAsync(document, UserRole.Admin, userId)` called
8. Service trims Title/Description, sets `CreatedAt = DateTime.UtcNow`
9. `DocumentRepository.AddAsync(document)` → `context.Documents.Add(document)` → `SaveChangesAsync()`
10. EF Core generates SQL INSERT, sends to MySQL
11. `Snackbar.Add("Document created successfully.", Severity.Success)` shows green toast
12. `LoadAsync()` refreshes the table data

---

## 18. Role-Based Access Control

### How roles are enforced at each layer:

| Layer | Mechanism | Example |
|---|---|---|
| **Sidebar (NavMenu.razor)** | `<AuthorizeView Roles="Admin">` | Admin menu items hidden from Staff |
| **Page routing (*.razor)** | `@attribute [Authorize(Roles = "Admin")]` | Returns 403 if Staff tries to access `/users` |
| **Service logic** | `if (role == UserRole.Admin)` checks | `DocumentService.EnsureAccess()` throws if Staff accesses unassigned doc |
| **Data filtering** | `GetVisibleDocumentsAsync()` | Admin gets all docs, Staff gets only assigned docs |
| **UI elements** | Conditional rendering | "Assigned staff" dropdown only visible to Admin in DocumentDialog |

### Claim flow:

```
Login POST → ClaimTypes.Role = "Admin" stored in cookie
    → AuthorizeRouteView reads cookie → builds ClaimsPrincipal
        → [Authorize(Roles = "Admin")] checks ClaimsPrincipal.IsInRole("Admin")
        → <AuthorizeView Roles="Admin"> checks same
        → CustomAuthenticationStateProvider.GetCurrentUserSessionAsync() returns Role string
            → Pages parse it to UserRole enum for service calls
```

---

*This document was auto-generated by deep analysis of every file in the DocumentManagementSystem project. Last updated: April 19, 2026.*
