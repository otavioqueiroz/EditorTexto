using EditorTexto.Core.Entities;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;
using Scriban;

namespace EditorTexto.Services.Implementations;

public class SnippetService : ISnippetService
{
    private readonly ISnippetRepository _snippetRepository;
    private readonly IModeloRepository _modeloRepository;

    public SnippetService(
        ISnippetRepository snippetRepository,
        IModeloRepository modeloRepository)
    {
        _snippetRepository = snippetRepository;
        _modeloRepository = modeloRepository;
    }

    public async Task<IEnumerable<SnippetDto>> ListarAsync()
    {
        var snippets = await _snippetRepository.GetAllAsync();
        return snippets.Select(s => MapToDto(s)).ToList();
    }

    public async Task<SnippetDto?> ObterAsync(int id)
    {
        var snippet = await _snippetRepository.GetByIdAsync(id);
        return snippet is null ? null : MapToDto(snippet);
    }

    public async Task<IEnumerable<SnippetDto>> ListarPorModeloAsync(int modeloId)
    {
        var modelo = await _modeloRepository.GetComSnippetsAsync(modeloId);
        if (modelo is null) return Enumerable.Empty<SnippetDto>();

        return modelo.Snippets
            .Select(s => MapToDto(s))
            .ToList();
    }

    public async Task<SnippetDto> CriarAsync(SnippetDto dto)
    {
        var snippet = new Snippet
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            ConteudoTemplate = dto.ConteudoTemplate,
            Tipo = dto.Tipo,
            SchemaFormulario = dto.SchemaFormulario,
            Ativo = dto.Ativo
        };

        await _snippetRepository.AddAsync(snippet);
        return MapToDto(snippet);
    }

    public async Task<SnippetDto> AtualizarAsync(SnippetDto dto)
    {
        var snippet = await _snippetRepository.GetByIdAsync(dto.Id)
            ?? throw new KeyNotFoundException($"Snippet {dto.Id} não encontrado.");

        snippet.Nome = dto.Nome;
        snippet.Descricao = dto.Descricao;
        snippet.ConteudoTemplate = dto.ConteudoTemplate;
        snippet.Tipo = dto.Tipo;
        snippet.SchemaFormulario = dto.SchemaFormulario;
        snippet.Ativo = dto.Ativo;

        await _snippetRepository.UpdateAsync(snippet);
        return MapToDto(snippet);
    }

    public async Task ExcluirAsync(int id)
    {
        var snippet = await _snippetRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Snippet {id} não encontrado.");

        await _snippetRepository.DeleteAsync(snippet);
    }

    public async Task<InstanciarSnippetResultDto> InstanciarAsync(
        int snippetId, Dictionary<string, string> valores)
    {
        var snippet = await _snippetRepository.GetByIdAsync(snippetId);
        if (snippet is null)
            return new InstanciarSnippetResultDto
            {
                Sucesso = false,
                TextoGerado = string.Empty,
                ErroMensagem = $"Snippet {snippetId} não encontrado."
            };

        try
        {
            var template = Template.Parse(snippet.ConteudoTemplate);

            if (template.HasErrors)
                return new InstanciarSnippetResultDto
                {
                    Sucesso = false,
                    TextoGerado = string.Empty,
                    ErroMensagem = string.Join("; ",
                        template.Messages.Select(m => m.Message))
                };

            var scriptObject = new Scriban.Runtime.ScriptObject();
            foreach (var (chave, valor) in valores)
                scriptObject[chave] = valor;

            var context = new Scriban.Runtime.TemplateContext();
            context.PushGlobal(scriptObject);

            var resultado = await template.RenderAsync(context);

            return new InstanciarSnippetResultDto
            {
                Sucesso = true,
                TextoGerado = resultado
            };
        }
        catch (Exception ex)
        {
            return new InstanciarSnippetResultDto
            {
                Sucesso = false,
                TextoGerado = string.Empty,
                ErroMensagem = ex.Message
            };
        }
    }

    private static SnippetDto MapToDto(Snippet s) => new()
    {
        Id = s.Id,
        Nome = s.Nome,
        Descricao = s.Descricao,
        ConteudoTemplate = s.ConteudoTemplate,
        Tipo = s.Tipo,
        TipoDescricao = s.Tipo,
        SchemaFormulario = s.SchemaFormulario,
        Ativo = s.Ativo
    };
}