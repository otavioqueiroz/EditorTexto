using EditorTexto.Core.Interfaces.Services;
using Scriban;
using Scriban.Runtime;

namespace EditorTexto.Services.Implementations;

/// <summary>
/// Motor de renderização de templates Scriban.
/// Recebe um template com variáveis como {{ Outorgante.NomeCompleto }}
/// e um objeto de contexto, retornando o texto final renderizado.
///
/// Usado em dois contextos:
/// 1. Instanciação de snippets: contexto é o dicionário de valores do formulário modal.
/// 2. Renderização de modelos completos: contexto é o DocumentoContexto com todos os dados.
/// </summary>
public class TemplateRenderService : ITemplateRenderService
{
    public async Task<string> RenderizarAsync(string templateStr, object contexto)
    {
        var template = Template.Parse(templateStr);

        if (template.HasErrors)
        {
            var erros = string.Join("; ", template.Messages.Select(m => m.Message));
            throw new InvalidOperationException($"Erro no template Scriban: {erros}");
        }

        var scriptObject = new ScriptObject();

        // Converte o objeto de contexto para ScriptObject do Scriban.
        // Suporta tanto objetos tipados quanto dicionários.
        if (contexto is Dictionary<string, object> dict)
        {
            foreach (var kvp in dict)
                scriptObject.Add(kvp.Key, kvp.Value);
        }
        else
        {
            scriptObject.Import(contexto, renamer: member => member.Name);
        }

        var scriptContext = new TemplateContext();
        scriptContext.PushGlobal(scriptObject);

        return await template.RenderAsync(scriptContext);
    }

    public bool ValidarTemplate(string templateStr, out string? erro)
    {
        erro = null;
        var template = Template.Parse(templateStr);

        if (template.HasErrors)
        {
            erro = string.Join("; ", template.Messages.Select(m => m.Message));
            return false;
        }

        return true;
    }
}