namespace EditorTexto.Services.DTOs;

public class ImovelDto
{
    public int Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? Matricula { get; set; }
    public string? CartorioRegistro { get; set; }
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Uf { get; set; }
    public string? Cep { get; set; }
    public string? AreaTotal { get; set; }
    public string? AreaConstruida { get; set; }
    public string? InscricaoMunicipal { get; set; }
    public string? DadosExtras { get; set; }
}

public class SalvarImovelDto
{
    public int? Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? Matricula { get; set; }
    public string? CartorioRegistro { get; set; }
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Uf { get; set; }
    public string? Cep { get; set; }
    public string? AreaTotal { get; set; }
    public string? AreaConstruida { get; set; }
    public string? InscricaoMunicipal { get; set; }
    public string? DadosExtras { get; set; }
}