namespace LabOrders.Domain;

public abstract class DomainError : Exception
{
    protected DomainError(string message) : base(message) { }
}

public sealed class ValidationError(string message) : DomainError(message);
