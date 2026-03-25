namespace EditorTexto.Core.Entities;

/// <summary>
/// Cadastro de imóveis utilizados como referência nos documentos.
/// No projeto standalone, é gerenciado localmente.
/// No projeto finalístico, pode ser substituído pelo cadastro de imóveis
/// do Tabelionato via implementação alternativa de IImovelRepository.
///
/// Diferente do PessoaSnapshot, o imóvel não é "congelado" por padrão,
/// pois seus dados raramente mudam após o registro. Se necessário,
/// o DocumentoImovel pode armazenar um snapshot inline via JsonDadosNaEpoca.
/// </summary>
public class Imovel : BaseEntity
{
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
    public string? InscricaoEstadual { get; set; }

    /// <summary>
    /// Dados adicionais não estruturados, armazenados como JSON.
    /// Permite extensibilidade sem migrações de banco de dados.
    /// Ex.: confrontações, benfeitorias, ônus reais.
    /// </summary>
    public string? DadosExtras { get; set; }

    public ICollection<DocumentoImovel> Documentos { get; set; } = new List<DocumentoImovel>();
}