using EditorTexto.Core.Interfaces.Repositories;
using EditorTexto.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace EditorTexto.Data.DependencyInjection;

public static class DataExtensions
{
    public static IServiceCollection AddEditorTextoRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<IDocumentoRepository, DocumentoRepository>();
        services.AddScoped<IModeloRepository, ModeloRepository>();
        services.AddScoped<ISnippetRepository, SnippetRepository>();
        services.AddScoped<IImovelRepository, ImovelRepository>();
        services.AddScoped<IVeiculoRepository, VeiculoRepository>();
        services.AddScoped<IPessoaDemoRepository, PessoaDemoRepository>();
        return services;
    }
}