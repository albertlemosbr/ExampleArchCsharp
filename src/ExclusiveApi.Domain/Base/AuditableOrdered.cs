namespace ExclusiveApi.Domain.Base;

/// <summary>
/// Order auditable base entity.
/// To be used in classes that need order auditable fields.
/// </summary>
public class AuditableOrdered : Auditable, IOrderable
{
    /// <inheritdoc/>
    public int Order { get; set; }
}

internal interface IOrderable
{
}