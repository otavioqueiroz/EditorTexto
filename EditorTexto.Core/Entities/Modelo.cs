using EditorTexto.Core.Enums;

namespace EditorTexto.Core.Entities;

public class Modelo : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public TipoAto TipoAto { get; set; }
    public string ConteudoJson { get; set; } = string.Empty;
    public string ConteudoTemplate { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;

    public string TipoAtoDescricao => TipoAto.ToString();

    // Navegações
    public ICollection<ModeloSnippet> ModeloSnippets { get; set; }
        = new List<ModeloSnippet>();

    public ICollection<Snippet> Snippets { get; set; }
        = new List<Snippet>();

    public ICollection<Documento> Documentos { get; set; }
        = new List<Documento>();
}