namespace Barbearia.Domain.Entities;

public class Endereco
{
    public int Id { get; set; }
    public string Rua { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string CEP { get; set; } = string.Empty;

    public bool DadosValidos()
    {
        return !string.IsNullOrWhiteSpace(Rua)
            && !string.IsNullOrWhiteSpace(Numero)
            && !string.IsNullOrWhiteSpace(Bairro)
            && !string.IsNullOrWhiteSpace(Cidade)
            && !string.IsNullOrWhiteSpace(Estado)
            && !string.IsNullOrWhiteSpace(CEP);
    }

    public string ObterEnderecoCompleto()
    {
        return $"{Rua}, {Numero} - {Bairro}, {Cidade} - {Estado}, CEP: {CEP}";
    }
}
