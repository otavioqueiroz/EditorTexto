using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class DocumentoConfiguration : IEntityTypeConfiguration<Documento>
{
    public void Configure(EntityTypeBuilder<Documento> builder)
    {
        builder.ToTable("Documentos");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Titulo)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(d => d.TipoAto)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(d => d.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(StatusDocumento.Rascunho);

        builder.Property(d => d.NumeroLivro).HasMaxLength(50);
        builder.Property(d => d.Folha).HasMaxLength(50);
        builder.Property(d => d.Termo).HasMaxLength(50);

        // Conteúdo do editor: sem limite de tamanho (TEXT no SQLite, TEXT/JSONB no PostgreSQL)
        builder.Property(d => d.DocumentoJson).HasColumnType("TEXT");
        builder.Property(d => d.DocumentoHtml).HasColumnType("TEXT");

        // Relacionamento com Modelo (opcional: documento pode existir sem modelo)
        builder.HasOne(d => d.Modelo)
            .WithMany(m => m.Documentos)
            .HasForeignKey(d => d.ModeloId)
            .OnDelete(DeleteBehavior.SetNull);

        // Relacionamentos com participantes, imóveis e veículos
        builder.HasMany(d => d.Participantes)
            .WithOne(p => p.Documento)
            .HasForeignKey(p => p.DocumentoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Imoveis)
            .WithOne(i => i.Documento)
            .HasForeignKey(i => i.DocumentoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Veiculos)
            .WithOne(v => v.Documento)
            .HasForeignKey(v => v.DocumentoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índices para buscas comuns
        builder.HasIndex(d => d.TipoAto);
        builder.HasIndex(d => d.Status);
        builder.HasIndex(d => d.CriadoEm);
        builder.HasIndex(d => new { d.NumeroLivro, d.Folha, d.Termo });
    }
}