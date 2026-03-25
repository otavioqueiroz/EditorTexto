using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class PessoaSnapshotConfiguration : IEntityTypeConfiguration<PessoaSnapshot>
{
    public void Configure(EntityTypeBuilder<PessoaSnapshot> builder)
    {
        builder.ToTable("PessoaSnapshots");
        builder.HasKey(ps => ps.Id);

        builder.Property(ps => ps.PessoaExternaId).IsRequired().HasMaxLength(100);
        builder.Property(ps => ps.NomeCompleto).IsRequired().HasMaxLength(300);
        builder.Property(ps => ps.Cpf).HasMaxLength(20);
        builder.Property(ps => ps.Rg).HasMaxLength(30);
        builder.Property(ps => ps.OrgaoExpedidor).HasMaxLength(50);
        builder.Property(ps => ps.Nacionalidade).HasMaxLength(100);
        builder.Property(ps => ps.EstadoCivil).HasMaxLength(50);
        builder.Property(ps => ps.Profissao).HasMaxLength(200);
        builder.Property(ps => ps.Endereco).HasMaxLength(500);
        builder.Property(ps => ps.Cidade).HasMaxLength(200);
        builder.Property(ps => ps.Uf).HasMaxLength(2);
        builder.Property(ps => ps.Cep).HasMaxLength(10);
        builder.Property(ps => ps.NomeConjuge).HasMaxLength(300);
        builder.Property(ps => ps.CpfConjuge).HasMaxLength(20);
        builder.Property(ps => ps.RegimeBens).HasMaxLength(100);

        builder.HasIndex(ps => ps.PessoaExternaId);
        builder.HasIndex(ps => ps.Cpf);
    }
}