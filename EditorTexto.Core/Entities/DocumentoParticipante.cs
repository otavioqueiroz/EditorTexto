using EditorTexto.Core.Enums;

namespace EditorTexto.Core.Entities;

public class DocumentoParticipante : BaseEntity
{
    public int DocumentoId { get; set; }
    public Documento? Documento { get; set; }

    /// <summary>
    /// Chave estrangeira para o snapshot imutável dos dados da pessoa.
    /// </summary>
    public int PessoaSnapshotId { get; set; }

    /// <summary>
    /// Navegação para o snapshot. Nomeada Snapshot para leitura fluente
    /// no código: participante.Snapshot.NomeCompleto
    /// </summary>
    public PessoaSnapshot? Snapshot { get; set; }

    public TipoParticipante TipoParticipante { get; set; }
    public int Ordem { get; set; }
    public string? Observacao { get; set; }
}