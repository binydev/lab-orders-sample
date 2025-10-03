namespace LabOrders.Domain;

public enum LabOrderStatus { Requested }

public sealed record LabOrder(
    Guid Id,
    string PatientId,
    string TestCode,
    LabOrderStatus Status,
    DateTimeOffset CreatedAt);
