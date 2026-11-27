using Barbearia.Domain.Entities;

namespace Barbearia.Application.Interfaces;

public interface IClienteRepository
{
    List<Cliente> ObterTodos();

    Cliente? ObterPorId(int id);

    void Adicionar(Cliente cliente);

    bool Atualizar(Cliente cliente);

    bool Remover(int id);
}