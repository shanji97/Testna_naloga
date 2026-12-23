# Product API Evaluation Task

This repository contains a small .NET 10 Web API created for a technical interview task.

The API uses Minimal APIs, an in-memory product repository, Swagger UI, and xUnit v3 tests.

## Requirements Covered

- Product model with:
  - Id
  - Name
  - Price
  - CategoryId

- Category model with:
  - Id
  - Name
  - Description

- Product filtering endpoint
- Product update endpoint
- Repository abstraction through `IProductRepository`
- Dependency injection
- Input validation
- Swagger UI
- Unit and endpoint tests

## Project Structure

```text
PoC
├── PoC
│   ├── Endpoints
│   │   └── ProductEndpoints.cs
│   ├── Http
│   │   ├── Products.Valid.http
│   │   ├── Products.Invalid.http
│   │   └── Swagger.http
│   └── Program.cs
│
├── PoC.Core
│   ├── Contracts
│   │   ├── ProductFilter.cs
│   │   └── UpdateProductRequest.cs
│   ├── Model
│   │   ├── Category.cs
│   │   └── Product.cs
│   └── Repository
│       ├── IProductRepository.cs
│       └── InMemoryRepository.cs
│
└── PoC.Tests
    ├── Endpoints
    │   └── ProductEndpointsTests.cs
    └── Repository
        └── InMemoryRepositoryTests.cs
```

## Running the API

Install a supported .NET 10 SDK from <https://dotnet.microsoft.com/download/dotnet/10.0>.
The repository selects stable SDK 10.0.116 or a newer .NET 10 feature band.
The NuGet dependency graph is committed in each project’s `packages.lock.json`.

From the solution root:

```bash
dotnet restore --locked-mode
dotnet build -c Release --no-restore
dotnet run --project PoC
```

The HTTPS launch profile uses:

```text
https://localhost:7266
```

## Swagger

Swagger UI:

```text
https://localhost:7266/swagger
```

Swagger JSON:

```text
https://localhost:7266/swagger/v1/swagger.json
```

## Endpoints

### Get filtered products

```http
GET /api/products
```

Optional query parameters:

```text
name
categoryId
minPrice
maxPrice
```

Examples:

```http
GET /api/products
GET /api/products?name=lap
GET /api/products?categoryId=1
GET /api/products?minPrice=10&maxPrice=100
```

### Update product

```http
PATCH /api/products/{id}
```

Example request body:

```json
{
  "name": "Updated Laptop",
  "price": 999.99
}
```

Both fields are optional, but at least one must be provided.

Valid examples:

```json
{
  "name": "Mechanical Keyboard"
}
```

```json
{
  "price": 34.99
}
```

## Validation

The API handles invalid input gracefully.

Examples of invalid input:

- Negative minimum price
- Negative maximum price
- Minimum price greater than maximum price
- Empty update request
- Empty product name
- Negative product price
- Updating a non-existing product

## Architecture Notes

The API project does not directly access the data store.

Instead, the endpoint handlers depend on:

```csharp
IProductRepository
```

The current implementation is:

```csharp
InMemoryRepository
```

This makes the data access implementation replaceable without changing the endpoint code.

The API uses Minimal APIs to keep the solution simple and focused for the evaluation task.

## Tests

The solution uses xUnit v3 with Microsoft.Testing.Platform, selected in `global.json`.
Run the complete test suite with:

```bash
dotnet test --solution PoC.slnx -c Release
```

The tests cover:

- Filtering by name
- Filtering by category
- Filtering by price range
- Updating product name and price
- Updating only name
- Updating only price
- Missing product update
- Endpoint behavior with a fake repository
- Endpoint validation responses
- The default in-memory repository through actual HTTP endpoint handlers, including filter/update/read-back
- The Swagger JSON document and both public product routes

## Manual HTTP Tests

Manual request files are available in:

```text
PoC/Http
```

Files:

```text
Products.Valid.http
Products.Invalid.http
Swagger.http
```

These can be used from Visual Studio or another HTTP client that supports `.http` files.

## Technologies

- .NET 10
- ASP.NET Core Minimal APIs
- Swashbuckle Swagger UI
- xUnit v3
- Central Package Management


## .NET 10 migration notes

- Shared `Directory.Build.props` targets `net10.0`; its filename and the central version file `Directory.Packages.props` use canonical casing so Linux and Windows resolve both consistently.
- All projects use the shared target; the test project inherits it rather than duplicating it.
- `global.json` selects stable .NET 10, and package versions remain centralized. Lockfiles preserve the resolved dependencies. Change versions centrally, run `dotnet restore --force-evaluate`, review the lockfile changes and repeat tests.
- Swashbuckle stays in its existing 10.x major line, ASP.NET Core MVC Testing aligns with .NET 10, and xUnit v3 uses its current Microsoft Testing Platform runner.
- This migration preserves the application API, routes, validation responses, repository and Swagger setup. No database or deployment is introduced.
- In a resource-constrained build runner, if multiple MSBuild nodes fail to start, use `dotnet restore -m:1 -nr:false -p:BuildInParallel=false --locked-mode` and the equivalent flags on `dotnet build`.
- To audit direct and transitive NuGet packages: `dotnet list package --vulnerable --include-transitive` after restore.

- Existing price-range regression corrected: only Keyboard (74.45) and Book (40.00) satisfy the inclusive `[10, 100]` interval in the seeded dataset. Laptop (1200.00) and Coffee accessories (5.99) do not. The test now checks the exact matching IDs; filtering has not changed.
- If a constrained runner specifically disallows the local named pipe required by `dotnet test`, the supported xUnit direct in-process runner can execute the built test assembly instead: `dotnet PoC.Tests/bin/Release/net10.0/PoC.Tests.dll`. Normal environments should use `dotnet test` first.

- The develop branch already enables PublishAot; that setting remains unchanged, and the lockfile includes the SDK's ILCompiler and ILLink packages. Native AOT publishing is separate from the verified managed Release build and HTTP tests and has not been validated. Verify a native publish with the target platform's native toolchain before deployment.
