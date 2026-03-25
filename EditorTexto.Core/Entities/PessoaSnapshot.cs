using EditorTexto.Core.Enums;

namespace EditorTexto.Core.Entities;

/// <summary>
/// Espelho imutável dos dados de uma pessoa no momento do ato notarial.
/// Garante integridade histórica: alterações futuras no cadastro não
/// afetam documentos já lavrados.
/// </summary>
public class PessoaSnapshot : BaseEntity
{
    /// <summary>
    /// ID da pessoa no sistema de origem.
    /// No standalone aponta para PessoaDemo.Id.
    /// No sistema finalístico aponta para o cadastro real.
    /// </summary>
    public string PessoaExternaId { get; set; } = string.Empty;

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
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public string? NomeConjuge { get; set; }
    public string? CpfConjuge { get; set; }   // <- linha que faltava
    public string? RgConjuge { get; set; }
    public string? ProfissaoConjuge { get; set; }
    public string? RegimeBens { get; set; }

    /// <summary>
    /// Gera a qualificação notarial completa da pessoa no formato
    /// utilizado em atos notariais brasileiros.
    ///
    /// Exemplo de saída:
    /// "JOÃO DA SILVA, brasileiro, casado, engenheiro,
    ///  portador do CPF 000.000.000-00, RG 00.000.000-0 SSP/SP,
    ///  residente e domiciliado na Rua das Flores, 100, São Paulo/SP."
    /// </summary>
    public string GerarQualificacaoNotarial()
    {
        var partes = new List<string>();

        // Nome sempre em maiúsculas
        partes.Add(NomeCompleto.ToUpper());

        if (!string.IsNullOrWhiteSpace(Nacionalidade))
            partes.Add(Nacionalidade.ToLower());

        if (!string.IsNullOrWhiteSpace(EstadoCivil))
        {
            var estadoCivil = EstadoCivil.ToLower();

            // Se casado, inclui regime de bens e nome do cônjuge se disponíveis
            if (estadoCivil.Contains("casad") &&
                !string.IsNullOrWhiteSpace(NomeConjuge))
            {
                var conjugeInfo = $"casado(a) com {NomeConjuge}";

                if (!string.IsNullOrWhiteSpace(RegimeBens))
                    conjugeInfo += $" pelo regime de {RegimeBens.ToLower()}";

                partes.Add(conjugeInfo);
            }
            else
            {
                partes.Add(estadoCivil);
            }
        }

        if (!string.IsNullOrWhiteSpace(Profissao))
            partes.Add(Profissao.ToLower());

        if (!string.IsNullOrWhiteSpace(Cpf))
            partes.Add($"portador(a) do CPF {FormatarCpf(Cpf)}");

        if (!string.IsNullOrWhiteSpace(Rg))
        {
            var rg = $"RG {Rg}";
            if (!string.IsNullOrWhiteSpace(OrgaoExpedidor))
                rg += $" {OrgaoExpedidor}";
            partes.Add(rg);
        }

        if (!string.IsNullOrWhiteSpace(Endereco))
        {
            var endereco = $"residente e domiciliado(a) na {Endereco}";
            if (!string.IsNullOrWhiteSpace(Cidade))
                endereco += $", {Cidade}";
            if (!string.IsNullOrWhiteSpace(Uf))
                endereco += $"/{Uf}";
            partes.Add(endereco);
        }

        return string.Join(", ", partes) + ".";
    }

    /// <summary>
    /// Retorna apenas o primeiro e último nome, útil para
    /// referências posteriores dentro do mesmo documento.
    /// Exemplo: "JOÃO DA SILVA" → "JOÃO SILVA"
    /// </summary>
    public string NomeAbreviado()
    {
        var partes = NomeCompleto.Trim().Split(' ',
            StringSplitOptions.RemoveEmptyEntries);

        if (partes.Length <= 2)
            return NomeCompleto.ToUpper();

        return $"{partes[0]} {partes[^1]}".ToUpper();
    }

    // ------------------------------------------------------------------
    // Helpers privados
    // ------------------------------------------------------------------
    private static string FormatarCpf(string cpf)
    {
        var limpo = new string(cpf.Where(char.IsDigit).ToArray());

        if (limpo.Length != 11)
            return cpf; // Devolve original se não conseguir formatar

        return $"{limpo[..3]}.{limpo[3..6]}.{limpo[6..9]}-{limpo[9..]}";
    }
}