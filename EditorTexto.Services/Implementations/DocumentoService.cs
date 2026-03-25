using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Core.Interfaces.Services;
using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;

namespace EditorTexto.Services.Implementations;

public class DocumentoService : IDocumentoService
{
    private readonly IDocumentoRepository _repository;
    private readonly IModeloRepository _modeloRepository;
    private readonly IPdfService _pdfService;

    public DocumentoService(
        IDocumentoRepository repository,
        IModeloRepository modeloRepository,
        IPdfService pdfService)
    {
        _repository = repository;
        _modeloRepository = modeloRepository;
        _pdfService = pdfService;
    }

    // ------------------------------------------------------------------
    // Listagem sem filtro
    // ------------------------------------------------------------------
    public async Task<IEnumerable<DocumentoDto>> ListarAsync()
    {
        var docs = await _repository.GetAllAsync();
        return docs.Select(MapToDto);
    }

    // ------------------------------------------------------------------
    // Listagem com filtros
    // ------------------------------------------------------------------
    public async Task<IEnumerable<DocumentoDto>> ListarAsync(
        TipoAto? tipoAto, StatusDocumento? status)
    {
        var docs = await _repository.GetAllAsync();

        if (tipoAto.HasValue)
            docs = docs.Where(d => d.TipoAto == tipoAto.Value);

        if (status.HasValue)
            docs = docs.Where(d => d.Status == status.Value);

        return docs.Select(MapToDto);
    }

    // ------------------------------------------------------------------
    // Busca por texto
    // ------------------------------------------------------------------
    public async Task<IEnumerable<DocumentoDto>> BuscarAsync(string termo)
    {
        var docs = await _repository.BuscarAsync(termo);
        return docs.Select(MapToDto);
    }

    // ------------------------------------------------------------------
    // Obter simples
    // ------------------------------------------------------------------
    public async Task<DocumentoDto?> ObterAsync(int id)
    {
        var doc = await _repository.GetByIdAsync(id);
        return doc is null ? null : MapToDto(doc);
    }

    // ------------------------------------------------------------------
    // Obter completo para o editor (ambos os nomes apontam para o mesmo)
    // ------------------------------------------------------------------
    public async Task<DocumentoEditorDto?> ObterParaEditorAsync(int id)
    {
        var doc = await _repository.GetCompletoAsync(id);
        return doc is null ? null : MapToEditorDto(doc);
    }

    public Task<DocumentoEditorDto?> ObterParaEdicaoAsync(int id)
        => ObterParaEditorAsync(id);

    // ------------------------------------------------------------------
    // Criar documento em branco
    // ------------------------------------------------------------------
    public async Task<DocumentoDto> CriarAsync(SalvarDocumentoDto dto)
    {
        var documento = new Documento
        {
            Titulo = dto.Titulo,
            TipoAto = dto.TipoAto,
            ModeloId = dto.ModeloId,
            Status = StatusDocumento.Rascunho
        };

        await _repository.AddAsync(documento);
        return MapToDto(documento);
    }

    // ------------------------------------------------------------------
    // Criar a partir de modelo
    // ------------------------------------------------------------------
    public async Task<DocumentoDto> CriarAPartirDeModeloAsync(int modeloId)
    {
        var modelo = await _modeloRepository.GetByIdAsync(modeloId)
            ?? throw new KeyNotFoundException($"Modelo {modeloId} não encontrado.");

        var documento = new Documento
        {
            Titulo = $"Novo {modelo.TipoAto} — {DateTime.Now:dd/MM/yyyy HH:mm}",
            TipoAto = modelo.TipoAto,
            ModeloId = modelo.Id,
            Status = StatusDocumento.Rascunho,
            DocumentoHtml = modelo.ConteudoTemplate
        };

        await _repository.AddAsync(documento);
        return MapToDto(documento);
    }

