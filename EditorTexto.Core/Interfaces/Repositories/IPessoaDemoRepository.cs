using EditorTexto.Core.Entities;

namespace EditorTexto.Core.Interfaces.Repositories;

/// <summary>
/// Repositório exclusivo do projeto standalone.
/// No projeto finalístico, este repositório não é registrado no DI.
/// A fonte de pessoas é resolvida via IPessoaExternaService.
/// </summary>
public interface IPessoaDemoRepository : IRepositoryBase<PessoaDemo>
{
    Task<IEnumerable<PessoaDemo>> BuscarAsync(string termo);
    Task<PessoaDemo?> GetByCpfAsync(string cpf);
}