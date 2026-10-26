# Lab Inventory & Chemical Tracking API

A REST API for managing laboratory chemical inventory, built with ASP.NET Core and Clean Architecture.

## Features (planned)

- Chemical catalog management with hazard classification
- Supplier and storage location tracking
- Stock batch management with lot numbers and expiry dates
- Low stock and expiry alerts
- JWT authentication with role-based authorization

## Tech Stack

- .NET 10 / ASP.NET Core
- Entity Framework Core
- SQLite (development)
- Clean Architecture

## AI-Assisted Development

Developed with Claude Code as an AI coding assistant, with a hands-on approach to architecture, implementation, and technical decision-making.

## Getting Started

### Prerequisites

- .NET 10 SDK

### Run

```bash
dotnet run --project src/LabInventory.API
```

The API will be available at `http://localhost:5197`. Swagger UI is at `http://localhost:5197/swagger` (development mode).
