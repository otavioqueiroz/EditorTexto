using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class VeiculoConfiguration : IEntityTypeConfiguration<Veiculo>
{
    public void Configure(EntityTypeBuilder<Veiculo> builder)
    {
        builder.ToTable("Veiculos");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Marca).IsRequired().HasMaxLength(100);
        builder.Property(v => v.Modelo).IsRequired().HasMaxLength(100);
        builder.Property(v => v.AnoFabricacao).HasMaxLength(4);
        builder.Property(v => v.AnoModelo).HasMaxLength(4);
        builder.Property(v => v.Cor).HasMaxLength(50);
        builder.Property(v => v.Placa).HasMaxLength(10);
        builder.Property(v => v.Chassi).HasMaxLength(50);
        builder.Property(v => v.Renavam).HasMaxLength(20);
        builder.Property(v => v.Combustivel).HasMaxLength(50);
        builder.Property(v => v.NumeroMotor).HasMaxLength(50);

        builder.HasIndex(v => v.Placa);
        builder.HasIndex(v => v.Chassi);
        builder.HasIndex(v => v.Renavam);
    }
}