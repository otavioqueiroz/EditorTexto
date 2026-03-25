namespace EditorTexto.Core.Entities;

/// <summary>
/// Entidade exclusiva do projeto standalone para demonstração.
/// Simula o cadastro de pessoas que, no projeto finalístico,
/// existirá no banco de dados principal do Tabelionato.
///
/// IMPORTANTE: Esta entidade NÃO deve ser referenciada pelas camadas
/// Core (interfaces), Services (casos de uso) ou por qualquer lógica
/// de negócio. Ela existe apenas para que o projeto Web standalone
/// tenha dados fictícios para demonstrar as funcionalidades.
///
/// No projeto finalístico, esta entidade é completamente ignorada.
/// A interface IPessoaExternaService é reimplementada apontando
/// para o cadastro real do Tabelionato.
/// </summary>
public class PessoaDemo : BaseEntity
{
    public string NomeCompleto { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public string? Rg { get; set; }
    public string? OrgaoExpedidor { get; set; }
    public DateTime? DataNascimento { get; set; }
    public string? Nacionalidade { get; set; } = "Brasileiro(a)";
    public string? EstadoCivil { get; set; }
    public string? Profissao { get; set; }
    public string? Endereco { get; set; }
    public string? Cidade { get; set; }
    public string? Uf { get; set; }
    public string? Cep { get; set; }
    public string? NomeConjuge { get; set; }
    public string? CpfConjuge { get; set; }
    public string? RegimeBens { get; set; }
}