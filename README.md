# Product API Assessment

A .NET 8 RESTful backend API for managing products with CRUD operations, validation, Swagger, in-memory persistence, and xUnit tests.

## Features
- CRUD endpoints for products under `/api/v1/products`
- FluentValidation for request validation
- Swagger/OpenAPI documentation
- Exception handling middleware
- Pagination support for collection reads
- xUnit integration/unit tests
- Docker support via Docker Compose

## Run locally
1. Restore packages:
   `dotnet restore`
2. Run tests:
   `dotnet test ProductApiAssessment.sln`
3. Start the API:
   `dotnet run --project src/Api/Api.csproj`
4. Open Swagger:
   `http://localhost:5206/swagger/index.html`

## Docker
```bash
docker compose up --build
```
