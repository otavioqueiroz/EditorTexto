using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class DocumentoImovelConfiguration : IEntityTypeConfiguration<DocumentoImovel>
{
    public void Configure(EntityTypeBuilder<DocumentoImovel> builder)
    {
        builder.ToTable("DocumentoImoveis");
        builder.HasKey(di => di.Id);

        builder.Property(di => di.Papel).HasMaxLength(200);
        builder.Property(di => di.ValorDeclarado).HasPrecision(18, 2);
        builder.Property(di => di.SnapshotJson).HasColumnType("TEXT");

        builder.HasOne(di => di.Imovel)
            .WithMany(i => i.Documentos)
            .HasForeignKey(di => di.ImovelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(di => di.ImovelId);
        builder.HasIndex(di => di.DocumentoId);
    }
}