using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class ModeloSnippetConfiguration : IEntityTypeConfiguration<ModeloSnippet>
{
    public void Configure(EntityTypeBuilder<ModeloSnippet> builder)
    {
        builder.ToTable("ModeloSnippets");
        builder.HasKey(ms => ms.Id);

        builder.HasOne(ms => ms.Modelo)
            .WithMany(m => m.Snippets)
            .HasForeignKey(ms => ms.ModeloId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ms => ms.Snippet)
            .WithMany(s => s.Modelos)
            .HasForeignKey(ms => ms.SnippetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(ms => ms.Ordem).HasDefaultValue(0);

        // Garante que um snippet não apareça duplicado no mesmo modelo
        builder.HasIndex(ms => new { ms.ModeloId, ms.SnippetId }).IsUnique();
    }
}