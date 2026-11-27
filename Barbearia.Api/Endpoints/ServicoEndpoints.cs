using Barbearia.Application.Services;
using Barbearia.Domain.Entities;

namespace Barbearia.Api.Endpoints;

public static class ServicoEndpoints
{
    public static void MapServicoEndpoints(this WebApplication app)
    {
        app.MapGet("/servicos", (ServicoService service) =>
        {
            return Results.Ok(service.ObterTodos());
        });

        app.MapGet("/servicos/{id}", (int id, ServicoService service) =>
        {
            var servico = service.ObterPorId(id);

            if (servico == null)
                return Results.NotFound();

            return Results.Ok(servico);
        });

        app.MapPost("/servicos", (Servico servico, ServicoService service) =>
        {
            if (!service.Adicionar(servico))
                return Results.BadRequest("Dados do serviço inválidos.");

            return Results.Created($"/servicos/{servico.Id}", servico);
        });

        app.MapPut("/servicos/{id}", (int id, Servico servico, ServicoService service) =>
        {
            servico.Id = id;

            if (!service.Atualizar(servico))
                return Results.BadRequest("Serviço inexistente ou dados inválidos.");

            return Results.Ok(servico);
        });

        app.MapDelete("/servicos/{id}", (int id, ServicoService service) =>
        {
            if (!service.Remover(id))
                return Results.NotFound();

            return Results.NoContent();
        });
    }
}