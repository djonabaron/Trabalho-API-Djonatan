using System.Collections.Generic;
using System.Linq;

namespace Barbearia.Domain.Entities;

public class Agendamento
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int BarbeiroId { get; set; }
    public DateTime DataHora { get; set; }
    public string Status { get; set; } = "Agendado";
    public List<ItemAgendamento> Itens { get; set; } = new();

    public bool Confirmar()
    {
        if (Status != "Agendado")
            return false;

        Status = "Confirmado";
        return true;
    }

    public bool Cancelar()
    {
        if (Status != "Agendado" && Status != "Confirmado")
            return false;

        Status = "Cancelado";
        return true;
    }

    public bool AdicionarServico(Servico servico)
    {
        if (servico == null || !servico.DadosValidos())
            return false;

        var item = new ItemAgendamento();

        if (!item.RegistrarServico(servico))
            return false;

        item.AgendamentoId = Id;
        Itens.Add(item);
        return true;
    }

    public decimal CalcularTotal()
    {
        return Itens.Sum(item => item.PrecoCobrado);
    }
}
