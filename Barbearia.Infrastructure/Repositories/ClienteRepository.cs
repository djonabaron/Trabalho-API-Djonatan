using Barbearia.Application.Interfaces;
using Barbearia.Domain.Entities;

namespace Barbearia.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly List<Cliente> _clientes = new();
    private int _proximoId = 1;

    public List<Cliente> ObterTodos()
    {
        return _clientes;
    }

    public Cliente? ObterPorId(int id)
    {
        return _clientes.FirstOrDefault(c => c.Id == id);
    }

    public void Adicionar(Cliente cliente)
    {
        cliente.Id = _proximoId++;
        _clientes.Add(cliente);
    }

    public bool Atualizar(Cliente cliente)
    {
        var existente = ObterPorId(cliente.Id);

        if (existente == null)
            return false;

        existente.Nome = cliente.Nome;
        existente.Email = cliente.Email;
        existente.Telefone = cliente.Telefone;

        return true;
    }

    public bool Remover(int id)
    {
        var cliente = ObterPorId(id);

        if (cliente == null)
            return false;

        return _clientes.Remove(cliente);
    }
}