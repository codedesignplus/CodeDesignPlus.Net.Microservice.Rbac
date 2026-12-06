using CodeDesignPlus.Net.Microservice.Rbac.Domain.Enums;
using CodeDesignPlus.Net.Microservice.Rbac.Domain.ValueObjects;

namespace CodeDesignPlus.Net.Microservice.Rbac.Application.Test.Rbac;

/// <summary>
/// The permissions of each microservice and the detail of each RBAC live in Redis as JSON. A cache written by one
/// version of ms-rbac is read by the next one, so the format has to stay the same across upgrades. The expected JSON
/// is the one produced by the previous version (.NET 9 and SDK 1.0.0-beta.14161).
/// </summary>
public class RbacCacheFormatTest
{
    private const string ExpectedResources = """[{"Id":"6f9619ff-8b86-d011-b42d-00c04fc964ff","Role":"20000000-0000-0000-0000-000000000008","Module":"Rbac","Service":"ms-rbac","Controller":"Rbac","Action":"GetRbac","Method":5},{"Id":"7a1c2d3e-4f50-4617-8293-a4b5c6d7e8f9","Role":"20000000-0000-0000-0000-000000000001","Module":"Units","Service":"ms-units","Controller":"Unit","Action":"UpdateUnit","Method":4}]""";

    private const string ExpectedRbac = """{"Id":"1b4e28ba-2fa1-11d2-883f-0016d3cca427","Name":"Kappali","Description":"Default","Permissions":[{"Id":"2c5f39cb-3fb2-42e3-994f-1127e4ddb538","Role":{"Id":"20000000-0000-0000-0000-000000000008","Name":"Auditor"},"Resource":{"Id":"3d6a4adc-4ac3-43f4-a05a-2238f5eec649","Module":"Rbac","Service":"ms-rbac","Controller":"Rbac","Action":"GetRbac","Method":5}}],"IsActive":true}""";

    private static List<RbacResourceDto> Resources() =>
    [
        new() { Id = Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff"), Role = "20000000-0000-0000-0000-000000000008", Module = "Rbac", Service = "ms-rbac", Controller = "Rbac", Action = "GetRbac", Method = HttpMethodEnum.GET },
        new() { Id = Guid.Parse("7a1c2d3e-4f50-4617-8293-a4b5c6d7e8f9"), Role = "20000000-0000-0000-0000-000000000001", Module = "Units", Service = "ms-units", Controller = "Unit", Action = "UpdateUnit", Method = HttpMethodEnum.PATCH },
    ];

    private static RbacDto Rbac() => new()
    {
        Id = Guid.Parse("1b4e28ba-2fa1-11d2-883f-0016d3cca427"),
        Name = "Kappali",
        Description = "Default",
        IsActive = true,
        Permissions =
        [
            new RbacPermissionDto
            {
                Id = Guid.Parse("2c5f39cb-3fb2-42e3-994f-1127e4ddb538"),
                Role = Role.Create(Guid.Parse("20000000-0000-0000-0000-000000000008"), "Auditor"),
                Resource = Resource.Create(Guid.Parse("3d6a4adc-4ac3-43f4-a05a-2238f5eec649"), "Rbac", "ms-rbac", "Rbac", "GetRbac", HttpMethodEnum.GET)
            }
        ]
    };

    [Fact]
    public void Serialize_MicroservicePermissions_KeepsThePreviousFormat()
    {
        // Act
        var json = JsonSerializer.Serialize(Resources());

        // Assert
        Assert.Equal(ExpectedResources, json);
    }

    [Fact]
    public void Serialize_RbacDetail_KeepsThePreviousFormat()
    {
        // Act
        var json = JsonSerializer.Serialize(Rbac());

        // Assert
        Assert.Equal(ExpectedRbac, json);
    }

    [Fact]
    public void Deserialize_MicroservicePermissionsWrittenByThePreviousVersion_ReadsEveryField()
    {
        // Act
        var resources = JsonSerializer.Deserialize<List<RbacResourceDto>>(ExpectedResources);

        // Assert
        Assert.Equal(JsonSerializer.Serialize(Resources()), JsonSerializer.Serialize(resources));
        Assert.Equal(HttpMethodEnum.PATCH, resources[1].Method);
    }

    [Fact]
    public void Deserialize_RbacDetailWrittenByThePreviousVersion_RebuildsTheValueObjects()
    {
        // Act
        var rbac = JsonSerializer.Deserialize<RbacDto>(ExpectedRbac);

        // Assert
        var permission = Assert.Single(rbac.Permissions);
        Assert.Equal("Auditor", permission.Role.Name);
        Assert.Equal("ms-rbac", permission.Resource.Service);
        Assert.Equal(HttpMethodEnum.GET, permission.Resource.Method);
        Assert.Equal(ExpectedRbac, JsonSerializer.Serialize(rbac));
    }
}
