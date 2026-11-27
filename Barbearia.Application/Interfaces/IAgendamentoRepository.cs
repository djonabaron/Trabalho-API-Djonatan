using Barbearia.Domain.Entities;

namespace Barbearia.Application.Interfaces;

public interface IAgendamentoRepository
{
    List<Agendamento> ObterTodos();

    Agendamento? ObterPorId(int id);

    void Adicionar(Agendamento agendamento);

    bool Atualizar(Agendamento agendamento);

    bool Remover(int id);
}
