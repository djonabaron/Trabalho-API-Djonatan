using Barbearia.Application.Interfaces;
using Barbearia.Domain.Entities;

namespace Barbearia.Infrastructure.Repositories;

public class BarbeiroRepository : IBarbeiroRepository
{
    private readonly List<Barbeiro> _barbeiros = new();
    private int _proximoId = 1;

    public List<Barbeiro> ObterTodos()
    {
        return _barbeiros;
    }

    public Barbeiro? ObterPorId(int id)
    {
        return _barbeiros.FirstOrDefault(b => b.Id == id);
    }

    public void Adicionar(Barbeiro barbeiro)
    {
        barbeiro.Id = _proximoId++;
        _barbeiros.Add(barbeiro);
    }

    public bool Atualizar(Barbeiro barbeiro)
    {
        var existente = ObterPorId(barbeiro.Id);

        if (existente == null)
            return false;

        existente.BarbeariaId = barbeiro.BarbeariaId;
        existente.Nome = barbeiro.Nome;
        existente.Especialidade = barbeiro.Especialidade;
        existente.Ativo = barbeiro.Ativo;

        return true;
    }

    public bool Remover(int id)
    {
        var barbeiro = ObterPorId(id);

        if (barbeiro == null)
            return false;

        return _barbeiros.Remove(barbeiro);
    }
}