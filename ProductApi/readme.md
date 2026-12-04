# Product API

A simple ASP.NET Core Web API that exposes CRUD operations for products.

## Technologies

- ASP.NET Core
- .NET 11
- OpenAPI
- C#

## Project Structure

```text
ProductApi
│
├── Controllers
│   └── ProductsController.cs
│
├── Models
│   └── Product.cs
│
├── ProductApi.http
│
└── Program.cs
```

## Product Model

```json
{
  "id": 1,
  "name": "Laptop",
  "price": 900.0,
  "description": "Lenovo ThinkPad"
}
```

## Running the Application

```bash
dotnet run
```

By default the API is available at:

```text
http://localhost:5072
```

## OpenAPI Documentation

The OpenAPI specification can be accessed at:

```text
http://localhost:5072/openapi/v1.json
```

## Endpoints

### Get all products

```http
GET /api/products
```

### Get a product by id

```http
GET /api/products/{id}
```

Example:

```http
GET /api/products/1
```

### Create a product

```http
POST /api/products
```

Request body:

```json
{
  "name": "Monitor",
  "price": 199.99,
  "description": "HP 27 inches"
}
```

### Update a product

```http
PUT /api/products/{id}
```

Request body:

```json
{
  "id": 1,
  "name": "Laptop Updated",
  "price": 999.99,
  "description": "Updated description"
}
```

### Delete a product

```http
DELETE /api/products/{id}
```

## Testing

The project includes a `ProductApi.http` file that can be used to test all endpoints directly from Visual Studio or VS Code.

## Current Limitations

- Data is stored in memory.
- Changes are lost when the application stops.
- No database integration.
- No authentication or authorization.

## Future Improvements

- Entity Framework Core
- SQLite or SQL Server
- Validation attributes
- JWT Authentication
- Unit Tests
- Docker support

## License

Educational project for learning ASP.NET Core Web API fundamentals.
