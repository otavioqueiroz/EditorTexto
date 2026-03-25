using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class DocumentoParticipanteConfiguration
    : IEntityTypeConfiguration<DocumentoParticipante>
{
    public void Configure(EntityTypeBuilder<DocumentoParticipante> builder)
    {
        builder.ToTable("DocumentoParticipantes");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.TipoParticipante)
               .IsRequired()
               .HasConversion<string>();

        builder.Property(p => p.Ordem)
               .IsRequired()
               .HasDefaultValue(1);

        builder.Property(p => p.Observacao)
               .HasMaxLength(500);

        // Relacionamento com Documento
        builder.HasOne(p => p.Documento)
               .WithMany(d => d.Participantes)
               .HasForeignKey(p => p.DocumentoId)
               .OnDelete(DeleteBehavior.Cascade);

        // Relacionamento com PessoaSnapshot
        // Nomeado Snapshot na entidade para leitura fluente
        builder.HasOne(p => p.Snapshot)
               .WithMany()
               .HasForeignKey(p => p.PessoaSnapshotId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}