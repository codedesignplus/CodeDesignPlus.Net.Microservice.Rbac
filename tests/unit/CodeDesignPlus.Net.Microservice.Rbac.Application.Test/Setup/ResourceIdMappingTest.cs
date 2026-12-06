using CodeDesignPlus.Microservice.Api.Dtos;
using CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.Commands.AddPermission;
using CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.DataTransferObjects;
using CodeDesignPlus.Net.Microservice.Rbac.Application.Setup;
using CodeDesignPlus.Net.Microservice.Rbac.Domain;
using CodeDesignPlus.Net.Microservice.Rbac.Domain.Entities;
using CodeDesignPlus.Net.Microservice.Rbac.Domain.Enums;
using CodeDesignPlus.Net.Microservice.Rbac.Domain.ValueObjects;
using Xunit;

namespace CodeDesignPlus.Net.Microservice.Rbac.Application.Test.Setup;

/// <summary>
/// The identifier of a resource is the one the client sends: the mappings must not replace it with the identifier of
/// the permission or of the RBAC configuration.
/// </summary>
public class ResourceIdMappingTest
{
    private static readonly Guid ResourceId = Guid.Parse("3d6a4adc-40c2-43f4-aa52-2238f5eec649");
    private static readonly Guid PermissionId = Guid.Parse("2c5f39cb-3fb2-42e3-994f-1127e4ddb538");
    private static readonly Guid RbacId = Guid.Parse("1b4e28ba-2fa1-41d2-883f-0016d3cca427");

    private static readonly Role Role = Role.Create(Guid.Parse("20000000-0000-0000-0000-000000000008"), "Revisor Fiscal");

    private static Resource NewResource() => Resource.Create(ResourceId, "Units", "ms-units", "Unit", "GetUnits", HttpMethodEnum.GET);

    private static Mapper CreateMapper()
    {
        MapsterConfigRbac.Configure();
        return new Mapper(TypeAdapterConfig.GlobalSettings);
    }

    [Fact]
    public void AddPermissionDto_KeepsTheResourceIdSentByTheClient()
    {
        var dto = new AddPermissionDto { Id = RbacId, IdRbacPermission = PermissionId, Role = Role, Resource = NewResource() };

        var command = CreateMapper().Map<AddPermissionCommand>(dto);

        Assert.Equal(ResourceId, command.Resource.Id);
    }

    [Fact]
    public void RbacPermissionEntity_KeepsTheResourceId()
    {
        var entity = new RbacPermissionEntity { Id = PermissionId, Role = Role, Resource = NewResource() };

        var dto = CreateMapper().Map<RbacPermissionDto>(entity);

        Assert.Equal(PermissionId, dto.Id);
        Assert.Equal(ResourceId, dto.Resource.Id);
    }

    [Fact]
    public void RbacAggregate_KeepsTheResourceIdOfEachPermission()
    {
        var aggregate = RbacAggregate.Create(RbacId, "Kappali", "Permissions of Kappali", Guid.NewGuid());
        aggregate.AddPermission(PermissionId, Role, NewResource(), Guid.NewGuid());

        var dto = CreateMapper().Map<RbacDto>(aggregate);

        var permission = Assert.Single(dto.Permissions);
        Assert.Equal(PermissionId, permission.Id);
        Assert.Equal(ResourceId, permission.Resource.Id);
    }
}
