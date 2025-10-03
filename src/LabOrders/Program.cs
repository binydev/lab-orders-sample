using LabOrders.Data;
using LabOrders.Domain;
using LabOrders.Http;
using LabOrders.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton<ILabOrderRepository, InMemoryLabOrderRepository>();
builder.Services.AddScoped<LabOrderService>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapPost("/lab-orders", async (
    CreateLabOrderDto dto,
    LabOrderService svc,
    ILogger<Program> logger,
    CancellationToken ct) =>
{
    var created = await svc.CreateAsync(dto, ct);
    logger.LogInformation("lab_order_created {LabOrderId} {PatientId} {TestCode}", created.Id, created.PatientId, created.TestCode);
    return Results.Created($"/lab-orders/{created.Id}", new { created.Id });
});

app.MapGet("/lab-orders/{id:guid}", async (
    Guid id,
    LabOrderService svc,
    ILogger<Program> logger,
    CancellationToken ct) =>
{
    var order = await svc.GetByIdAsync(id, ct);
    if (order is null)
        return Results.Problem(statusCode: 404, title: "Lab order not found", detail: $"Id '{id}'");

    logger.LogInformation("lab_order_retrieved {LabOrderId}", id);
    return Results.Ok(order);
});

app.Run();
