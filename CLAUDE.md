# Lab Inventory & Chemical Tracking API

## Project Overview

A laboratory inventory and chemical tracking REST API built with ASP.NET Core and Clean Architecture.

This is a learning project — prioritize clarity and understanding over speed.

The developer is learning backend development, software architecture, Git, and Claude Code through this project.

## Architecture

Clean Architecture with four layers:

- **Domain** (`src/LabInventory.Domain/`) — Entities, value objects, enums, repository interfaces. Zero external dependencies.
- **Application** (`src/LabInventory.Application/`) — DTOs, application services. Depends only on Domain.
- **Infrastructure** (`src/LabInventory.Infrastructure/`) — EF Core, database configuration, external service implementations. Depends on Domain and Application.
- **API** (`src/LabInventory.API/`) — Controllers, middleware, Program.cs. Depends on Application and Infrastructure.

Dependency rule:

- Inner layers never reference outer layers.
- Domain depends on nothing.
- Application depends only on Domain.
- Infrastructure depends on Domain and Application.
- API depends on Application and Infrastructure.

## Tech Stack

- .NET 10 / C#
- ASP.NET Core Web API with controllers
- Entity Framework Core with SQLite (for now)
- Swashbuckle for Swagger UI
- Git / GitHub
- xUnit for testing (when tests are introduced)
- Docker (later)
- SQL Server (later)

## Project Goals

The MVP focuses on:

- Chemical CRUD
- Basic chemical hazard information
- Supplier CRUD
- Storage location CRUD
- Stock batch CRUD
- Current stock queries
- Low stock alerts
- Expired batch queries
- JWT authentication
- Role-based authorization
- Swagger / OpenAPI

Features outside the MVP should not be implemented unless explicitly requested or planned as the next learning step.

## Domain Modeling Principles

- Use `int` for entity IDs (auto-incremented by the database).
- Use `DateOnly` for dates without time components.
- Keep chemical catalog information separate from stock batch information.
- Chemical safety information belongs to the Chemical entity unless there is a clear domain reason otherwise.
- Prefer explicit domain models over premature abstractions.
- Avoid adding complexity that is not currently required by the domain.

## Repository Pattern

Do not use a generic repository pattern.

Use specific repository interfaces such as:

- `IChemicalRepository`
- `ISupplierRepository`
- `IStorageLocationRepository`
- `IStockBatchRepository`

Repository abstractions should be introduced when they provide a clear architectural or learning benefit.

## Coding Conventions

- Nullable reference types are enabled in all projects.
- Keep controllers thin.
- Controllers should delegate business logic to application services.
- Keep business rules out of controllers.
- Prefer clear and readable code over clever abstractions.
- Avoid unnecessary dependencies.
- Avoid premature optimization.
- Avoid introducing design patterns unless there is a clear reason to use them.

## Learning Workflow

This is a learning-first project.

Before implementing a significant change:

1. Explain what we are going to build.
2. Explain why it is needed.
3. Explain the relevant concepts briefly.
4. Identify the files that will be affected.
5. Implement the smallest useful change.
6. Verify that the change works.
7. Summarize what was learned.
8. Wait for the next instruction before continuing.

Do not implement large multi-step features unless explicitly requested.

Do not skip explanations just because the implementation is straightforward.

Do not assume that the developer wants the entire feature completed automatically.

When there are meaningful architectural choices, explain the trade-offs and let the developer make the decision.

## Git Workflow

The developer is learning Git as part of this project.

Do not create commits automatically.

Before suggesting a commit:

- Explain what has changed.
- Explain why it represents a logical checkpoint.
- Suggest an appropriate commit message.

Let the developer perform Git commands manually unless explicitly asked to execute them.

Prefer small, meaningful commits rather than large unrelated commits.

Important Git commands should be explained when they are introduced, especially:

- `git status`
- `git add`
- `git diff`
- `git commit`
- `git log`
- `git branch`
- `git merge`
- `git push`

## Claude Code Learning

This project is also being used to learn Claude Code.

Introduce Claude Code concepts only when they are relevant to the current task.

Relevant concepts may include:

- `CLAUDE.md`
- permissions
- memory
- context management
- Git workflows
- code review
- agents / subagents
- skills
- hooks
- MCP

Do not introduce these features unnecessarily or use them only for demonstration.

When a Claude Code feature is introduced, explain:

1. What it is.
2. Why it is useful here.
3. When it should be used.
4. When it should not be used.

The goal is for the developer to understand Claude Code rather than simply delegate development to it.

## Commands

```bash
# Build the entire solution
dotnet build

# Run the API
dotnet run --project src/LabInventory.API

# Run tests
dotnet test