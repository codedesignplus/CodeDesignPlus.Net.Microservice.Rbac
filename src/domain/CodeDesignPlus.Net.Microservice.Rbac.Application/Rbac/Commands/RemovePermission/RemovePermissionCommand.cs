namespace CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.Commands.RemovePermission;

/// <summary>
/// Removes a permission from an RBAC configuration.
/// </summary>
/// <param name="Id">The identifier of the configuration. <example>1b4e28ba-2fa1-41d2-883f-0016d3cca427</example></param>
/// <param name="IdRbacPermission">The identifier of the permission. <example>2c5f39cb-3fb2-42e3-994f-1127e4ddb538</example></param>
[DtoGenerator]
public record RemovePermissionCommand(Guid Id, Guid IdRbacPermission) : ICommand;

public class Validator : AbstractValidator<RemovePermissionCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.IdRbacPermission).NotEmpty().NotNull();
    }
}
