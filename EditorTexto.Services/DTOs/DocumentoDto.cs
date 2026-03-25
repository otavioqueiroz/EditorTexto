using EditorTexto.Core.Enums;

namespace EditorTexto.Services.DTOs;

/// <summary>
/// DTO de leitura para listagem e consulta de documentos.
/// Não expõe o JSON interno do TipTap para não sobrecarregar
/// respostas de listagem com payloads grandes.
/// </summary>
public class DocumentoDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public TipoAto TipoAto { get; set; }
    public string TipoAtoDescricao { get; set; } = string.Empty;
    public StatusDocumento Status { get; set; }
    public string StatusDescricao { get; set; } = string.Empty;
    public string? NumeroLivro { get; set; }
    public string? Folha { get; set; }
    public string? Termo { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime? AlteradoEm { get; set; }
    public List<ParticipanteDto> Participantes { get; set; } = new();
    public List<ImovelResumoDto> Imoveis { get; set; } = new();
    public List<VeiculoResumoDto> Veiculos { get; set; } = new();
}

public class ParticipanteDto
{
    public int Id { get; set; }
    public TipoParticipante TipoParticipante { get; set; }
    public string TipoDescricao { get; set; } = string.Empty;
    public int Ordem { get; set; }
    public string PessoaExternaId { get; set; } = string.Empty;
    public string NomeCompleto { get; set; } = string.Empty;
    public string? Cpf { get; set; }
}

public class ImovelResumoDto
{
    public int ImovelId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? Matricula { get; set; }
    public string? Papel { get; set; }
    public decimal? ValorDeclarado { get; set; }
}

public class VeiculoResumoDto
{
    public int VeiculoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? Placa { get; set; }
    public string? Papel { get; set; }
    public decimal? ValorDeclarado { get; set; }
}