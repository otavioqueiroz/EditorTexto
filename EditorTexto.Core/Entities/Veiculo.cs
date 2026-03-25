namespace EditorTexto.Core.Entities;

/// <summary>
/// Cadastro de veículos referenciados em procurações e outros atos.
/// Os campos seguem o padrão do DETRAN para facilitar integração futura.
/// </summary>
public class Veiculo : BaseEntity
{
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string? AnoFabricacao { get; set; }
    public string? AnoModelo { get; set; }
    public string? Cor { get; set; }
    public string? Placa { get; set; }
    public string? Chassi { get; set; }
    public string? Renavam { get; set; }
    public string? Combustivel { get; set; }
    public string? NumeroMotor { get; set; }

    public ICollection<DocumentoVeiculo> Documentos { get; set; } = new List<DocumentoVeiculo>();
}