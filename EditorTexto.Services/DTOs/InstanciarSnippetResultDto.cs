namespace EditorTexto.Services.DTOs;

public class InstanciarSnippetResultDto
{
    public bool Sucesso { get; set; }
    public string TextoGerado { get; set; } = string.Empty;
    public string? ErroMensagem { get; set; }
}