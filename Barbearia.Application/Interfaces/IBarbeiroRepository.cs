using Barbearia.Domain.Entities;

namespace Barbearia.Application.Interfaces;

public interface IBarbeiroRepository
{
    List<Barbeiro> ObterTodos();
    Barbeiro? ObterPorId(int id);
    void Adicionar(Barbeiro barbeiro);
    bool Atualizar(Barbeiro barbeiro);
    bool Remover(int id);
}