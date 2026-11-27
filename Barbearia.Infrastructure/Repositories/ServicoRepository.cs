using Barbearia.Application.Interfaces;
using Barbearia.Domain.Entities;

namespace Barbearia.Infrastructure.Repositories;

public class ServicoRepository : IServicoRepository
{
    private readonly List<Servico> _servicos = new();
    private int _proximoId = 1;

    public List<Servico> ObterTodos()
    {
        return _servicos;
    }

    public Servico? ObterPorId(int id)
    {
        return _servicos.FirstOrDefault(s => s.Id == id);
    }

    public void Adicionar(Servico servico)
    {
        servico.Id = _proximoId++;
        _servicos.Add(servico);
    }

    public bool Atualizar(Servico servico)
    {
        var existente = ObterPorId(servico.Id);

        if (existente == null)
            return false;

        existente.BarbeariaId = servico.BarbeariaId;
        existente.Nome = servico.Nome;
        existente.Preco = servico.Preco;
        existente.DuracaoMinutos = servico.DuracaoMinutos;

        return true;
    }

    public bool Remover(int id)
    {
        var servico = ObterPorId(id);

        if (servico == null)
            return false;

        return _servicos.Remove(servico);
    }
}