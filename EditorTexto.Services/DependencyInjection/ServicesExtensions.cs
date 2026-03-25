using EditorTexto.Core.Interfaces.Services;
using EditorTexto.Services.Implementations;
using EditorTexto.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace EditorTexto.Services.DependencyInjection;

/// <summary>
/// Extension method para registro de todos os serviços da camada Services.
/// Chamado no Program.cs da camada Web com uma única linha:
///     builder.Services.AddEditorTextoServices();
///
/// O registro de IPessoaExternaService NÃO está aqui porque ele é
/// substituível. O projeto Web standalone registra PessoaDemoExternaService.
/// O projeto finalístico registra sua própria implementação.
/// </summary>
public static class ServicesExtensions
{
    public static IServiceCollection AddEditorTextoServices(
        this IServiceCollection services)
    {
        // Serviços de domínio
        services.AddScoped<IDocumentoService, DocumentoService>();
        services.AddScoped<IModeloService, ModeloService>();
        services.AddScoped<ISnippetService, SnippetService>();
        services.AddScoped<IImovelService, ImovelService>();
        services.AddScoped<IVeiculoService, VeiculoService>();

        // Serviços de infraestrutura
        services.AddScoped<ITemplateRenderService, TemplateRenderService>();
        services.AddScoped<IPdfService, PdfService>();

        return services;
    }
}