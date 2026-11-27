namespace EmployeeDepartmentManagement.Api.Services;

/// <summary>
/// Singleton service providing UTC timestamps.
/// </summary>
public interface ISystemClock
{
    DateTime UtcNow { get; }
}

public class SystemClock : ISystemClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}

/// <summary>
/// Transient service generating a unique operation ID per injection.
/// </summary>
public interface IOperationIdGenerator
{
    string NewOperationId();
}

public class OperationIdGenerator : IOperationIdGenerator
{
    public string NewOperationId() => Guid.NewGuid().ToString("N")[..8];
}
