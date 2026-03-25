using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace EditorTexto.Data.Context;

/// <summary>
/// DbContext principal do módulo EditorTexto.
///
/// No projeto standalone, configurado com SQLite via Program.cs.
/// No projeto finalístico, substituído por PostgreSQL. A troca é feita
/// exclusivamente na injeção de dependência, sem alterar este arquivo.
///
/// As configurações de mapeamento ficam em classes separadas (IEntityTypeConfiguration)
/// para manter este arquivo enxuto e de fácil leitura.
/// </summary>
public class EditorTextoDbContext : DbContext
{
    public EditorTextoDbContext(DbContextOptions<EditorTextoDbContext> options)
        : base(options) { }

    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<Modelo> Modelos => Set<Modelo>();
    public DbSet<Snippet> Snippets => Set<Snippet>();
    public DbSet<ModeloSnippet> ModeloSnippets => Set<ModeloSnippet>();
    public DbSet<DocumentoParticipante> DocumentoParticipantes => Set<DocumentoParticipante>();
    public DbSet<PessoaSnapshot> PessoaSnapshots => Set<PessoaSnapshot>();
    public DbSet<Imovel> Imoveis => Set<Imovel>();
    public DbSet<DocumentoImovel> DocumentoImoveis => Set<DocumentoImovel>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<DocumentoVeiculo> DocumentoVeiculos => Set<DocumentoVeiculo>();
    public DbSet<PessoaDemo> PessoasDemo => Set<PessoaDemo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas as configurações do assembly automaticamente.
        // Cada entidade tem sua própria classe de configuração na pasta Configurations/.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EditorTextoDbContext).Assembly);
    }

    /// <summary>
    /// Intercepta o SaveChanges para preencher automaticamente os campos
    /// de auditoria CriadoEm e AlteradoEm em todas as entidades.
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var agora = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CriadoEm = agora;
                    break;
                case EntityState.Modified:
                    entry.Entity.AlteradoEm = agora;
                    // Garante que CriadoEm nunca seja sobrescrito em updates.
                    entry.Property(e => e.CriadoEm).IsModified = false;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}