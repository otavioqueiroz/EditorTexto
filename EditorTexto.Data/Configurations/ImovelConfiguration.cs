using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class ImovelConfiguration : IEntityTypeConfiguration<Imovel>
{
    public void Configure(EntityTypeBuilder<Imovel> builder)
    {
        builder.ToTable("Imoveis");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.Descricao).IsRequired().HasMaxLength(500);
        builder.Property(i => i.Matricula).HasMaxLength(100);
        builder.Property(i => i.CartorioRegistro).HasMaxLength(300);
        builder.Property(i => i.Logradouro).HasMaxLength(300);
        builder.Property(i => i.Numero).HasMaxLength(20);
        builder.Property(i => i.Complemento).HasMaxLength(200);
        builder.Property(i => i.Bairro).HasMaxLength(200);
        builder.Property(i => i.Cidade).HasMaxLength(200);
        builder.Property(i => i.Uf).HasMaxLength(2);
        builder.Property(i => i.Cep).HasMaxLength(10);
        builder.Property(i => i.AreaTotal).HasMaxLength(50);
        builder.Property(i => i.AreaConstruida).HasMaxLength(50);
        builder.Property(i => i.InscricaoMunicipal).HasMaxLength(100);
        builder.Property(i => i.InscricaoEstadual).HasMaxLength(100);
        builder.Property(i => i.DadosExtras).HasColumnType("TEXT");

        builder.HasIndex(i => i.Matricula);
        builder.HasIndex(i => i.Cidade);
    }
}