using EditorTexto.Core.Entities;
using EditorTexto.Core.Enums;
using EditorTexto.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EditorTexto.Data.Seed;

/// <summary>
/// Popula o banco de dados com dados iniciais para demonstração.
/// Executado automaticamente na inicialização do projeto Web standalone.
/// Inclui pessoas fictícias, modelos de atos e snippets de exemplo.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(EditorTextoDbContext context)
    {
        await context.Database.MigrateAsync();

        await SeedPessoasDemoAsync(context);
        await SeedSnippetsAsync(context);
        await SeedModelosAsync(context);
    }

    private static async Task SeedPessoasDemoAsync(EditorTextoDbContext context)
    {
        if (await context.PessoasDemo.AnyAsync()) return;

        var pessoas = new List<PessoaDemo>
        {
            new() {
                NomeCompleto = "João Carlos da Silva",
                Cpf = "123.456.789-00",
                Rg = "1.234.567",
                OrgaoExpedidor = "SSP/SP",
                DataNascimento = new DateTime(1975, 3, 15),
                Nacionalidade = "Brasileiro",
                EstadoCivil = "Casado",
                Profissao = "Engenheiro Civil",
                Endereco = "Rua das Flores, 123, Jardim Primavera",
                Cidade = "São Paulo",
                Uf = "SP",
                Cep = "01234-567",
                NomeConjuge = "Maria Aparecida da Silva",
                CpfConjuge = "987.654.321-00",
                RegimeBens = "Comunhão Parcial de Bens"
            },
            new() {
                NomeCompleto = "Maria Aparecida da Silva",
                Cpf = "987.654.321-00",
                Rg = "7.654.321",
                OrgaoExpedidor = "SSP/SP",
                DataNascimento = new DateTime(1978, 7, 22),
                Nacionalidade = "Brasileira",
                EstadoCivil = "Casada",
                Profissao = "Professora",
                Endereco = "Rua das Flores, 123, Jardim Primavera",
                Cidade = "São Paulo",
                Uf = "SP",
                Cep = "01234-567",
                NomeConjuge = "João Carlos da Silva",
                CpfConjuge = "123.456.789-00",
                RegimeBens = "Comunhão Parcial de Bens"
            },
            new() {
                NomeCompleto = "Carlos Eduardo Mendes",
                Cpf = "456.789.123-00",
                Rg = "3.456.789",
                OrgaoExpedidor = "SSP/MG",
                DataNascimento = new DateTime(1990, 11, 5),
                Nacionalidade = "Brasileiro",
                EstadoCivil = "Solteiro",
                Profissao = "Advogado",
                Endereco = "Av. Afonso Pena, 456, Centro",
                Cidade = "Belo Horizonte",
                Uf = "MG",
                Cep = "30130-000"
            }
        };

        await context.PessoasDemo.AddRangeAsync(pessoas);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSnippetsAsync(EditorTextoDbContext context)
    {
        if (await context.Snippets.AnyAsync()) return;

        var snippets = new List<Snippet>
        {
            new() {
                Nome = "Dados do Veículo",
                Descricao = "Insere a qualificação completa de um veículo no texto",
                Tipo = TipoSnippet.Veiculo,
                ConteudoTemplate = "veículo {{ Veiculo.Marca }} {{ Veiculo.Modelo }}, " +
                    "ano de fabricação {{ Veiculo.AnoFabricacao }}/{{ Veiculo.AnoModelo }}, " +
                    "cor {{ Veiculo.Cor }}, placas {{ Veiculo.Placa }}, " +
                    "chassi nº {{ Veiculo.Chassi }}, RENAVAM {{ Veiculo.Renavam }}",
                SchemaFormulario = """
                [
                  {"campo":"Marca","label":"Marca","tipo":"text","obrigatorio":true},
                  {"campo":"Modelo","label":"Modelo","tipo":"text","obrigatorio":true},
                  {"campo":"AnoFabricacao","label":"Ano de Fabricação","tipo":"text","obrigatorio":true},
                  {"campo":"AnoModelo","label":"Ano do Modelo","tipo":"text","obrigatorio":true},
                  {"campo":"Cor","label":"Cor","tipo":"text","obrigatorio":true},
                  {"campo":"Placa","label":"Placa","tipo":"text","obrigatorio":true},
                  {"campo":"Chassi","label":"Chassi","tipo":"text","obrigatorio":true},
                  {"campo":"Renavam","label":"RENAVAM","tipo":"text","obrigatorio":true}
                ]
                """
            },
            new() {
                Nome = "Poder para Aquisição de Veículo",
                Descricao = "Cláusula de poder específico para compra de veículo",
                Tipo = TipoSnippet.Poder,
                ConteudoTemplate = "adquirir pelo preço e condições que julgar convenientes " +
                    "o veículo acima descrito, podendo para tanto assinar contrato de compra " +
                    "e venda, recibo, nota fiscal e quaisquer outros documentos necessários " +
                    "junto à concessionária {{ Poder.Concessionaria }}, " +
                    "com prazo de validade até {{ Poder.PrazoValidade }}",
                SchemaFormulario = """
                [
                  {"campo":"Concessionaria","label":"Nome da Concessionária","tipo":"text","obrigatorio":true},
                  {"campo":"PrazoValidade","label":"Prazo de Validade","tipo":"date","obrigatorio":true}
                ]
                """
            },
            new() {
                Nome = "Dados do Imóvel",
                Descricao = "Insere a qualificação completa de um imóvel no texto",
                Tipo = TipoSnippet.Imovel,
                ConteudoTemplate = "imóvel {{ Imovel.Tipo }} situado na {{ Imovel.Logradouro }}, " +
                    "nº {{ Imovel.Numero }}{{ if Imovel.Complemento }}, {{ Imovel.Complemento }}{{ end }}, " +
                    "bairro {{ Imovel.Bairro }}, cidade de {{ Imovel.Cidade }}/{{ Imovel.Uf }}, " +
                    "CEP {{ Imovel.Cep }}, matriculado sob nº {{ Imovel.Matricula }} " +
                    "no {{ Imovel.CartorioRegistro }}",
                SchemaFormulario = """
                [
                  {"campo":"Tipo","label":"Tipo (apartamento, casa, terreno...)","tipo":"text","obrigatorio":true},
                  {"campo":"Logradouro","label":"Logradouro","tipo":"text","obrigatorio":true},
                  {"campo":"Numero","label":"Número","tipo":"text","obrigatorio":true},
                  {"campo":"Complemento","label":"Complemento","tipo":"text","obrigatorio":false},
                  {"campo":"Bairro","label":"Bairro","tipo":"text","obrigatorio":true},
                  {"campo":"Cidade","label":"Cidade","tipo":"text","obrigatorio":true},
                  {"campo":"Uf","label":"UF","tipo":"text","obrigatorio":true},
                  {"campo":"Cep","label":"CEP","tipo":"text","obrigatorio":true},
                  {"campo":"Matricula","label":"Matrícula","tipo":"text","obrigatorio":true},
                  {"campo":"CartorioRegistro","label":"Cartório de Registro","tipo":"text","obrigatorio":true}
                ]
                """
            }
        };

        await context.Snippets.AddRangeAsync(snippets);
        await context.SaveChangesAsync();
    }

    private static async Task SeedModelosAsync(EditorTextoDbContext context)
    {
        if (await context.Modelos.AnyAsync()) return;

        var modelo = new Modelo
        {
            Nome = "Procuração - Aquisição de Veículo",
            Descricao = "Modelo padrão de procuração para compra de veículo automotor",
            TipoAto = TipoAto.Procuracao,
            Ativo = true,
            ConteudoTemplate = """
            SAIBAM todos quantos este público instrumento virem que, 
            no dia {{ Data.Extenso }}, nesta cidade de {{ Cartorio.Cidade }}, 
            Estado de {{ Cartorio.Estado }}, perante mim, {{ Tabeliao.Nome }}, 
            {{ Tabeliao.Cargo }}, compareceu como OUTORGANTE:

            {{ Outorgante.QualificacaoCompleta }}

            E como OUTORGADO(A):

            {{ Outorgado.QualificacaoCompleta }}

            O(A) OUTORGANTE confere ao(à) OUTORGADO(A) os seguintes poderes:

            {{ Poderes }}

            Esta procuração é válida pelo prazo de {{ Validade }}.
            """
        };

        await context.Modelos.AddAsync(modelo);
        await context.SaveChangesAsync();
    }
}