using Barbearia.Domain.Entities;

namespace Barbearia.Application.Interfaces;

public interface IServicoRepository
{
    List<Servico> ObterTodos();
    Servico? ObterPorId(int id);
    void Adicionar(Servico servico);
    bool Atualizar(Servico servico);
    bool Remover(int id);
}
