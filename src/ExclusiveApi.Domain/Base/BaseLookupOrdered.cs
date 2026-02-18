namespace ExclusiveApi.Domain.Base;

/// <summary>
/// BaseLookup Ordered auditable base entity.
/// To be used in classes that need order auditable fields.
/// </summary>
public class BaseLookupOrdered : BaseLookup, IOrderable
{
    /// <inheritdoc/>
    public int Order { get; set; }
}