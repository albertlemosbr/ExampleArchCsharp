namespace ExclusiveApi.Domain.Base;
/// <summary>
/// Versionable base entity.
/// To be used in classes that need system versioning fields.
/// </summary>
public class Versionable : Auditable, IVersionable
{
    /// <inheritdoc/>
    public int Id { get; set; }

    /// <inheritdoc/>
    public DateTime SysStartTime { get; set; } = DateTime.Now;

    /// <inheritdoc/>
    public DateTime SysEndTime { get; set; } = DateTime.Now;
}

internal interface IVersionable
{
}