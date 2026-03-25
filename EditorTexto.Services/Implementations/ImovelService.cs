using EditorTexto.Core.Entities;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;

namespace EditorTexto.Services.Implementations;

public class ImovelService : IImovelService
{
    private readonly IImovelRepository _repository;

    public ImovelService(IImovelRepository repository)
        => _repository = repository;

    public async Task<IEnumerable<ImovelDto>> ListarAsync()
        => (await _repository.GetAllAsync()).Select(MapToDto);

    public async Task<ImovelDto?> ObterAsync(int id)
    {
        var imovel = await _repository.GetByIdAsync(id);
        return imovel is null ? null : MapToDto(imovel);
    }

    public async Task<IEnumerable<ImovelDto>> BuscarAsync(string termo)
        => (await _repository.BuscarAsync(termo)).Select(MapToDto);

    public async Task<ImovelDto> SalvarAsync(SalvarImovelDto dto)
    {
        Imovel imovel;

        if (dto.Id.HasValue)
        {
            imovel = await _repository.GetByIdAsync(dto.Id.Value)
                ?? throw new KeyNotFoundException($"Imóvel {dto.Id} não encontrado.");

            MapFromDto(dto, imovel);
            await _repository.UpdateAsync(imovel);
        }
        else
        {
            imovel = new Imovel();
            MapFromDto(dto, imovel);
            await _repository.AddAsync(imovel);
        }

        return MapToDto(imovel);
    }

    public async Task ExcluirAsync(int id)
    {
        var imovel = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Imóvel {id} não encontrado.");

        await _repository.DeleteAsync(imovel);
    }

    private static void MapFromDto(SalvarImovelDto dto, Imovel imovel)
    {
        imovel.Descricao = dto.Descricao;
        imovel.Matricula = dto.Matricula;
        imovel.CartorioRegistro = dto.CartorioRegistro;
        imovel.Logradouro = dto.Logradouro;
        imovel.Numero = dto.Numero;
        imovel.Complemento = dto.Complemento;
        imovel.Bairro = dto.Bairro;
        imovel.Cidade = dto.Cidade;
        imovel.Uf = dto.Uf;
        imovel.Cep = dto.Cep;
        imovel.AreaTotal = dto.AreaTotal;
        imovel.AreaConstruida = dto.AreaConstruida;
        imovel.InscricaoMunicipal = dto.InscricaoMunicipal;
        imovel.DadosExtras = dto.DadosExtras;
    }

    private static ImovelDto MapToDto(Imovel i) => new()
    {
        Id = i.Id,
        Descricao = i.Descricao,
        Matricula = i.Matricula,
        CartorioRegistro = i.CartorioRegistro,
        Logradouro = i.Logradouro,
        Numero = i.Numero,
        Complemento = i.Complemento,
        Bairro = i.Bairro,
        Cidade = i.Cidade,
        Uf = i.Uf,
        Cep = i.Cep,
        AreaTotal = i.AreaTotal,
        AreaConstruida = i.AreaConstruida,
        InscricaoMunicipal = i.InscricaoMunicipal,
        DadosExtras = i.DadosExtras
    };
}