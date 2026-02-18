namespace ExclusiveApi.Domain;

public class Entity : IEntity
{
    /// <summary>
    /// Gets or sets the id of this entity.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string Nome { get; set; } = null!;


    /// <summary>
    /// Gets or sets a value indicating whether the record is a System item.
    /// System items cannot be deleted.
    /// </summary>
    public bool IsSystem { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the record is active or not.
    /// </summary>
    public bool IsActive { get; set; }
}