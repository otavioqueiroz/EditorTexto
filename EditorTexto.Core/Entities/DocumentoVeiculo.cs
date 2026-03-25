namespace EditorTexto.Core.Entities;

/// <summary>
/// Tabela de junção entre Documento e Veículo.
/// Permite buscas como "Quais procurações envolvem a placa ABC-1234?"
/// </summary>
public class DocumentoVeiculo : BaseEntity
{
    public int DocumentoId { get; set; }
    public Documento Documento { get; set; } = null!;

    public int VeiculoId { get; set; }
    public Veiculo Veiculo { get; set; } = null!;

    public string? Papel { get; set; }
    public decimal? ValorDeclarado { get; set; }
    public string? SnapshotJson { get; set; }
}