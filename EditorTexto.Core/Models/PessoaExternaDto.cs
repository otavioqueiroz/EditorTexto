namespace EditorTexto.Core.Models;

/// <summary>
/// DTO de transferência de dados de pessoa entre a fonte externa
/// e o sistema EditorTexto. É o contrato de dados que qualquer
/// implementação de IPessoaExternaService deve retornar.
///
/// Permite que o sistema finalístico retorne seus próprios objetos
/// de domínio convertidos para este DTO, sem expor suas entidades internas.
/// </summary>
public class PessoaExternaDto
{
    public string Id { get; set; } = string.Empty;
    public string NomeCompleto { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public string? Rg { get; set; }
    public string? OrgaoExpedidor { get; set; }
    public DateTime? DataNascimento { get; set; }
    public string? Nacionalidade { get; set; }
    public string? EstadoCivil { get; set; }
    public string? Profissao { get; set; }
    public string? Endereco { get; set; }
    public string? Cidade { get; set; }
    public string? Uf { get; set; }
    public string? Cep { get; set; }
    public string? NomeConjuge { get; set; }
    public string? CpfConjuge { get; set; }
    public string? RegimeBens { get; set; }

    /// <summary>
    /// Gera a qualificação completa da pessoa no formato notarial padrão.
    /// Ex.: "JOÃO DA SILVA, brasileiro, casado, advogado, portador do
    /// CPF 123.456.789-00 e RG 1.234.567 SSP/SP, residente e domiciliado
    /// na Rua das Flores, 123, São Paulo/SP."
    /// </summary>
    public string GerarQualificacaoNotarial()
    {
        var partes = new List<string>();

        if (!string.IsNullOrEmpty(NomeCompleto))
            partes.Add(NomeCompleto.ToUpper());
        if (!string.IsNullOrEmpty(Nacionalidade))
            partes.Add(Nacionalidade.ToLower());
        if (!string.IsNullOrEmpty(EstadoCivil))
            partes.Add(EstadoCivil.ToLower());
        if (!string.IsNullOrEmpty(Profissao))
            partes.Add(Profissao.ToLower());
        if (!string.IsNullOrEmpty(Cpf))
            partes.Add($"portador(a) do CPF {Cpf}");
        if (!string.IsNullOrEmpty(Rg))
            partes.Add($"RG {Rg} {OrgaoExpedidor}");
        if (!string.IsNullOrEmpty(Endereco))
            partes.Add($"residente e domiciliado(a) na {Endereco}, {Cidade}/{Uf}");

        return string.Join(", ", partes) + ".";
    }
}