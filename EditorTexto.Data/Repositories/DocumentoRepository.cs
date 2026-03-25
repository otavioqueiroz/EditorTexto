using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EditorTexto.Data.Repositories;

public class DocumentoRepository : RepositoryBase<Documento>, IDocumentoRepository
{
    public DocumentoRepository(EditorTextoDbContext context) : base(context) { }

    /// <summary>
    /// Carrega o documento com todos os relacionamentos necessários
    /// para o editor e para a geração de PDF.
    /// </summary>
    public async Task<Documento?> GetCompletoAsync(int id)
        => await _context.Documentos
            .Include(d => d.Participantes)
                .ThenInclude(p => p.Snapshot)
            .Include(d => d.Imoveis)
                .ThenInclude(i => i.Imovel)
            .Include(d => d.Veiculos)
                .ThenInclude(v => v.Veiculo)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task<IEnumerable<Documento>> GetByStatusAsync(StatusDocumento status)
        => await _context.Documentos
            .Where(d => d.Status == status)
            .OrderByDescending(d => d.CriadoEm)
            .ToListAsync();

    public async Task<IEnumerable<Documento>> GetByTipoAtoAsync(TipoAto tipoAto)
        => await _context.Documentos
            .Where(d => d.TipoAto == tipoAto)
            .OrderByDescending(d => d.CriadoEm)
            .ToListAsync();

    public async Task<IEnumerable<Documento>> BuscarAsync(string termo)
        => await _context.Documentos
            .Where(d => d.Titulo.Contains(termo) ||
                        (d.NumeroLivro != null && d.NumeroLivro.Contains(termo)) ||
                        (d.Termo != null && d.Termo.Contains(termo)))
            .OrderByDescending(d => d.CriadoEm)
            .ToListAsync();
}