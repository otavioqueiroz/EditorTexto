namespace EditorTexto.Core.Entities;

public class Snippet : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string ConteudoTemplate { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? SchemaFormulario { get; set; }
    public bool Ativo { get; set; } = true;

    // Navegações
    public ICollection<ModeloSnippet> ModeloSnippets { get; set; }
        = new List<ModeloSnippet>();

    public ICollection<Modelo> Modelos { get; set; }
        = new List<Modelo>();
}