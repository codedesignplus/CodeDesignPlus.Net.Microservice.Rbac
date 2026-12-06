using CodeDesignPlus.Net.Microservice.Rbac.Domain.ValueObjects;

namespace CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.Commands.UpdateRbac;

/// <summary>
/// Updates an RBAC configuration and replaces its permissions.
/// </summary>
/// <param name="Id">Ignored: the identifier is taken from the route. <example>1b4e28ba-2fa1-41d2-883f-0016d3cca427</example></param>
/// <param name="Name">The name of the configuration. <example>Kappali permissions</example></param>
/// <param name="Description">What the configuration is for. <example>Permissions of the roles of the residential properties.</example></param>
/// <param name="IsActive">Whether the microservices apply this configuration. Only one configuration can be active; an inactive one is a draft. <example>true</example></param>
/// <param name="RbacPermissions">The complete list of permissions. It replaces the current one: a permission left out is removed. At least one.</param>
[DtoGenerator]
public record UpdateRbacCommand(Guid Id, string Name, string Description, bool IsActive, List<RbacPermissionDto> RbacPermissions) : ICommand;

public class Validator : AbstractValidator<UpdateRbacCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.Name).NotEmpty().NotNull().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Description).NotEmpty().NotNull().MaximumLength(FieldLength.Description);
        RuleFor(x => x.IsActive).NotNull();

        RuleFor(x => x.RbacPermissions).NotEmpty().NotNull();
    }
}
