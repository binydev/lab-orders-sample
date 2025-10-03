using LabOrders.Services;
using LabOrders.Http;
using LabOrders.Data;
using LabOrders.Domain;

namespace LabOrders.Tests;

public class LabOrderServiceTests
{
    [Fact]
    public async Task CreateAsync_Valid_SetsRequestedAndStores()
    {
        var repo = new InMemoryLabOrderRepository();
        var svc = new LabOrderService(repo);

        var created = await svc.CreateAsync(new CreateLabOrderDto("P-123", "CBC"), default);

        Assert.Equal(LabOrderStatus.Requested, created.Status);
        var fetched = await repo.GetAsync(created.Id, default);
        Assert.NotNull(fetched);
    }

    [Fact]
    public async Task CreateAsync_EmptyPatient_Throws()
    {
        var svc = new LabOrderService(new InMemoryLabOrderRepository());
        await Assert.ThrowsAsync<ValidationError>(() =>
            svc.CreateAsync(new CreateLabOrderDto("", "CBC"), default));
    }

    [Fact]
    public async Task CreateAsync_EmptyTestCode_Throws()
    {
        var svc = new LabOrderService(new InMemoryLabOrderRepository());
        await Assert.ThrowsAsync<ValidationError>(() =>
            svc.CreateAsync(new CreateLabOrderDto("P-123", ""), default));
    }

    [Fact]
    public async Task GetByIdAsync_NotFound_ReturnsNull()
    {
        var svc = new LabOrderService(new InMemoryLabOrderRepository());
        var got = await svc.GetByIdAsync(Guid.NewGuid(), default);
        Assert.Null(got);
    }

    [Fact]
    public async Task GetByIdAsync_Found_ReturnsOrder()
    {
        var repo = new InMemoryLabOrderRepository();
        var svc = new LabOrderService(repo);
        var created = await svc.CreateAsync(new CreateLabOrderDto("P-456", "LIPID"), default);

        var retrieved = await svc.GetByIdAsync(created.Id, default);

        Assert.NotNull(retrieved);
        Assert.Equal(created.Id, retrieved.Id);
        Assert.Equal("P-456", retrieved.PatientId);
        Assert.Equal("LIPID", retrieved.TestCode);
    }

    [Fact]
    public async Task CreateAsync_TrimsWhitespace()
    {
        var svc = new LabOrderService(new InMemoryLabOrderRepository());

        var created = await svc.CreateAsync(new CreateLabOrderDto("  P-789  ", "  GLUCOSE  "), default);

        Assert.Equal("P-789", created.PatientId);
        Assert.Equal("GLUCOSE", created.TestCode);
    }
}
