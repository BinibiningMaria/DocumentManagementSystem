# Plan.md — DocumentManagementSystem

## Project Goal

Create a simple web app named **DocumentManagementSystem** using:

* .NET 9
* Blazor + MudBlazor
* EF Core + MySQL (XAMPP)

Required Packages:

Microsoft.EntityFrameworkCore (9.0.5)
Microsoft.EntityFrameworkCore.Design (9.0.5)
Microsoft.EntityFrameworkCore.Tools (9.0.5)
MudBlazor (9.2.0)
Pomelo.EntityFrameworkCore.MySql (9.0.0)

The system manages:

* Documents
* Categories
* Users (Admin, Staff)

Include at least **CRUD operations** for all modules.

## Roles

* **Admin** → Full access (CRUD all data, manage users)
* **Staff** → Limited access (view + manage assigned documents)

## Core Rules (IMPORTANT)

* Use **[Authorize]** on all protected pages
* Use **Dependency Injection (NO static)**
* Use **MainLayout.razor as CENTRAL COLOR SYSTEM**

## THEME SYSTEM (VERY IMPORTANT)

All UI colors MUST be defined inside:

👉 `MainLayout.razor`

This file acts as:

* Theme Controller
* Color System File
* UI Design Source of Truth

### Colors to define inside MainLayout:

* Primary colors
* Secondary colors
* Accent colors
* Background colors
* Sidebar colors
* Navbar colors
* Text colors
* Button colors
* Input colors
* Table colors
* Icon colors
* Card colors
* Modal colors
* Floating modal colors
* Border colors
* Hover states

THEME SYSTEM (VERY IMPORTANT) All UI colors MUST be defined inside: 👉 MainLayout.razor This file acts as:


Theme Controller
Color System File
UI Design Source of Truth Colors to define inside MainLayout:
Primary colors
Secondary colors
Accent colors
Background colors
Sidebar colors
Navbar colors
Text colors
Button colors
Input colors
Table colors
Icon colors
Card colors
Modal colors
Floating modal colors
Border colors
Hover states Use MudThemeProvider.
MudText Style color
MudAvatar Style color
Mudtext typo style color
MudPaper Elevation color
MudChip T style color
MudIconButton Icon color
MudIcon Icon color
Add Content uses Color in mudblazor put all the colors inthe mainlayout

Use MudThemeProvider.

Theme:

1. Top Modern Design Themes
The "Clean Canvas" (Minimalist)
This is the gold standard for productivity. It mimics a physical desk with vast amounts of white space, thin lines, and San Serif typography (like Inter or Plus Jakarta Sans).

Vibe: Professional, airy, and focused.

Best for: Legal firms and corporate archives where clarity is non-negotiable.

Glassmorphism 2.0
Using frosted-glass effects for sidebars and modals. It creates a sense of depth and hierarchy without using heavy borders.

Vibe: Futuristic and high-tech.

Best for: Creative agencies and tech startups.



## Project Structure

```text
DocumentManagementSystem/
│
├── Components/
│   ├── App.razor                -> Root app, wraps auth + router
│   ├── Routes.razor            -> Handles routing with AuthorizeRouteView
│   ├── _Imports.razor          -> Global @using
│
│   ├── Layout/
│   │   ├── MainLayout.razor    -> CORE THEME + ALL COLORS + UI STRUCTURE
│   │   ├── EmptyLayout.razor   -> Login/Register layout
│   │   └── NavMenu.razor       -> Sidebar navigation (role-based)
│
│   ├── Pages/
│   │   ├── Dashboard.razor
│   │   ├── Home.razor
│   │   ├── Login.razor
│   │   ├── Register.razor
│   │   ├── Logout.razor
│   │   ├── DocumentManagement.razor   -> CRUD Documents
│   │   ├── CategoryManagement.razor   -> CRUD Categories
│   │   └── UserManagement.razor       -> CRUD Users (Admin only)
│
├── Features/
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   ├── Models/
│   │   │   ├── Document.cs
│   │   │   ├── Category.cs
│   │   │   └── User.cs
│   │   └── Enums/
│   │       └── UserRole.cs (Admin, Staff)
│
│   ├── Repositories/
│   │   ├── Interfaces/
│   │   │   ├── IDocumentRepository.cs
│   │   │   ├── ICategoryRepository.cs
│   │   │   └── IUserRepository.cs
│   │   └── Implementations/
│   │       ├── DocumentRepository.cs
│   │       ├── CategoryRepository.cs
│   │       └── UserRepository.cs
│
│   ├── Services/
│   │   ├── Interfaces/
│   │   │   ├── IDocumentService.cs
│   │   │   ├── ICategoryService.cs
│   │   │   └── IUserService.cs
│   │   └── Implementations/
│   │       ├── DocumentService.cs
│   │       ├── CategoryService.cs
│   │       └── UserService.cs
│
│   ├── Helpers/
│   │   ├── CustomAuthenticationStateProvider.cs
│   │   └── RedirectToLogin.cs
│
├── Program.cs
├── appsettings.json
└── Plan.md
```

## File Instructions

### App.razor

* Wrap app with CascadingAuthenticationState
* Load Routes.razor

### Routes.razor

* Use AuthorizeRouteView
* Handle unauthorized → redirect to login

### MainLayout.razor (MOST IMPORTANT)

* Define ALL COLORS here using MudTheme
* Wrap UI in MudThemeProvider
* Include:

  * Sidebar
  * Navbar
  * Content area
* This file controls:

  * UI consistency
  * Theme system
  * Layout structure

### NavMenu.razor

* Role-based menu:

  * Admin → all pages
  * Staff → limited pages

### Pages

All pages MUST have:

@attribute [Authorize]

Admin-only pages:

@attribute [Authorize(Roles = "Admin")]

### CRUD Pages

Each management page must include:

* Table (MudTable)
* Add dialog (MudDialog)
* Edit dialog
* Delete action

### AppDbContext.cs

* Define DbSets:

  * Documents
  * Categories
  * Users

### Models

* Document → Id, Title, Description, CategoryId, CreatedAt
* Category → Id, Name
* User → Id, Username, Password, Role

### Repositories

* Handle database logic only

### Services

* Handle business logic

### Authentication

* Use CustomAuthenticationStateProvider
* Store role and user session

## Migration Commands

Run inside Package Manager Console:

Add-Migration InitialCreate
Update-Database

## Implementation Steps

1. Create project
2. Install packages
3. Create models
4. Setup DbContext
5. Configure MySQL
6. Create repositories
7. Create services
8. Setup authentication
9. Build MainLayout theme system
10. Build CRUD pages
11. Apply migrations

## Final Notes

* NO static classes
* USE DI everywhere
* ALL COLORS → MainLayout ONLY
* USE MudBlazor components
* KEEP CLEAN ARCHITECTURE
