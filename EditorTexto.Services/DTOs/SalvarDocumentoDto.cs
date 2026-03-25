using EditorTexto.Core.Enums;

namespace EditorTexto.Services.DTOs;

/// <summary>
/// Payload recebido do frontend ao salvar o estado do editor.
/// O frontend envia tanto o JSON (para reedição futura) quanto
/// o HTML (para consultas rápidas e geração de PDF).
/// </summary>
public class SalvarDocumentoDto
{
    public int? Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public TipoAto TipoAto { get; set; }
    public string? NumeroLivro { get; set; }
    public string? Folha { get; set; }
    public string? Termo { get; set; }
    public string? DocumentoJson { get; set; }
    public string? DocumentoHtml { get; set; }
    public int? ModeloId { get; set; }
    public List<SalvarParticipanteDto> Participantes { get; set; } = new();
    public List<int> ImoveisIds { get; set; } = new();
    public List<int> VeiculosIds { get; set; } = new();
}

public class SalvarParticipanteDto
{
    public TipoParticipante TipoParticipante { get; set; }
    public int Ordem { get; set; }
    public string PessoaExternaId { get; set; } = string.Empty;
    public string NomeCompleto { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public string? Rg { get; set; }
    public string? OrgaoExpedidor { get; set; }
    public string? Nacionalidade { get; set; }
    public string? EstadoCivil { get; set; }
    public string? Profissao { get; set; }
    public string? Endereco { get; set; }
    public string? Cidade { get; set; }
    public string? Uf { get; set; }
    public string? NomeConjuge { get; set; }
    public string? CpfConjuge { get; set; }
    public string? RegimeBens { get; set; }
}

public class SalvarImovelVinculoDto
{
    public int ImovelId { get; set; }
    public string? Papel { get; set; }
    public decimal? ValorDeclarado { get; set; }
}

public class SalvarVeiculoVinculoDto
{
    public int VeiculoId { get; set; }
    public string? Papel { get; set; }
    public decimal? ValorDeclarado { get; set; }
}