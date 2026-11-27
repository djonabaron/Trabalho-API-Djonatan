using Barbearia.Application.Interfaces;
using Barbearia.Domain.Entities;

namespace Barbearia.Infrastructure.Repositories;

public class AgendamentoRepository : IAgendamentoRepository
{
    private readonly List<Agendamento> _agendamentos = new();
    private int _proximoId = 1;
    private int _proximoItemId = 1;

    public List<Agendamento> ObterTodos()
    {
        return _agendamentos.ToList();
    }

    public Agendamento? ObterPorId(int id)
    {
        return _agendamentos.FirstOrDefault(a => a.Id == id);
    }

    public void Adicionar(Agendamento agendamento)
    {
        agendamento.Id = _proximoId++;
        PrepararIdsDosItens(agendamento);
        _agendamentos.Add(agendamento);
    }

    public bool Atualizar(Agendamento agendamento)
    {
        var existente = ObterPorId(agendamento.Id);

        if (existente == null)
            return false;

        existente.ClienteId = agendamento.ClienteId;
        existente.BarbeiroId = agendamento.BarbeiroId;
        existente.DataHora = agendamento.DataHora;
        existente.Status = agendamento.Status;
        existente.Itens = agendamento.Itens;

        PrepararIdsDosItens(existente);
        return true;
    }

    public bool Remover(int id)
    {
        var agendamento = ObterPorId(id);

        if (agendamento == null)
            return false;

        return _agendamentos.Remove(agendamento);
    }

    private void PrepararIdsDosItens(Agendamento agendamento)
    {
        foreach (var item in agendamento.Itens)
        {
            if (item.Id <= 0)
                item.Id = _proximoItemId++;

            item.AgendamentoId = agendamento.Id;
        }
    }
}
