
namespace Barbearia.Domain.Entities;

public class ItemAgendamento
{
    public int Id { get; set; }
    public int AgendamentoId { get; set; }
    public int ServicoId { get; set; }

    public string NomeServico { get; set; } = string.Empty;
    public decimal PrecoCobrado { get; set; }
    public int DuracaoMinutos { get; set; }

    public bool RegistrarServico(Servico servico)
    {
        if (servico == null || servico.Id <= 0 || !servico.DadosValidos())
            return false;

        ServicoId = servico.Id;
        NomeServico = servico.Nome;
        PrecoCobrado = servico.Preco;
        DuracaoMinutos = servico.DuracaoMinutos;

        return true;
    }

    public bool DadosValidos()
    {
        return ServicoId > 0
            && !string.IsNullOrWhiteSpace(NomeServico)
            && PrecoCobrado > 0
            && DuracaoMinutos > 0;
    }
}
