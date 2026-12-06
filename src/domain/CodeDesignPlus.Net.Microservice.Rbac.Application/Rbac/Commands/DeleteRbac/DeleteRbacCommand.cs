namespace CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.Commands.DeleteRbac;

/// <summary>
/// Deletes an RBAC configuration.
/// </summary>
/// <param name="Id">The identifier of the configuration. <example>1b4e28ba-2fa1-41d2-883f-0016d3cca427</example></param>
[DtoGenerator]
public record DeleteRbacCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteRbacCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
    }
}
