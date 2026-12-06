namespace CodeDesignPlus.Net.Microservice.Rbac.Domain.ValueObjects;

/// <summary>
/// A role of the role catalog.
/// </summary>
public sealed partial class Role
{
    [GeneratedRegex(@"^0x[0-9]{32}$")]
    private static partial Regex Regex();

    /// <summary>
    /// The identifier of the role in the role catalog.
    /// </summary>
    /// <example>20000000-0000-0000-0000-000000000008</example>
    public Guid Id { get; private set; }

    /// <summary>
    /// The name of the role.
    /// </summary>
    /// <example>Revisor Fiscal</example>
    public string Name { get; private set; }

    public Role(Guid id, string name)
    {
        DomainGuard.GuidIsEmpty(id, Errors.IdRoleIsInvalid);
        DomainGuard.IsNullOrEmpty(name, Errors.NameRoleIsInvalid);

        this.Id = id;
        this.Name = name;
    }

    public static Role Create(Guid id, string name)
    {
        return new Role(id, name);
    }
}
