using EditorTexto.Core.Models;

namespace EditorTexto.Core.Interfaces.Services;

/// <summary>
/// PONTO DE EXTENSÃO PRINCIPAL DA ARQUITETURA.
///
/// Esta interface é o contrato que permite ao EditorTexto ser agnóstico
/// em relação à fonte de dados de pessoas.
///
/// Implementações previstas:
/// - PessoaDemoExternaService (EditorTexto.Services): usa PessoaDemo local,
///   para o projeto standalone de demonstração.
/// - TabelionatoPessoaService (projeto finalístico): usa o cadastro real
///   do Tabelionato, acessando diretamente o DbContext compartilhado.
///
/// A camada Services nunca sabe qual implementação está em uso.
/// A escolha é feita exclusivamente na injeção de dependência (Program.cs).
/// </summary>
public interface IPessoaExternaService
{
    Task<PessoaExternaDto?> GetByIdAsync(string id);
    Task<IEnumerable<PessoaExternaDto>> BuscarAsync(string termo);
    Task<PessoaExternaDto?> GetByCpfAsync(string cpf);
}