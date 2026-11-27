using Barbearia.Application.Interfaces;
using Barbearia.Domain.Entities;

namespace Barbearia.Application.Services;

public class BarbeiroService
{
    private readonly IBarbeiroRepository _repository;

    public BarbeiroService(IBarbeiroRepository repository)
    {
        _repository = repository;
    }

    public List<Barbeiro> ObterTodos()
    {
        return _repository.ObterTodos();
    }

    public Barbeiro? ObterPorId(int id)
    {
        return _repository.ObterPorId(id);
    }

    public void Adicionar(Barbeiro barbeiro)
    {
        _repository.Adicionar(barbeiro);
    }

    public bool Atualizar(Barbeiro barbeiro)
    {
        return _repository.Atualizar(barbeiro);
    }

    public bool Remover(int id)
    {
        return _repository.Remover(id);
    }

    public bool Desativar(int id)
    {
        var barbeiro = _repository.ObterPorId(id);

        if (barbeiro == null || !barbeiro.Desativar())
            return false;

        return _repository.Atualizar(barbeiro);
    }

    public bool Reativar(int id)
    {
        var barbeiro = _repository.ObterPorId(id);

        if (barbeiro == null || !barbeiro.Reativar())
            return false;

        return _repository.Atualizar(barbeiro);
    }
}