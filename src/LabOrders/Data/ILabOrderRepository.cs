using LabOrders.Domain;

namespace LabOrders.Data;

public interface ILabOrderRepository
{
    Task AddAsync(LabOrder order, CancellationToken ct);
    Task<LabOrder?> GetAsync(Guid id, CancellationToken ct);
}
