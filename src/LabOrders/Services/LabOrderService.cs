using LabOrders.Domain;
using LabOrders.Data;
using LabOrders.Http;

namespace LabOrders.Services;

public sealed class LabOrderService(ILabOrderRepository repo)
{
    public async Task<LabOrder> CreateAsync(CreateLabOrderDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.PatientId))
            throw new ValidationError("PatientId is required.");
        if (string.IsNullOrWhiteSpace(dto.TestCode))
            throw new ValidationError("TestCode is required.");

        var entity = new LabOrder(
            Id: Guid.NewGuid(),
            PatientId: dto.PatientId.Trim(),
            TestCode: dto.TestCode.Trim(),
            Status: LabOrderStatus.Requested,
            CreatedAt: DateTimeOffset.UtcNow);

        await repo.AddAsync(entity, ct);
        return entity;
    }

    public Task<LabOrder?> GetByIdAsync(Guid id, CancellationToken ct)
        => repo.GetAsync(id, ct);
}
