using EditorTexto.Core.Entities;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Core.Interfaces.Services;
using EditorTexto.Core.Models;

namespace EditorTexto.Services.Implementations;

/// <summary>
/// Implementação de IPessoaExternaService para o projeto standalone.
/// Usa o repositório PessoaDemo local como fonte de dados fictícios.
///
/// No projeto finalístico, esta classe é substituída por uma implementação
/// que acessa o cadastro real do Tabelionato. A troca é feita apenas no
/// registro de dependências (Program.cs), sem alterar nenhuma outra camada.
/// </summary>
public class PessoaDemoExternaService : IPessoaExternaService
{
    private readonly IPessoaDemoRepository _pessoaDemoRepository;

    public PessoaDemoExternaService(IPessoaDemoRepository pessoaDemoRepository)
        => _pessoaDemoRepository = pessoaDemoRepository;

    public async Task<PessoaExternaDto?> GetByIdAsync(string id)
    {
        if (!int.TryParse(id, out var intId)) return null;

        var pessoa = await _pessoaDemoRepository.GetByIdAsync(intId);
        return pessoa is null ? null : MapToDto(pessoa);
    }

    public async Task<IEnumerable<PessoaExternaDto>> BuscarAsync(string termo)
    {
        var pessoas = await _pessoaDemoRepository.BuscarAsync(termo);
        return pessoas.Select(MapToDto);
    }

    public async Task<PessoaExternaDto?> GetByCpfAsync(string cpf)
    {
        var pessoa = await _pessoaDemoRepository.GetByCpfAsync(cpf);
        return pessoa is null ? null : MapToDto(pessoa);
    }

    private static PessoaExternaDto MapToDto(PessoaDemo p) => new()
    {
        Id = p.Id.ToString(),
        NomeCompleto = p.NomeCompleto,
        Cpf = p.Cpf,
        Rg = p.Rg,
        OrgaoExpedidor = p.OrgaoExpedidor,
        DataNascimento = p.DataNascimento,
        Nacionalidade = p.Nacionalidade,
        EstadoCivil = p.EstadoCivil,
        Profissao = p.Profissao,
        Endereco = p.Endereco,
        Cidade = p.Cidade,
        Uf = p.Uf,
        Cep = p.Cep,
        NomeConjuge = p.NomeConjuge,
        CpfConjuge = p.CpfConjuge,
        RegimeBens = p.RegimeBens
    };
}