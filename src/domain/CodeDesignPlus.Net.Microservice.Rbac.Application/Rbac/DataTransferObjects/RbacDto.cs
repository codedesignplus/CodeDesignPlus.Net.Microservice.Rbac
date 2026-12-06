namespace CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.DataTransferObjects;

/// <summary>
/// An RBAC configuration: the set of permissions that says which role can call which endpoint of each microservice.
/// </summary>
public class RbacDto: IDtoBase
{
    /// <summary>
    /// The identifier of the configuration.
    /// </summary>
    /// <example>1b4e28ba-2fa1-41d2-883f-0016d3cca427</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The name of the configuration.
    /// </summary>
    /// <example>Kappali permissions</example>
    public required string Name { get; set; }

    /// <summary>
    /// What the configuration is for.
    /// </summary>
    /// <example>Permissions of the roles of the residential properties.</example>
    public required string Description { get; set; }

    /// <summary>
    /// The permissions of the configuration.
    /// </summary>
    public required List<RbacPermissionDto> Permissions { get; set; } = [];

    /// <summary>
    /// Whether the microservices apply this configuration. Only one configuration is active at a time.
    /// </summary>
    /// <example>true</example>
    public required bool IsActive { get; set; } 
}