    // ------------------------------------------------------------------
    // Salvar (criar ou atualizar)
    // ------------------------------------------------------------------
    public async Task<DocumentoDto> SalvarAsync(SalvarDocumentoDto dto)
    {
        Documento documento;

        if (dto.Id.HasValue)
        {
            documento = await _repository.GetCompletoAsync(dto.Id.Value)
                ?? throw new KeyNotFoundException($"Documento {dto.Id} não encontrado.");

            documento.Titulo = dto.Titulo;
            documento.TipoAto = dto.TipoAto;
            documento.NumeroLivro = dto.NumeroLivro;
            documento.Folha = dto.Folha;
            documento.Termo = dto.Termo;
            documento.DocumentoJson = dto.DocumentoJson;
            documento.DocumentoHtml = dto.DocumentoHtml;

            await _repository.UpdateAsync(documento);
        }
        else
        {
            documento = new Documento
            {
                Titulo = dto.Titulo,
                TipoAto = dto.TipoAto,
                ModeloId = dto.ModeloId,
                NumeroLivro = dto.NumeroLivro,
                Folha = dto.Folha,
                Termo = dto.Termo,
                DocumentoJson = dto.DocumentoJson,
                DocumentoHtml = dto.DocumentoHtml,
                Status = StatusDocumento.Rascunho
            };

            await _repository.AddAsync(documento);
        }

        return MapToDto(documento);
    }

    // ------------------------------------------------------------------
    // Alterar status
    // ------------------------------------------------------------------
    public async Task AlterarStatusAsync(int id, StatusDocumento novoStatus)
    {
        var documento = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Documento {id} não encontrado.");

        var transicoesPermitidas = new Dictionary<StatusDocumento, List<StatusDocumento>>
        {
            [StatusDocumento.Rascunho] = new() { StatusDocumento.EmRevisao, StatusDocumento.Cancelado },
            [StatusDocumento.EmRevisao] = new() { StatusDocumento.Aprovado, StatusDocumento.Rascunho, StatusDocumento.Cancelado },
            [StatusDocumento.Aprovado] = new() { StatusDocumento.Assinado, StatusDocumento.EmRevisao, StatusDocumento.Cancelado },
            [StatusDocumento.Assinado] = new(),
            [StatusDocumento.Cancelado] = new()
        };

        if (!transicoesPermitidas[documento.Status].Contains(novoStatus))
            throw new InvalidOperationException(
                $"Transição de {documento.Status} para {novoStatus} não é permitida.");

        documento.Status = novoStatus;
        await _repository.UpdateAsync(documento);
    }

    // ------------------------------------------------------------------
    // Excluir
    // ------------------------------------------------------------------
    public async Task ExcluirAsync(int id)
    {
        var documento = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Documento {id} não encontrado.");

        if (documento.Status == StatusDocumento.Assinado)
            throw new InvalidOperationException(
                "Documentos assinados não podem ser excluídos.");

        await _repository.DeleteAsync(documento);
    }

    // ------------------------------------------------------------------
    // Gerar PDF
    // ------------------------------------------------------------------
    public async Task<byte[]> GerarPdfAsync(int id)
    {
        var doc = await _repository.GetCompletoAsync(id)
            ?? throw new KeyNotFoundException($"Documento {id} não encontrado.");

        var html = doc.DocumentoHtml ?? string.Empty;
        var titulo = doc.Titulo;
        var cabecalho = $"Livro {doc.NumeroLivro} — Folha {doc.Folha} — Termo {doc.Termo}";

        return await _pdfService.GerarAsync(html, titulo, cabecalho);
    }

