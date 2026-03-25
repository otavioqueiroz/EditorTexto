using EditorTexto.Core.Interfaces.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EditorTexto.Services.Implementations;

public class PdfService : IPdfService
{
    public Task<byte[]> GerarAsync(
        string html,
        string titulo,
        string? cabecalho = null)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var pdf = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);

                // Margens espelho: esquerda maior nas páginas ímpares
                page.MarginTop(3, Unit.Centimetre);
                page.MarginBottom(2, Unit.Centimetre);
                page.MarginLeft(3, Unit.Centimetre);
                page.MarginRight(2, Unit.Centimetre);

                page.DefaultTextStyle(x => x
                    .FontFamily("Times New Roman")
                    .FontSize(12)
                    .LineHeight(1.5f));

                // Cabeçalho
                page.Header().Column(col =>
                {
                    col.Item().Text(titulo)
                        .Bold()
                        .FontSize(13)
                        .AlignCenter();

                    if (!string.IsNullOrWhiteSpace(cabecalho))
                    {
                        col.Item().Text(cabecalho)
                            .FontSize(10)
                            .AlignCenter();
                    }

                    col.Item().PaddingTop(6).LineHorizontal(0.5f);
                });

                // Conteúdo
                page.Content().PaddingTop(12).Column(col =>
                {
                    // QuestPDF não renderiza HTML diretamente.
                    // Extraímos o texto puro do HTML para o PDF.
                    // Para renderização HTML completa, substitua
                    // esta implementação por PuppeteerSharp.
                    var textoLimpo = RemoverTagsHtml(html);

                    foreach (var paragrafo in textoLimpo
                        .Split('\n', StringSplitOptions.RemoveEmptyEntries))
                    {
                        col.Item()
                            .PaddingBottom(6)
                            .Text(paragrafo.Trim())
                            .Justify();
                    }
                });

                // Rodapé
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        });

        var bytes = pdf.GeneratePdf();
        return Task.FromResult(bytes);
    }

    private static string RemoverTagsHtml(string html)
    {
        if (string.IsNullOrWhiteSpace(html)) return string.Empty;

        // Substitui tags de parágrafo por quebras de linha
        var texto = System.Text.RegularExpressions.Regex.Replace(
            html, @"<(p|br|div)[^>]*>", "\n",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        // Remove todas as demais tags
        texto = System.Text.RegularExpressions.Regex.Replace(
            texto, @"<[^>]+>", string.Empty);

        // Decodifica entidades HTML básicas
        texto = texto
            .Replace("&", "&")
            .Replace("<", "<")
            .Replace(">", ">")
            .Replace("&nbsp;", " ")
            .Replace("&quot;", "\"");

        return texto.Trim();
    }
}