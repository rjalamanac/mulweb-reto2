# Product Management Solution

This repository contains a simple ASP.NET Core solution composed of two independent applications that communicate through a REST API.

## Projects

### ProductApi

Backend REST API responsible for managing product data.

Main responsibilities:

- Expose product endpoints
- Implement CRUD operations
- Return JSON responses
- Publish an OpenAPI specification

For implementation details, configuration, and endpoint documentation, see the project's README.

### ProductWeb

ASP.NET Core MVC application that consumes the Product API and provides a web interface for users.

Main responsibilities:

- Retrieve product data from the API
- Render HTML views using Razor
- Handle user interactions
- Separate presentation logic from business logic

For implementation details, configuration, and usage instructions, see the project's README.

## Architecture

```text
┌─────────────────┐
│     Browser     │
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│   ProductWeb    │
│  ASP.NET MVC    │
└────────┬────────┘
         │ HTTP
         ▼
┌─────────────────┐
│   ProductApi    │
│   REST API      │
└─────────────────┘
```

## Purpose

The goal of this solution is to demonstrate:

- REST API development with ASP.NET Core
- MVC web application development
- Consumption of APIs using `HttpClient`
- Dependency Injection
- Configuration management with `appsettings.json`
- Separation between presentation and service layers

## Technologies

- .NET 11
- ASP.NET Core Web API
- ASP.NET Core MVC
- Razor Views
- OpenAPI
- HttpClient
- Dependency Injection

## Getting Started

### 1. Start the API

```bash
cd ProductApi
dotnet run
```

### 2. Start the MVC application

```bash
cd ProductWeb
dotnet run
```

### 3. Open the website

Navigate to the URL displayed by the MVC application and interact with the user interface.

## Repository Structure

```text
ProductSolution
│
├── ProductApi
│   └── README.md
│
├── ProductWeb
│   └── README.md
│
└── README.md
```

## Notes

This solution is intentionally simple and designed for learning purposes. Data is currently stored in memory and is reset whenever the API restarts.

Future enhancements may include:

- Entity Framework Core
- SQL Server or SQLite
- Authentication and Authorization
- Input validation
- Unit and Integration Tests
- Docker support
- CI/CD pipelines

## License

This project is provided for educational and demonstration purposes.
