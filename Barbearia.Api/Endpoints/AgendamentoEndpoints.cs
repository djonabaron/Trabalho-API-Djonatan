
using Barbearia.Application.Services;
using Barbearia.Domain.Entities;

namespace Barbearia.Api.Endpoints;

public static class AgendamentoEndpoints
{
    public static void MapAgendamentoEndpoints(this WebApplication app)
    {
        app.MapGet("/agendamentos", (AgendamentoService service) =>
        {
            return Results.Ok(service.ObterTodos());
        });

        app.MapGet("/agendamentos/{id}", (int id, AgendamentoService service) =>
        {
            var agendamento = service.ObterPorId(id);

            return agendamento == null
                ? Results.NotFound()
                : Results.Ok(agendamento);
        });

        app.MapPost("/agendamentos", (Agendamento agendamento, AgendamentoService service) =>
        {
            if (!service.Adicionar(agendamento))
                return Results.BadRequest("Agendamento inválido ou serviço inexistente.");

            return Results.Created(
                $"/agendamentos/{agendamento.Id}",
                agendamento
            );
        });

        app.MapPut("/agendamentos/{id}", (int id, Agendamento agendamento, AgendamentoService service) =>
        {
            if (service.ObterPorId(id) == null)
                return Results.NotFound();

            agendamento.Id = id;

            if (!service.Atualizar(agendamento))
                return Results.BadRequest("Agendamento inválido ou referências inexistentes.");

            return Results.Ok(agendamento);
        });

        app.MapDelete("/agendamentos/{id}", (int id, AgendamentoService service) =>
        {
            return service.Remover(id)
                ? Results.NoContent()
                : Results.NotFound();
        });

        app.MapPut("/agendamentos/{id}/confirmar", (int id, AgendamentoService service) =>
        {
            return service.Confirmar(id)
                ? Results.Ok("Agendamento confirmado!")
                : Results.BadRequest("Não foi possível confirmar o agendamento.");
        });

        app.MapPut("/agendamentos/{id}/cancelar", (int id, AgendamentoService service) =>
        {
            return service.Cancelar(id)
                ? Results.Ok("Agendamento cancelado!")
                : Results.BadRequest("Não foi possível cancelar o agendamento.");
        });
    }
}
