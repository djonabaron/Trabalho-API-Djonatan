namespace Barbearia.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    public bool DadosValidos()
    {
        if (string.IsNullOrWhiteSpace(Nome))
            return false;

        if (string.IsNullOrWhiteSpace(Email) ||
            !Email.Contains("@") ||
            !Email.Contains("."))
            return false;

        string numeros = new string(Telefone.Where(char.IsDigit).ToArray());

        if (numeros.Length < 10)
            return false;

        return true;
    }
}