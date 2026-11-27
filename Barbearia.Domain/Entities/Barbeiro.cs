namespace Barbearia.Domain.Entities;

public class Barbeiro
{
    public int Id { get; set; }
    public int? BarbeariaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Especialidade { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;

    public bool Desativar()
    {
        if (!Ativo)
            return false;

        Ativo = false;
        return true;
    }

    public bool Reativar()
    {
        if (Ativo)
            return false;

        Ativo = true;
        return true;
    }
}