    // ------------------------------------------------------------------
    // Mapeamentos
    // ------------------------------------------------------------------
    private static DocumentoDto MapToDto(Documento doc) => new()
    {
        Id = doc.Id,
        Titulo = doc.Titulo,
        TipoAto = doc.TipoAto,
        TipoAtoDescricao = doc.TipoAto.ToString(),
        Status = doc.Status,
        StatusDescricao = doc.Status.ToString(),
        NumeroLivro = doc.NumeroLivro,
        Folha = doc.Folha,
        Termo = doc.Termo,
        CriadoEm = doc.CriadoEm,
        AlteradoEm = doc.AlteradoEm,

        Participantes = doc.Participantes?
            .OrderBy(p => p.Ordem)
            .Select(p => new ParticipanteDto
            {
                Id = p.Id,
                TipoParticipante = p.TipoParticipante,
                TipoDescricao = p.TipoParticipante.ToString(),
                Ordem = p.Ordem,
                PessoaExternaId = p.Snapshot?.PessoaExternaId ?? string.Empty,
                NomeCompleto = p.Snapshot?.NomeCompleto ?? string.Empty,
                Cpf = p.Snapshot?.Cpf
            }).ToList() ?? new(),

        Imoveis = doc.Imoveis?
            .Select(i => new ImovelResumoDto
            {
                ImovelId = i.ImovelId,
                Descricao = i.Imovel?.Descricao ?? string.Empty,
                Matricula = i.Imovel?.Matricula,
                Papel = i.Papel,
                ValorDeclarado = i.ValorDeclarado
            }).ToList() ?? new(),

        Veiculos = doc.Veiculos?
            .Select(v => new VeiculoResumoDto
            {
                VeiculoId = v.VeiculoId,
                Descricao = $"{v.Veiculo?.Marca} {v.Veiculo?.Modelo}".Trim(),
                Placa = v.Veiculo?.Placa,
                Papel = v.Papel,
                ValorDeclarado = v.ValorDeclarado
            }).ToList() ?? new()
    };

    private static DocumentoEditorDto MapToEditorDto(Documento doc) => new()
    {
        Id = doc.Id,
        Titulo = doc.Titulo,
        TipoAto = doc.TipoAto,
        Status = doc.Status,
        NumeroLivro = doc.NumeroLivro,
        Folha = doc.Folha,
        Termo = doc.Termo,
        DocumentoJson = doc.DocumentoJson,
        DocumentoHtml = doc.DocumentoHtml,
        ModeloId = doc.ModeloId,
        ModeloNome = doc.Modelo?.Nome,

        Participantes = doc.Participantes?
            .OrderBy(p => p.Ordem)
            .Select(p => new ParticipanteEditorDto
            {
                Id = p.Id,
                TipoParticipante = p.TipoParticipante,
                Ordem = p.Ordem,
                PessoaExternaId = p.Snapshot?.PessoaExternaId ?? string.Empty,
                NomeCompleto = p.Snapshot?.NomeCompleto ?? string.Empty,
                Cpf = p.Snapshot?.Cpf,
                Rg = p.Snapshot?.Rg,
                OrgaoExpedidor = p.Snapshot?.OrgaoExpedidor,
                Nacionalidade = p.Snapshot?.Nacionalidade,
                EstadoCivil = p.Snapshot?.EstadoCivil,
                Profissao = p.Snapshot?.Profissao,
                Endereco = p.Snapshot?.Endereco,
                Cidade = p.Snapshot?.Cidade,
                Uf = p.Snapshot?.Uf,
                NomeConjuge = p.Snapshot?.NomeConjuge,
                RegimeBens = p.Snapshot?.RegimeBens,
                QualificacaoNotarial = p.Snapshot?.GerarQualificacaoNotarial() ?? string.Empty
            }).ToList() ?? new(),

        Imoveis = doc.Imoveis?
            .Select(i => new ImovelResumoDto
            {
                ImovelId = i.ImovelId,
                Descricao = i.Imovel?.Descricao ?? string.Empty,
                Matricula = i.Imovel?.Matricula,
                Papel = i.Papel,
                ValorDeclarado = i.ValorDeclarado
            }).ToList() ?? new(),

        Veiculos = doc.Veiculos?
            .Select(v => new VeiculoResumoDto
            {
                VeiculoId = v.VeiculoId,
                Descricao = $"{v.Veiculo?.Marca} {v.Veiculo?.Modelo}".Trim(),
                Placa = v.Veiculo?.Placa,
                Papel = v.Papel,
                ValorDeclarado = v.ValorDeclarado
            }).ToList() ?? new()
    };
}