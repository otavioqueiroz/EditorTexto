using EditorTexto.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EditorTexto.Data.Configurations;

public class SnippetConfiguration : IEntityTypeConfiguration<Snippet>
{
    public void Configure(EntityTypeBuilder<Snippet> builder)
    {
        builder.ToTable("Snippets");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Nome)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(s => s.Descricao).HasMaxLength(1000);
        builder.Property(s => s.Tipo).HasConversion<int>();
        builder.Property(s => s.ConteudoTemplate).HasColumnType("TEXT");

        // SchemaFormulario armazena JSON com a definição dos campos
        // que o modal de instanciação do snippet deve exibir.
        builder.Property(s => s.SchemaFormulario).HasColumnType("TEXT");

        builder.Property(s => s.Ativo).HasDefaultValue(true);

        builder.HasIndex(s => s.Tipo);
        builder.HasIndex(s => s.Ativo);
    }
}