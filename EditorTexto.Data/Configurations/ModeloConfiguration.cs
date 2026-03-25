using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class ModeloConfiguration : IEntityTypeConfiguration<Modelo>
{
    public void Configure(EntityTypeBuilder<Modelo> builder)
    {
        builder.ToTable("Modelos");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Nome)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(m => m.Descricao).HasMaxLength(1000);
        builder.Property(m => m.TipoAto).HasConversion<int>();
        builder.Property(m => m.ConteudoTemplate).HasColumnType("TEXT");
        builder.Property(m => m.ConteudoJson).HasColumnType("TEXT");

        builder.Property(m => m.Ativo).HasDefaultValue(true);

        builder.HasMany(m => m.Snippets)
            .WithOne(ms => ms.Modelo)
            .HasForeignKey(ms => ms.ModeloId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => m.TipoAto);
        builder.HasIndex(m => m.Ativo);
    }
}