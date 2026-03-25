using EditorTexto.Core.Entities;
using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Services.DTOs;
using EditorTexto.Services.Interfaces;

namespace EditorTexto.Services.Implementations;

public class VeiculoService : IVeiculoService
{
    private readonly IVeiculoRepository _repository;

    public VeiculoService(IVeiculoRepository repository)
        => _repository = repository;

    public async Task<IEnumerable<VeiculoDto>> ListarAsync()
        => (await _repository.GetAllAsync()).Select(MapToDto);

    public async Task<VeiculoDto?> ObterAsync(int id)
    {
        var veiculo = await _repository.GetByIdAsync(id);
        return veiculo is null ? null : MapToDto(veiculo);
    }

    public async Task<IEnumerable<VeiculoDto>> BuscarAsync(string termo)
        => (await _repository.BuscarAsync(termo)).Select(MapToDto);

    public async Task<VeiculoDto> SalvarAsync(SalvarVeiculoDto dto)
    {
        Veiculo veiculo;

        if (dto.Id.HasValue)
        {
            veiculo = await _repository.GetByIdAsync(dto.Id.Value)
                ?? throw new KeyNotFoundException($"Veículo {dto.Id} não encontrado.");

            MapFromDto(dto, veiculo);
            await _repository.UpdateAsync(veiculo);
        }
        else
        {
            veiculo = new Veiculo();
            MapFromDto(dto, veiculo);
            await _repository.AddAsync(veiculo);
        }

        return MapToDto(veiculo);
    }

    public async Task ExcluirAsync(int id)
    {
        var veiculo = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Veículo {id} não encontrado.");

        await _repository.DeleteAsync(veiculo);
    }

    private static void MapFromDto(SalvarVeiculoDto dto, Veiculo v)
    {
        v.Marca = dto.Marca;
        v.Modelo = dto.Modelo;
        v.AnoFabricacao = dto.AnoFabricacao;
        v.AnoModelo = dto.AnoModelo;
        v.Cor = dto.Cor;
        v.Placa = dto.Placa;
        v.Chassi = dto.Chassi;
        v.Renavam = dto.Renavam;
        v.Combustivel = dto.Combustivel;
        v.NumeroMotor = dto.NumeroMotor;
    }

    private static VeiculoDto MapToDto(Veiculo v) => new()
    {
        Id = v.Id,
        Marca = v.Marca,
        Modelo = v.Modelo,
        AnoFabricacao = v.AnoFabricacao,
        AnoModelo = v.AnoModelo,
        Cor = v.Cor,
        Placa = v.Placa,
        Chassi = v.Chassi,
        Renavam = v.Renavam,
        Combustivel = v.Combustivel,
        NumeroMotor = v.NumeroMotor
    };
}