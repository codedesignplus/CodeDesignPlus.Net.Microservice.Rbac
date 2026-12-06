using CodeDesignPlus.Net.Microservice.Rbac.Domain.Enums;
using CodeDesignPlus.Net.Microservice.Rbac.gRpc;

namespace CodeDesignPlus.Net.Microservice.Rbac.gRpc.Test;

/// <summary>
/// El dominio y el gRPC numeran los verbos distinto; el gRPC tiene que traducir, no castear (plan 031 de pendings).
/// </summary>
public class RbacServiceTest
{
    [Theory]
    [InlineData(HttpMethodEnum.GET, HttpMethod.Get)]
    [InlineData(HttpMethodEnum.POST, HttpMethod.Post)]
    [InlineData(HttpMethodEnum.PUT, HttpMethod.Put)]
    [InlineData(HttpMethodEnum.PATCH, HttpMethod.Patch)]
    [InlineData(HttpMethodEnum.DELETE, HttpMethod.Delete)]
    [InlineData(HttpMethodEnum.None, HttpMethod.None)]
    public void ToProto_TraduceCadaVerbo(HttpMethodEnum domain, HttpMethod expected)
    {
        Assert.Equal(expected, RbacService.ToProto(domain));
    }

    [Fact]
    public async Task GetRbac_EnviaLosGetComoGet()
    {
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(x => x.Send(It.IsAny<Application.Rbac.Queries.GetRbacByMicroservice.GetRbacByMicroserviceQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new RbacResourceDto { Role = "20000000-0000-0000-0000-000000000008", Module = "PruebaRbac", Controller = "Rbac", Action = "GetRbac", Method = HttpMethodEnum.GET }]);

        var response = await new RbacService(mediator.Object).GetRbac(new GetRbacRequest { Microservice = "ms-rbac" }, null!);

        var resource = Assert.Single(response.Resources);
        Assert.Equal(HttpMethod.Get, resource.Method);
    }

    /// <summary>
    /// Every microservice loads its permissions through this response. The bytes are the ones produced by the previous
    /// version (.NET 9 and SDK 1.0.0-beta.14161): an upgrade must not change what the SDK of the other services reads.
    /// </summary>
    [Fact]
    public async Task GetRbac_KeepsThePreviousWireFormat()
    {
        // Arrange
        const string expected = "Cj0KJDIwMDAwMDAwLTAwMDAtMDAwMC0wMDAwLTAwMDAwMDAwMDAwOBIEUmJhYxoEUmJhYyIHR2V0UmJhYygECkEKJDIwMDAwMDAwLTAwMDAtMDAwMC0wMDAwLTAwMDAwMDAwMDAwMRIFVW5pdHMaBFVuaXQiClVwZGF0ZVVuaXQoBQ==";
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(x => x.Send(It.IsAny<Application.Rbac.Queries.GetRbacByMicroservice.GetRbacByMicroserviceQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new RbacResourceDto { Id = Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff"), Role = "20000000-0000-0000-0000-000000000008", Module = "Rbac", Service = "ms-rbac", Controller = "Rbac", Action = "GetRbac", Method = HttpMethodEnum.GET },
                new RbacResourceDto { Id = Guid.Parse("7a1c2d3e-4f50-4617-8293-a4b5c6d7e8f9"), Role = "20000000-0000-0000-0000-000000000001", Module = "Units", Service = "ms-units", Controller = "Unit", Action = "UpdateUnit", Method = HttpMethodEnum.PATCH },
            ]);

        // Act
        var response = await new RbacService(mediator.Object).GetRbac(new GetRbacRequest { Microservice = "ms-rbac" }, null!);

        // Assert
        Assert.Equal(expected, Convert.ToBase64String(Google.Protobuf.MessageExtensions.ToByteArray(response)));
    }
}
