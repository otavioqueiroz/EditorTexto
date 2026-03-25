using EditorTexto.Core.Enums;

namespace EditorTexto.Core.Entities;

public class Documento : BaseEntity
{
    public string Titulo { get; set; } = string.Empty;
    public TipoAto TipoAto { get; set; }
    public StatusDocumento Status { get; set; } = StatusDocumento.Rascunho;

    public string? NumeroLivro { get; set; }
    public string? Folha { get; set; }
    public string? Termo { get; set; }

    public string? DocumentoJson { get; set; }
    public string? DocumentoHtml { get; set; }

    // FK para Modelo (opcional)
    public int? ModeloId { get; set; }
    public Modelo? Modelo { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime AlteradoEm { get; set; } = DateTime.UtcNow;

    // Navegações
    public ICollection<DocumentoParticipante> Participantes { get; set; }
        = new List<DocumentoParticipante>();

    public ICollection<DocumentoImovel> Imoveis { get; set; }
        = new List<DocumentoImovel>();

    public ICollection<DocumentoVeiculo> Veiculos { get; set; }
        = new List<DocumentoVeiculo>();
}