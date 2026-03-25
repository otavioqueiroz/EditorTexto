namespace EditorTexto.Services.DTOs;

public class SnippetDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string ConteudoTemplate { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string TipoDescricao { get; set; } = string.Empty;
    public string? SchemaFormulario { get; set; }
    public bool Ativo { get; set; }
}