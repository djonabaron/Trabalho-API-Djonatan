using System;
using System.Collections.Generic;
using System.Linq;

namespace Barbearia.Domain.Entities;

public class Barbearia
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public Endereco Endereco { get; set; } = new();
    public List<Barbeiro> Barbeiros { get; set; } = new();
    public List<Servico> Servicos { get; set; } = new();

    public bool DadosValidos()
    {
        return !string.IsNullOrWhiteSpace(Nome)
            && Endereco != null
            && Endereco.DadosValidos();
    }

    public bool AdicionarBarbeiro(Barbeiro barbeiro)
    {
        if (barbeiro == null || string.IsNullOrWhiteSpace(barbeiro.Nome))
            return false;

        if (Barbeiros.Any(b =>
            (barbeiro.Id > 0 && b.Id == barbeiro.Id) ||
            b.Nome.Equals(barbeiro.Nome, StringComparison.OrdinalIgnoreCase)))
            return false;

        if (barbeiro.BarbeariaId.HasValue && barbeiro.BarbeariaId.Value != Id)
            return false;

        if (Id > 0)
            barbeiro.BarbeariaId = Id;

        Barbeiros.Add(barbeiro);
        return true;
    }

    public bool RemoverBarbeiro(int barbeiroId)
    {
        var barbeiro = Barbeiros.FirstOrDefault(b => b.Id == barbeiroId);

        if (barbeiro == null)
            return false;

        Barbeiros.Remove(barbeiro);

        if (barbeiro.BarbeariaId == Id)
            barbeiro.BarbeariaId = null;

        return true;
    }

    public bool AdicionarServico(Servico servico)
    {
        if (servico == null || !servico.DadosValidos())
            return false;

        if (Servicos.Any(s =>
            (servico.Id > 0 && s.Id == servico.Id) ||
            s.Nome.Equals(servico.Nome, StringComparison.OrdinalIgnoreCase)))
            return false;

        if (servico.BarbeariaId.HasValue && servico.BarbeariaId.Value != Id)
            return false;

        if (Id > 0)
            servico.BarbeariaId = Id;

        Servicos.Add(servico);
        return true;
    }

    public bool PossuiBarbeiros()
    {
        return Barbeiros.Count > 0;
    }

    public bool PossuiServicos()
    {
        return Servicos.Count > 0;
    }
}
