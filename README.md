# Contacts Manager

![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white) ![C%23](https://img.shields.io/badge/C%23-239120) ![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927) ![EF Core](https://img.shields.io/badge/EF_Core-11-512BD4)

A contact management application built with ASP.NET Core MVC, Entity Framework Core and SQL Server, with an emphasis on backend architecture, data handling and maintainability.

This started as a conventional MVC application and gradually evolved into a multi-project solution inspired by Clean Architecture. The idea was to explore how a relatively straightforward application can be structured as its responsibilities grow, rather than simply adding more features.

## Features

- Create, view, update and delete contact records.
- Search and filter contacts by name, email, country and other supported fields.
- Sort contact records and manage associated country data.
- Validate input through request DTOs and database constraints.
- Export contact data to CSV and Excel.
- Seed person and country records from JSON files.
- Capture structured application logs, HTTP request information and operation timings.
- Integrate ASP.NET Core Identity services and persistence as groundwork for account management.

## Tech stack

| Technology | Purpose |
| --- | --- |
| C# / .NET 11 | Application development |
| ASP.NET Core MVC | Presentation and request handling |
| Entity Framework Core | Data access and migrations |
| SQL Server | Relational data storage |
| ASP.NET Core Identity | Identity service and data-store integration |
| Serilog / Seq | Structured logging and diagnostics |
| CsvHelper / EPPlus | CSV and Excel processing |
| Rotativa | PDF generation support |

## Architecture

```text
ContactsManager/
├── ContactsManager.Core/           # Domain models, contracts, DTOs and services
├── ContactsManager.Infrastructure/ # EF Core context and repository implementations
├── ContactsManager.UI/             # MVC application and dependency registration
└── ContactsManagerSolution.slnx
```

The Core project contains the application's business operations and abstractions. Infrastructure implements data access through repositories, and the UI project handles presentation and dependency registration.

Contact creation, retrieval, sorting, updating and deletion are separated into dedicated services, keeping each operation easier to locate and maintain. Most search predicates are passed to the repository for database-side filtering; formatted date searches are handled in memory.

The current project dependencies are:

```mermaid
flowchart TD
    UI[ContactsManager.UI] --> Core[ContactsManager.Core]
    UI --> Infrastructure[ContactsManager.Infrastructure]
    Infrastructure --> Core
    Infrastructure --> DB[(SQL Server)]
```

## Project status

This is an evolving personal project. It was originally built on .NET 10 and has since been migrated to .NET 11, alongside the architectural refactoring and introduction of Identity-related infrastructure.

The main focus is the backend: separation of responsibilities, dependency injection, relational data modelling, validation, querying and application diagnostics. Account-related functionality is not presented as a completed authentication or authorization system.

---

Developed by [Constantine Ontoulis](https://github.com/ConstantineOntoulis).
