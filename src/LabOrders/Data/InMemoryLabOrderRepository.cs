using LabOrders.Domain;
using System.Collections.Concurrent;

namespace LabOrders.Data;

// Production: Replace with EF Core DbContext + MSSQL
// - Use DbSet<LabOrder> Orders
// - Call Orders.AddAsync(...) and SaveChangesAsync(ct)
// - Add index: CREATE INDEX IX_LabOrders_Patient_Test ON dbo.LabOrders (PatientId, TestCode)
public sealed class InMemoryLabOrderRepository : ILabOrderRepository
{
    private readonly ConcurrentDictionary<Guid, LabOrder> _store = new();

    public Task AddAsync(LabOrder order, CancellationToken ct)
    {
        _store[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task<LabOrder?> GetAsync(Guid id, CancellationToken ct)
        => Task.FromResult(_store.TryGetValue(id, out var o) ? o : null);
}
