using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Core.Interfaces.Services;
using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;

namespace EditorTexto.Services.Implementations;

public class ModeloService : IModeloService
{
    private readonly IModeloRepository _modeloRepository;
    private readonly ISnippetRepository _snippetRepository;
    private readonly ITemplateRenderService _templateRender;

    public ModeloService(
        IModeloRepository modeloRepository,
        ISnippetRepository snippetRepository,
        ITemplateRenderService templateRender)
    {
        _modeloRepository = modeloRepository;
        _snippetRepository = snippetRepository;
        _templateRender = templateRender;
    }

    public async Task<IEnumerable<ModeloDto>> ListarAsync(TipoAto? tipoAto = null)
    {
        var modelos = tipoAto.HasValue
            ? await _modeloRepository.GetByTipoAtoAsync(tipoAto.Value)
            : await _modeloRepository.GetAtivosAsync();

        return modelos.Select(MapToDto);
    }

    public async Task<ModeloDto?> ObterAsync(int id)
    {
        var modelo = await _modeloRepository.GetComSnippetsAsync(id);
        return modelo is null ? null : MapToDto(modelo);
    }

    public async Task<ModeloDto> SalvarAsync(SalvarModeloDto dto)
    {
        if (!_templateRender.ValidarTemplate(dto.ConteudoTemplate, out var erro))
            throw new InvalidOperationException($"Template inválido: {erro}");

        Modelo modelo;

        if (dto.Id.HasValue)
        {
            modelo = await _modeloRepository.GetComSnippetsAsync(dto.Id.Value)
                ?? throw new KeyNotFoundException($"Modelo {dto.Id} não encontrado.");

            modelo.Nome = dto.Nome;
            modelo.Descricao = dto.Descricao;
            modelo.TipoAto = dto.TipoAto;
            modelo.ConteudoTemplate = dto.ConteudoTemplate;
            modelo.ConteudoJson = dto.ConteudoJson;

            // Reconstrói os vínculos de snippets
            modelo.Snippets.Clear();
            await VincularSnippets(modelo, dto.SnippetsIds);

            await _modeloRepository.UpdateAsync(modelo);
        }
        else
        {
            modelo = new Modelo
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                TipoAto = dto.TipoAto,
                ConteudoTemplate = dto.ConteudoTemplate,
                ConteudoJson = dto.ConteudoJson,
                Ativo = true
            };

            await VincularSnippets(modelo, dto.SnippetsIds);
            await _modeloRepository.AddAsync(modelo);
        }

        return MapToDto(modelo);
    }

    public async Task ExcluirAsync(int id)
    {
        var modelo = await _modeloRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Modelo {id} não encontrado.");

        modelo.Ativo = false;
        await _modeloRepository.UpdateAsync(modelo);
    }

    public async Task<ModeloDto> DuplicarAsync(int id)
    {
        var original = await _modeloRepository.GetComSnippetsAsync(id)
            ?? throw new KeyNotFoundException($"Modelo {id} não encontrado.");

        var copia = new Modelo
        {
            Nome = $"{original.Nome} (cópia)",
            Descricao = original.Descricao,
            TipoAto = original.TipoAto,
            ConteudoTemplate = original.ConteudoTemplate,
            ConteudoJson = original.ConteudoJson,
            Ativo = true,
            Snippets = original.Snippets.Select(ms => new ModeloSnippet
            {
                SnippetId = ms.SnippetId,
                Ordem = ms.Ordem
            }).ToList()
        };

        await _modeloRepository.AddAsync(copia);
        return MapToDto(copia);
    }

    private async Task VincularSnippets(Modelo modelo, List<int> snippetsIds)
    {
        for (int i = 0; i < snippetsIds.Count; i++)
        {
            var snippetId = snippetsIds[i];
            if (!await _snippetRepository.ExistsAsync(snippetId))
                throw new KeyNotFoundException($"Snippet {snippetId} não encontrado.");

            modelo.Snippets.Add(new ModeloSnippet
            {
                SnippetId = snippetId,
                Ordem = i
            });
        }
    }

    private static ModeloDto MapToDto(Modelo m) => new()
    {
        Id = m.Id,
        Nome = m.Nome,
        Descricao = m.Descricao,
        TipoAto = m.TipoAto,
        TipoAtoDescricao = m.TipoAtoDescricao,
        ConteudoJson = m.ConteudoJson,
        ConteudoTemplate = m.ConteudoTemplate,
        Ativo = m.Ativo
    };
}