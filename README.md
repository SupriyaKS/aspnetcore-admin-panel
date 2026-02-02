# Simple Admin Panel – ASP.NET Core

A role-based admin panel built using ASP.NET Core and Identity.

## 🚀 Tech Stack
- ASP.NET Core 8
- C#
- Entity Framework Core
- SQLite / SQL Server
- ASP.NET Core Identity
- Bootstrap

## 🔐 Features

### Authentication & Authorization
- Login / Logout
- Role-based access (Admin, User)
- AccessDenied handling
- Secure routing with Areas

### Admin Features
- Admin Dashboard
- Manage Users
- Assign Roles
- Protect Admin from deleting self

### User Features
- Login
- Read-only access
- Friendly access denied messages

## 🧱 Architecture
- MVC + Razor Pages (Identity)
- Areas for Admin & Identity
- Clean separation of concerns
- Role-based navigation

## ▶️ How to Run
```bash
dotnet restore
dotnet ef database update
dotnet run