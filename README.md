# Lab Orders Sample

A minimal, readable .NET 8 Minimal API demonstrating clean validation, error handling, structured logging, and async patterns in ~100-150 lines of core code.

## What This Is

This is a focused sample showing:
- **Minimal API** endpoints with async/await and CancellationToken
- **Business validation** in a service layer with typed errors
- **Global exception handler** mapping domain errors to ProblemDetails
- **Structured logging** for observability
- **In-memory repository** with clear comments for production EF Core + MSSQL upgrade
- **xUnit tests** covering happy and validation paths

## How to Run

```bash
# Restore and build
dotnet build

# Run tests
dotnet test

# Start the API
dotnet run --project src/LabOrders

# In another terminal, create a lab order
curl -X POST http://localhost:5000/lab-orders \
  -H "Content-Type: application/json" \
  -d '{"patientId":"P-123","testCode":"CBC"}'

# Copy the returned ID and get the order
curl http://localhost:5000/lab-orders/<REPLACE_WITH_ID>

# Try a non-existent ID (returns 404 ProblemDetails)
curl http://localhost:5000/lab-orders/00000000-0000-0000-0000-000000000000
```

## Key Decisions

- **Simple in-memory repository**: Easy to test, clearly marked where EF Core/MSSQL would be integrated
- **Global exception handler**: Centralizes error responses; all endpoints throw typed errors (ValidationError, etc.)
- **Structured logging**: Uses message templates (`lab_order_created`, `lab_order_retrieved`) for query/alerting
- **Async everywhere**: All public methods use async/await and accept CancellationToken for cancellation support
- **ProblemDetails**: Standard RFC 7807 error responses for consistency

## Production Notes

To productionize this sample:

1. **Database**: Replace `InMemoryLabOrderRepository` with EF Core + MSSQL
   - Use `DbContext` with `DbSet<LabOrder>`
   - Add migration: `dotnet ef migrations add InitialCreate`
   - Create index: `CREATE INDEX IX_LabOrders_Patient_Test ON dbo.LabOrders (PatientId, TestCode);`

2. **Observability**: Add request logging, distributed tracing (Activity/W3C), and health checks
   - Configure logging providers (Application Insights, Seq, etc.)
   - Add `/health` endpoint with database check

3. **Validation**: Introduce FluentValidation as models grow more complex

4. **API Hardening**: Add rate limiting, input size limits, and API versioning

5. **Testing**: Add integration tests hitting real endpoints with WebApplicationFactory

## Project Structure

```
lab-orders-sample/
  src/LabOrders/
    Program.cs                          # Endpoints, DI, middleware
    Domain/LabOrder.cs                  # Domain model + enum
    Domain/Errors.cs                    # Typed errors
    Services/LabOrderService.cs         # Business logic + validation
    Data/ILabOrderRepository.cs         # Repository contract
    Data/InMemoryLabOrderRepository.cs  # In-memory impl (prod: EF Core)
    Http/CreateLabOrderDto.cs           # Request DTO
    Http/GlobalExceptionHandler.cs      # ProblemDetails mapper
  tests/LabOrders.Tests/
    LabOrderServiceTests.cs             # Service tests
  .editorconfig
  README.md
```

## License

MIT
