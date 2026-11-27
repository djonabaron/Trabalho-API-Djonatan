using Barbearia.Application.Interfaces;
using Barbearia.Domain.Entities;

namespace Barbearia.Application.Services;

public class ClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public List<Cliente> ObterTodos()
    {
        return _repository.ObterTodos();
    }

    public Cliente? ObterPorId(int id)
    {
        return _repository.ObterPorId(id);
    }

    public bool Adicionar(Cliente cliente)
    {
        if (!cliente.DadosValidos())
            return false;

        _repository.Adicionar(cliente);
        return true;
    }

    public bool Atualizar(Cliente cliente)
    {
        if (!cliente.DadosValidos())
            return false;

        return _repository.Atualizar(cliente);
    }

    public bool Remover(int id)
    {
        return _repository.Remover(id);
    }
}