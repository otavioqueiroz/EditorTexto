namespace EditorTexto.Services.DTOs;

public class VeiculoDto
{
    public int Id { get; set; }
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
    public string Descricao => $"{Marca} {Modelo} - {Placa}";
}

public class SalvarVeiculoDto
{
    public int? Id { get; set; }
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
}