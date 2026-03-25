namespace EditorTexto.Core.Enums;

/// <summary>
/// Papel que uma pessoa desempenha dentro de um ato notarial.
/// Um mesmo ato pode ter múltiplos participantes com papéis distintos.
/// </summary>
public enum TipoParticipante
{
    Outorgante = 1,
    Outorgado = 2,
    Vendedor = 3,
    Comprador = 4,
    Testador = 5,
    Beneficiario = 6,
    Testemunha = 7,
    Interveniente = 8,
    Outro = 99
}