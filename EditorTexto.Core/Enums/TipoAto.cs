namespace EditorTexto.Core.Enums;

/// <summary>
/// Tipos de atos notariais suportados pelo sistema.
/// Novos tipos podem ser adicionados sem quebrar o restante da arquitetura.
/// </summary>
public enum TipoAto
{
    Procuracao = 1,
    EscrituraPublica = 2,
    Testamento = 3,
    AtaNotarial = 4,
    Reconhecimento = 5,
    Autenticacao = 6,
    Outro = 99
}