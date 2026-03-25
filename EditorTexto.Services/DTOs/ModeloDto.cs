using EditorTexto.Core.Enums;

namespace EditorTexto.Services.DTOs;

public class ModeloDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public TipoAto TipoAto { get; set; }
    public string TipoAtoDescricao { get; set; } = string.Empty;
    public string ConteudoJson { get; set; } = string.Empty;
    public string ConteudoTemplate { get; set; } = string.Empty;
    public bool Ativo { get; set; }

    public List<SnippetDto> Snippets { get; set; } = new();
}

public class SalvarModeloDto
{
    public int? Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public TipoAto TipoAto { get; set; }
    public string ConteudoTemplate { get; set; } = string.Empty;
    public string? ConteudoJson { get; set; }
    public List<int> SnippetsIds { get; set; } = new();
}