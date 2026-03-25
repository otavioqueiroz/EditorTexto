using EditorTexto.Core.Enums;

namespace EditorTexto.Services.DTOs;

/// <summary>
/// DTO completo para abertura do editor.
/// Inclui o JSON do TipTap e todos os dados necessários para
/// reconstituir o estado completo da tela de edição.
/// </summary>
public class DocumentoEditorDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public TipoAto TipoAto { get; set; }
    public StatusDocumento Status { get; set; }
    public string? NumeroLivro { get; set; }
    public string? Folha { get; set; }
    public string? Termo { get; set; }

    /// <summary>
    /// Estado interno do TipTap em JSON. Enviado ao frontend
    /// para reconstituir o editor exatamente como foi salvo.
    /// </summary>
    public string? DocumentoJson { get; set; }

    /// <summary>
    /// HTML renderizado atual, usado para a pré-visualização
    /// inicial antes que o TipTap termine de montar.
    /// </summary>
    public string? DocumentoHtml { get; set; }

    public int? ModeloId { get; set; }
    public string? ModeloNome { get; set; }

    public List<ParticipanteEditorDto> Participantes { get; set; } = new();
    public List<ImovelResumoDto> Imoveis { get; set; } = new();
    public List<VeiculoResumoDto> Veiculos { get; set; } = new();
}

public class ParticipanteEditorDto
{
    public int Id { get; set; }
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
    public string? RegimeBens { get; set; }
    public string QualificacaoNotarial { get; set; } = string.Empty;
}