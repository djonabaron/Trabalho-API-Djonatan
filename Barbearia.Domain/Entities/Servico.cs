namespace Barbearia.Domain.Entities;

public class Servico
{
    public int Id { get; set; }
    public int? BarbeariaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int DuracaoMinutos { get; set; }

    public bool DadosValidos()
    {
        if (string.IsNullOrWhiteSpace(Nome))
            return false;

        if (Preco <= 0)
            return false;

        if (DuracaoMinutos <= 0)
            return false;

        return true;
    }
}