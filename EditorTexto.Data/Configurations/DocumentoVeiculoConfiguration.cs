using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class DocumentoVeiculoConfiguration : IEntityTypeConfiguration<DocumentoVeiculo>
{
    public void Configure(EntityTypeBuilder<DocumentoVeiculo> builder)
    {
        builder.ToTable("DocumentoVeiculos");
        builder.HasKey(dv => dv.Id);

        builder.Property(dv => dv.Papel).HasMaxLength(200);
        builder.Property(dv => dv.ValorDeclarado).HasPrecision(18, 2);
        builder.Property(dv => dv.SnapshotJson).HasColumnType("TEXT");

        builder.HasOne(dv => dv.Veiculo)
            .WithMany(v => v.Documentos)
            .HasForeignKey(dv => dv.VeiculoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(dv => dv.VeiculoId);
        builder.HasIndex(dv => dv.DocumentoId);
    }
}