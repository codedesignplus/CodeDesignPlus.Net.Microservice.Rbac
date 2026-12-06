namespace CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.Commands.DeleteRbac;

public class DeleteRbacCommandHandler(IRbacRepository repository, IUserContext user, IPubSub pubsub, ICacheManager cacheManager) : ICommandHandler<DeleteRbacCommand>
{
    public async ValueTask<Unit> Handle(DeleteRbacCommand request, CancellationToken cancellationToken)
    {
        ApplicationGuard.IsNull(request, Errors.InvalidRequest);

        var aggregate = await repository.FindAsync<RbacAggregate>(request.Id, cancellationToken);

        ApplicationGuard.IsNull(aggregate, Errors.RbacNotFound);

        aggregate.Delete(user.IdUser);

        await repository.DeleteAsync<RbacAggregate>(aggregate.Id, cancellationToken);

        await cacheManager.InvalidateAsync(RbacCache.Keys(aggregate));

        await pubsub.PublishAsync(aggregate.GetAndClearEvents(), cancellationToken);

        return Unit.Value;
    }
}