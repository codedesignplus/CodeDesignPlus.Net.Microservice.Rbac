using CodeDesignPlus.Net.Microservice.Rbac.Domain.ValueObjects;
using CodeDesignPlus.Microservice.Api.Dtos;
using CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.Commands.CreateRbac;
using CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.Commands.UpdateRbac;
using CodeDesignPlus.Net.Microservice.Rbac.Application.Rbac.Commands.AddPermission;
using CodeDesignPlus.Net.Microservice.Rbac.Domain.Entities;

namespace CodeDesignPlus.Net.Microservice.Rbac.Application.Setup;

public static class MapsterConfigRbac
{
    public static void Configure()
    {
        //Rbac
        TypeAdapterConfig<CreateRbacDto, CreateRbacCommand>.NewConfig();
        TypeAdapterConfig<UpdateRbacDto, UpdateRbacCommand>.NewConfig();
        TypeAdapterConfig<RbacAggregate, RbacDto>
            .NewConfig()
            .MapWith(x => new RbacDto()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Permissions = x.Permissions.Select(p => new RbacPermissionDto
                {
                    Id = p.Id,
                    Role = Role.Create(p.Role.Id, p.Role.Name),
                    Resource = Resource.Create(p.Resource.Id, p.Resource.Module, p.Resource.Service, p.Resource.Controller, p.Resource.Action, p.Resource.Method)
                }).ToList(),
                IsActive = x.IsActive
            });

        //Permission
        TypeAdapterConfig<AddPermissionDto, AddPermissionCommand>
            .NewConfig()
            .ConstructUsing(dto => new AddPermissionCommand(
                dto.Id,
                dto.IdRbacPermission,
                Role.Create(dto.Role.Id, dto.Role.Name),
                Resource.Create(dto.Resource.Id, dto.Resource.Module, dto.Resource.Service, dto.Resource.Controller, dto.Resource.Action, dto.Resource.Method)
            ));

        //RbacPermissionEntity
        TypeAdapterConfig<RbacPermissionEntity, RbacPermissionDto>
            .NewConfig()
            .ConstructUsing(entity => new RbacPermissionDto
            {
                Id = entity.Id,
                Role = Role.Create(entity.Role.Id, entity.Role.Name),
                Resource = Resource.Create(entity.Resource.Id, entity.Resource.Module, entity.Resource.Service, entity.Resource.Controller, entity.Resource.Action, entity.Resource.Method)
            });

        // MapWith y no ConstructUsing: con ConstructUsing, Mapster sigue mapeando por nombre despues de construir y
        // pisaba Role con Role.ToString() del objeto de valor, asi que el SDK recibia el nombre de la clase. El rol va
        // como el id del catalogo de ms-roles, que es lo que devuelve el directorio de roles (plan 035 de pendings).
        TypeAdapterConfig<RbacPermissionEntity, RbacResourceDto>
            .NewConfig()
            .MapWith(entity => new RbacResourceDto
            {
                Id = entity.Id,
                Role = entity.Role.Id.ToString(),
                Module = entity.Resource.Module,
                Service = entity.Resource.Service,
                Controller = entity.Resource.Controller,
                Action = entity.Resource.Action,
                Method = entity.Resource.Method
            });

    }
}
