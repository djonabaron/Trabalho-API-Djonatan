using Barbearia.Application.Services;
using Barbearia.Domain.Entities;

namespace Barbearia.Api.Endpoints;

public static class BarbeiroEndpoints
{
    public static void MapBarbeiroEndpoints(this WebApplication app)
    {
        app.MapGet("/barbeiros", (BarbeiroService service) =>
        {
            return Results.Ok(service.ObterTodos());
        });

        app.MapGet("/barbeiros/{id}", (int id, BarbeiroService service) =>
        {
            var barbeiro = service.ObterPorId(id);

            if (barbeiro == null)
                return Results.NotFound();

            return Results.Ok(barbeiro);
        });

        app.MapPost("/barbeiros", (Barbeiro barbeiro, BarbeiroService service) =>
        {
            service.Adicionar(barbeiro);
            return Results.Created($"/barbeiros/{barbeiro.Id}", barbeiro);
        });

        app.MapPut("/barbeiros/{id}", (int id, Barbeiro barbeiro, BarbeiroService service) =>
        {
            barbeiro.Id = id;

            if (!service.Atualizar(barbeiro))
                return Results.NotFound();

            return Results.Ok(barbeiro);
        });

        app.MapDelete("/barbeiros/{id}", (int id, BarbeiroService service) =>
        {
            if (!service.Remover(id))
                return Results.NotFound();

            return Results.NoContent();
        });

        app.MapPut("/barbeiros/{id}/desativar", (int id, BarbeiroService service) =>
        {
            if (!service.Desativar(id))
                return Results.BadRequest("Não foi possível desativar o barbeiro.");

            return Results.Ok("Barbeiro desativado!");
        });

        app.MapPut("/barbeiros/{id}/reativar", (int id, BarbeiroService service) =>
        {
            if (!service.Reativar(id))
                return Results.BadRequest("Não foi possível reativar o barbeiro.");

            return Results.Ok("Barbeiro reativado!");
        });
    }
}