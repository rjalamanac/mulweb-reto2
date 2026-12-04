# Product Web

ASP.NET Core MVC application that consumes the Product API and displays product information in a web interface.

## Overview

This project demonstrates the separation between a presentation layer (MVC) and a backend REST API.

The application retrieves product data from the Product API using `HttpClient` and renders it using Razor views.

## Technologies

- ASP.NET Core MVC
- .NET 11
- Razor Views
- HttpClient
- OpenAPI (via the Product API)

## Architecture

```text
Browser
    │
    ▼
ProductWeb (MVC)
    │
    ▼
HttpClient
    │
    ▼
ProductApi
```

## Project Structure

```text
ProductWeb
│
├── Controllers
│   └── ProductsController.cs
│
├── Models
│   └── Product.cs
│
├── Views
│   └── Products
│       └── Index.cshtml
│
├── appsettings.json
│
└── Program.cs
```

## Configuration

The API URL is configured in `appsettings.json`.

```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:5072/"
  }
}
```

The application uses this value when configuring `HttpClient`.

## Running the Application

### Prerequisites

- .NET 11 SDK
- ProductApi running locally

### Start the API

```bash
cd ProductApi
dotnet run
```

### Start the MVC application

```bash
cd ProductWeb
dotnet run
```

The website will be available at:

```text
http://localhost:xxxx
```

## Features

### Product List

Retrieves products from the API endpoint:

```http
GET /api/products
```

and displays them in an HTML table.

Example:

| Id  | Name   | Price | Description     |
| --- | ------ | ----- | --------------- |
| 1   | Laptop | 900   | Lenovo ThinkPad |
| 2   | Mouse  | 25    | Logitech        |

## Models

### Product

```csharp
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public decimal Price { get; set; }

    public string Description { get; set; } = "";
}
```

## Future Improvements

- Product Details page
- Create Product
- Edit Product
- Delete Product
- Form validation
- Error handling
- Bootstrap styling improvements
- Authentication and Authorization
- Consumption of additional API endpoints

## Learning Objectives

This project demonstrates:

- ASP.NET Core MVC fundamentals
- Consuming REST APIs using HttpClient
- Razor Views
- Dependency Injection
- Configuration using appsettings.json
- Separation of concerns between frontend and backend

## License

Educational project created for learning ASP.NET Core MVC and Web API integration.
