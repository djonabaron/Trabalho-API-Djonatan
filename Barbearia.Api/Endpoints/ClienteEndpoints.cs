using Barbearia.Application.Services;
using Barbearia.Domain.Entities;

namespace Barbearia.Api.Endpoints;

public static class ClienteEndpoints
{
    public static void MapClienteEndpoints(this WebApplication app)
    {
        app.MapGet("/clientes", (ClienteService service) =>
        {
            return Results.Ok(service.ObterTodos());
        });

        app.MapGet("/clientes/{id}", (int id, ClienteService service) =>
        {
            var cliente = service.ObterPorId(id);

            if (cliente == null)
                return Results.NotFound();

            return Results.Ok(cliente);
        });

        app.MapPost("/clientes", (Cliente cliente, ClienteService service) =>
        {
            if (!service.Adicionar(cliente))
                return Results.BadRequest("Dados do cliente inválidos.");

            return Results.Created($"/clientes/{cliente.Id}", cliente);
        });

        app.MapPut("/clientes/{id}", (int id, Cliente cliente, ClienteService service) =>
        {
            cliente.Id = id;

            if (!service.Atualizar(cliente))
                return Results.BadRequest("Cliente inexistente ou dados inválidos.");

            return Results.Ok(cliente);
        });

        app.MapDelete("/clientes/{id}", (int id, ClienteService service) =>
        {
            if (!service.Remover(id))
                return Results.NotFound();

            return Results.NoContent();
        });
    }
}