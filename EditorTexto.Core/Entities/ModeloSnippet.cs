namespace EditorTexto.Core.Entities;

public class ModeloSnippet : BaseEntity
{
    public int ModeloId { get; set; }
    public Modelo? Modelo { get; set; }

    public int SnippetId { get; set; }
    public Snippet? Snippet { get; set; }

    public int Ordem { get; set; }
}