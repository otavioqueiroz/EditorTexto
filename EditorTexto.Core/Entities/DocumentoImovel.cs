namespace EditorTexto.Core.Entities;

/// <summary>
/// Tabela de junção entre Documento e Imóvel.
/// Mantém o vínculo relacional para buscas futuras.
/// Ex.: "Quais documentos envolvem a matrícula 45.123?"
/// </summary>
public class DocumentoImovel : BaseEntity
{
    public int DocumentoId { get; set; }
    public Documento Documento { get; set; } = null!;

    public int ImovelId { get; set; }
    public Imovel Imovel { get; set; } = null!;

    /// <summary>
    /// Papel do imóvel neste documento específico.
    /// Ex.: "Objeto da venda", "Bem dado em garantia".
    /// </summary>
    public string? Papel { get; set; }

    /// <summary>
    /// Valor do imóvel declarado neste ato específico.
    /// Pode diferir do valor cadastral do imóvel.
    /// </summary>
    public decimal? ValorDeclarado { get; set; }

    /// <summary>
    /// Snapshot JSON dos dados do imóvel na época do ato.
    /// Garante fidelidade histórica mesmo que o cadastro seja alterado.
    /// </summary>
    public string? SnapshotJson { get; set; }
}