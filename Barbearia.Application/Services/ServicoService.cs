using Barbearia.Application.Interfaces;
using Barbearia.Domain.Entities;

namespace Barbearia.Application.Services;

public class ServicoService
{
    private readonly IServicoRepository _repository;

    public ServicoService(IServicoRepository repository)
    {
        _repository = repository;
    }

    public List<Servico> ObterTodos()
    {
        return _repository.ObterTodos();
    }

    public Servico? ObterPorId(int id)
    {
        return _repository.ObterPorId(id);
    }

    public bool Adicionar(Servico servico)
    {
        if (!servico.DadosValidos())
            return false;

        _repository.Adicionar(servico);
        return true;
    }

    public bool Atualizar(Servico servico)
    {
        if (!servico.DadosValidos())
            return false;

        return _repository.Atualizar(servico);
    }

    public bool Remover(int id)
    {
        return _repository.Remover(id);
    }
}