using System.ComponentModel;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Rbac.Rest.Controllers;

/// <summary>
/// RBAC configurations: the permissions that say which role can call which endpoint of each microservice. Only one
/// configuration is active at a time, and every microservice applies the permissions of the active one. Each
/// microservice reloads its permissions periodically, so a change can take a few minutes to apply.
/// </summary>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Configuraciones de RBAC")]
public class RbacController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the RBAC configurations
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. For example, the active configuration:
    /// <c>filters=isActive=true</c>.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of RBAC configurations.</returns>
    [HttpGet]
    [Description("Consultar las configuraciones de RBAC")]
    [ProducesResponseType<Pagination<RbacDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRbac([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllRbacQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets an RBAC configuration
    /// </summary>
    /// <remarks>
    /// The configuration comes with all its permissions.
    /// </remarks>
    /// <param name="id">The identifier of the configuration.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The RBAC configuration.</returns>
    [HttpGet("{id}")]
    [Description("Consultar una configuración de RBAC por id")]
    [ProducesResponseType<RbacDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRbacById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRbacByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates an RBAC configuration
    /// </summary>
    /// <remarks>
    /// The client generates the identifier, so the request can be sent again safely after a network failure: a
    /// second request with the same identifier changes nothing. A configuration can be created active only when no
    /// other one is active; otherwise create it inactive, as a draft.
    /// </remarks>
    /// <param name="data">The configuration and its permissions.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The configuration was created.</returns>
    [HttpPost]
    [Description("Crear una configuración de RBAC")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateRbac([FromBody] CreateRbacDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateRbacCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates an RBAC configuration
    /// </summary>
    /// <remarks>
    /// The list of permissions in the body replaces the current one: a permission left out is removed. To add or
    /// remove a single permission, use the permission endpoints. A configuration can be activated only when no other
    /// one is active.
    /// </remarks>
    /// <param name="id">The identifier of the configuration.</param>
    /// <param name="data">The new data of the configuration.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The configuration was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar una configuración de RBAC")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateRbac(Guid id, [FromBody] UpdateRbacDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateRbacCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes an RBAC configuration
    /// </summary>
    /// <remarks>
    /// If the configuration is the active one, the microservices stop receiving its permissions.
    /// </remarks>
    /// <param name="id">The identifier of the configuration.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The configuration was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar una configuración de RBAC")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteRbac(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteRbacCommand(id), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Adds a permission to an RBAC configuration
    /// </summary>
    /// <remarks>
    /// The other permissions of the configuration stay as they are.
    /// </remarks>
    /// <param name="id">The identifier of the configuration.</param>
    /// <param name="data">The permission to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The permission was added.</returns>
    [HttpPost("{id}/permissions")]
    [Description("Agregar un permiso a una configuración de RBAC")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AddPermission(Guid id, [FromBody] AddPermissionDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<AddPermissionCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Removes a permission from an RBAC configuration
    /// </summary>
    /// <param name="id">The identifier of the configuration.</param>
    /// <param name="idRbacPermission">The identifier of the permission.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The permission was removed.</returns>
    [HttpDelete("{id}/permissions/{idRbacPermission}")]
    [Description("Quitar un permiso de una configuración de RBAC")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemovePermission(Guid id, Guid idRbacPermission, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemovePermissionCommand(id, idRbacPermission), cancellationToken);

        return NoContent();
    }
}
