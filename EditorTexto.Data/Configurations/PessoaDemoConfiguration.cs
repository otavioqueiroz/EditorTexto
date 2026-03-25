using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class PessoaDemoConfiguration : IEntityTypeConfiguration<PessoaDemo>
{
    public void Configure(EntityTypeBuilder<PessoaDemo> builder)
    {
        builder.ToTable("PessoasDemo");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.NomeCompleto).IsRequired().HasMaxLength(300);
        builder.Property(p => p.Cpf).HasMaxLength(20);
        builder.Property(p => p.Rg).HasMaxLength(30);
        builder.Property(p => p.OrgaoExpedidor).HasMaxLength(50);
        builder.Property(p => p.Nacionalidade).HasMaxLength(100);
        builder.Property(p => p.EstadoCivil).HasMaxLength(50);
        builder.Property(p => p.Profissao).HasMaxLength(200);
        builder.Property(p => p.Endereco).HasMaxLength(500);
        builder.Property(p => p.Cidade).HasMaxLength(200);
        builder.Property(p => p.Uf).HasMaxLength(2);
        builder.Property(p => p.Cep).HasMaxLength(10);
        builder.Property(p => p.NomeConjuge).HasMaxLength(300);
        builder.Property(p => p.CpfConjuge).HasMaxLength(20);
        builder.Property(p => p.RegimeBens).HasMaxLength(100);

        builder.HasIndex(p => p.Cpf).IsUnique();
        builder.HasIndex(p => p.NomeCompleto);
    }
}