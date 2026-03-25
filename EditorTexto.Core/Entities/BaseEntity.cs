namespace EditorTexto.Core.Entities;

/// <summary>
/// Classe base para todas as entidades do domínio.
/// Centraliza os campos de auditoria e a chave primária.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AlteradoEm { get; set; }
    public string? CriadoPor { get; set; }
    public string? AlteradoPor { get; set; }
}