# EditorTexto

> Módulo de edição e geração de documentos notariais para .NET 8 MVC.
> Arquitetura limpa, multi-camadas, portável e integrável a qualquer sistema finalístico.

---

## Índice

- [Visão Geral](#visão-geral)
- [Tecnologias](#tecnologias)
- [Pré-requisitos](#pré-requisitos)
- [Estrutura da Solution](#estrutura-da-solution)
- [Configuração e Execução](#configuração-e-execução)
- [Configuração do Frontend](#configuração-do-frontend)
- [Banco de Dados e Migrations](#banco-de-dados-e-migrations)
- [Variáveis de Ambiente](#variáveis-de-ambiente)
- [Arquitetura em Camadas](#arquitetura-em-camadas)
- [Ponto de Extensão Principal](#ponto-de-extensão-principal)
- [Integração ao Sistema Finalístico](#integração-ao-sistema-finalístico)
- [API REST — Referência Rápida](#api-rest--referência-rápida)
- [Geração de PDF](#geração-de-pdf)
- [Motor de Templates](#motor-de-templates)
- [Scripts Disponíveis](#scripts-disponíveis)
- [Banco de Dados e Migrations](#banco-de-dados-e-migrations)
- [Problemas Conhecidos](#problemas-conhecidos)
- [Licença](#licença)

---

## Visão Geral

O **EditorTexto** é um módulo standalone de criação, edição e geração de
documentos notariais construído sobre .NET 8 MVC com frontend Vue 3 + Vite.

Ele foi projetado com dois objetivos simultâneos:

1. Funcionar de forma **completamente independente** como projeto de
   demonstração, com banco SQLite local e cadastro fictício de pessoas.

2. Ser importado como conjunto de **bibliotecas reutilizáveis** em um
   sistema de Tabelionato ou similar, substituindo apenas as implementações
   de infraestrutura sem tocar nas camadas de domínio e negócio.

As camadas `Core`, `Data` e `Services` são agnósticas ao projeto hospedeiro.
A camada `Web` é a única que conhece o ambiente de execução e pode ser
descartada ou substituída por uma Web API, Blazor ou qualquer outra
tecnologia de apresentação sem impacto nas demais.

### Funcionalidades

- Editor de texto rico baseado em TipTap com simulação de página A4
- Sistema de modelos com suporte a variáveis dinâmicas via Scriban
- Sistema de snippets com formulários gerados por schema JSON
- Vinculação de participantes com snapshot imutável dos dados no momento do ato
- Cadastro de imóveis e veículos vinculáveis a atos
- Geração de PDF notarial com margens espelho, cabeçalho e rodapé via QuestPDF
- Autosalvamento a cada 30 segundos
- Ciclo de vida de documentos com transições de status validadas
- Fonte de pessoas plugável: demo local ou integração com sistema externo

---

## Tecnologias

| Camada            | Tecnologia                          | Versão    |
|-------------------|-------------------------------------|-----------|
| Runtime           | .NET                                | 8.0       |
| ORM               | Entity Framework Core               | 8.x       |
| Banco (standalone)| SQLite                              | —         |
| Banco (produção)  | PostgreSQL                          | 15+       |
| Templates         | Scriban                             | 5.x       |
| PDF               | QuestPDF                            | 2024.x    |
| Frontend          | Vue.js                              | 3.4.x     |
| Build frontend    | Vite                                | 5.x       |
| Editor rich text  | TipTap                              | 2.4.x     |

---

## Pré-requisitos

- .NET 8 SDK — https://dotnet.microsoft.com/download/dotnet/8.0
- Node.js 20+ e npm 10+ — https://nodejs.org/
- Visual Studio 2022 17.8+ ou JetBrains Rider 2024+
- (Opcional) DBeaver ou similar para inspecionar o banco SQLite

---

## Estrutura da Solution
EditorTexto.sln │ ├── EditorTexto.Core/ │ ├── Entities/ │ │ ├── BaseEntity.cs │ │ ├── Documento.cs │ │ ├── DocumentoImovel.cs │ │ ├── DocumentoParticipante.cs │ │ ├── DocumentoVeiculo.cs │ │ ├── Imovel.cs │ │ ├── Modelo.cs │ │ ├── ModeloSnippet.cs │ │ ├── PessoaDemo.cs │ │ ├── PessoaSnapshot.cs │ │ ├── Snippet.cs │ │ └── Veiculo.cs │ ├── Enums/ │ │ ├── StatusDocumento.cs │ │ ├── TipoAto.cs │ │ ├── TipoParticipante.cs │ │ └── TipoSnippet.cs │ ├── Interfaces/ │ │ ├── Repositories/ │ │ │ ├── IRepositoryBase.cs │ │ │ ├── IDocumentoRepository.cs │ │ │ ├── IModeloRepository.cs │ │ │ ├── ISnippetRepository.cs │ │ │ ├── IImovelRepository.cs │ │ │ ├── IVeiculoRepository.cs │ │ │ └── IPessoaDemoRepository.cs │ │ └── Services/ │ │ ├── IPdfService.cs │ │ ├── IPessoaExternaService.cs │ │ └── ITemplateRenderService.cs │ └── Models/ │ └── PessoaExternaDto.cs │ ├── EditorTexto.Data/ │ ├── Configurations/ │ │ ├── DocumentoConfiguration.cs │ │ ├── DocumentoImovelConfiguration.cs │ │ ├── DocumentoParticipanteConfiguration.cs │ │ ├── DocumentoVeiculoConfiguration.cs │ │ ├── ImovelConfiguration.cs │ │ ├── ModeloConfiguration.cs │ │ ├── ModeloSnippetConfiguration.cs │ │ ├── PessoaDemoConfiguration.cs │ │ ├── PessoaSnapshotConfiguration.cs │ │ ├── SnippetConfiguration.cs │ │ └── VeiculoConfiguration.cs │ ├── Context/ │ │ └── EditorTextoDbContext.cs │ ├── DependencyInjection/ │ │ └── DataExtensions.cs │ ├── Repositories/ │ │ ├── RepositoryBase.cs │ │ ├── DocumentoRepository.cs │ │ ├── ModeloRepository.cs │ │ ├── SnippetRepository.cs │ │ ├── ImovelRepository.cs │ │ ├── VeiculoRepository.cs │ │ └── PessoaDemoRepository.cs │ └── Seed/ │ └── DatabaseSeeder.cs │ ├── EditorTexto.Services/ │ ├── DTOs/ │ │ ├── DocumentoDto.cs │ │ ├── DocumentoEditorDto.cs │ │ ├── SalvarDocumentoDto.cs │ │ ├── ModeloDto.cs │ │ ├── SnippetDto.cs │ │ ├── ImovelDto.cs │ │ └── VeiculoDto.cs │ ├── Implementations/ │ │ ├── DocumentoService.cs │ │ ├── ModeloService.cs │ │ ├── SnippetService.cs │ │ ├── ImovelService.cs │ │ ├── VeiculoService.cs │ │ ├── PessoaDemoExternaService.cs │ │ ├── TemplateRenderService.cs │ │ └── PdfService.cs │ ├── Interfaces/ │ │ ├── IDocumentoService.cs │ │ ├── IModeloService.cs │ │ ├── ISnippetService.cs │ │ ├── IImovelService.cs │ │ └── IVeiculoService.cs │ └── DependencyInjection/ │ └── ServicesExtensions.cs │ └── EditorTexto.Web/ ├── Controllers/ │ ├── Api/ │ │ ├── ApiDocumentoController.cs │ │ ├── ApiModeloController.cs │ │ ├── ApiSnippetController.cs │ │ ├── ApiImovelController.cs │ │ ├── ApiVeiculoController.cs │ │ └── ApiPessoaController.cs │ ├── DocumentoController.cs │ └── HomeController.cs ├── Views/ │ ├── Documento/ │ │ ├── Index.cshtml │ │ ├── Novo.cshtml │ │ └── Editor.cshtml │ └── Shared/ │ └── _Layout.cshtml ├── ClientApp/ │ ├── src/ │ │ ├── apps/ │ │ │ └── editor/ │ │ │ ├── EditorApp.vue │ │ │ └── components/ │ │ │ ├── MetadadosAto.vue │ │ │ ├── ModalBuscaPessoa.vue │ │ │ ├── ModalSnippet.vue │ │ │ ├── PainelParticipantes.vue │ │ │ └── PainelSnippets.vue │ │ ├── composables/ │ │ │ ├── useDocumentoApi.js │ │ │ ├── usePessoaApi.js │ │ │ └── useSnippetApi.js │ │ ├── entries/ │ │ │ ├── editor.js │ │ │ ├── documentos.js │ │ │ └── main.js │ │ └── styles/ │ │ ├── editor.css │ │ └── main.css │ ├── package.json │ └── vite.config.js ├── appsettings.json ├── appsettings.Development.json └── Program.cs

---

## Configuração e Execução

### 1. Clonar o repositório
git clone https://github.com/seu-usuario/EditorTexto.git cd EditorTexto

### 2. Restaurar dependências .NET
dotnet restore

### 3. Instalar dependências do frontend
cd EditorTexto.Web/ClientApp npm install

### 4. Compilar o frontend (desenvolvimento)
npm run dev

Deixe este processo rodando. O Vite iniciará em modo watch e servirá
os assets via proxy para o .NET.

### 5. Executar o projeto .NET

Em outro terminal, na raiz da solution:
dotnet run --project EditorTexto.Web

Ou simplesmente pressione F5 no Visual Studio. O banco SQLite será
criado automaticamente e o seed será executado na primeira inicialização.

A aplicação estará disponível em https://localhost:7001

---

## Configuração do Frontend

O Vite é configurado em `EditorTexto.Web/ClientApp/vite.config.js`.
Em desenvolvimento, as requisições à API são proxiadas automaticamente
para o servidor .NET. Em produção, o build gera os assets em
`EditorTexto.Web/wwwroot/dist/` e o .NET os serve como arquivos estáticos.

Para builds de produção:
cd EditorTexto.Web/ClientApp npm run build

Os arquivos gerados em `wwwroot/dist/` devem ser incluídos no pacote
de publicação. Verifique se o `.gitignore` não exclui essa pasta
caso o deploy seja feito via repositório.

---

## Banco de Dados e Migrations

### Criar nova migration
dotnet ef migrations add NomeDaMigration \ --project EditorTexto.Data \ --startup-project EditorTexto.Web

### Aplicar migrations pendentes
dotnet ef database update \ --project EditorTexto.Data \ --startup-project EditorTexto.Web

### Reverter última migration
dotnet ef migrations remove \ --project EditorTexto.Data \ --startup-project EditorTexto.Web

### Trocar SQLite por PostgreSQL

1. Remova o pacote SQLite do projeto Data:
dotnet remove EditorTexto.Data package Microsoft.EntityFrameworkCore.Sqlite

2. Adicione o pacote Npgsql:
dotnet add EditorTexto.Data package Npgsql.EntityFrameworkCore.PostgreSQL

3. No `Program.cs` do projeto Web, substitua:
// De: options.UseSqlite(connectionString, b => b.MigrationsAssembly("EditorTexto.Data"));

// Para: options.UseNpgsql(connectionString, b => b.MigrationsAssembly("EditorTexto.Data"));

4. Atualize a connection string em `appsettings.json`:
"ConnectionStrings": { "DefaultConnection": "Host=localhost;Port=5432;Database=editortexto;Username=postgres;Password=suasenha" }

5. Gere novas migrations após a troca de provider.

---

## Variáveis de Ambiente

| Chave                                  | Descrição                              | Padrão (dev)              |
|----------------------------------------|----------------------------------------|---------------------------|
| ConnectionStrings__DefaultConnection   | String de conexão do banco             | Data Source=editortexto.db|
| EditorTexto__NomeCartorio              | Nome do cartório no PDF                | Cartório de Demonstração  |
| EditorTexto__CidadeCartorio            | Cidade para templates e PDF            | São Paulo                 |
| EditorTexto__EstadoCartorio            | UF para templates e PDF                | SP                        |
| EditorTexto__NomeTabeliao              | Nome do tabelião                       | Dr. João da Silva         |
| EditorTexto__CargoTabeliao             | Cargo do tabelião                      | Tabelião de Notas         |

Em produção, prefira definir essas chaves via variáveis de ambiente do
sistema operacional ou secrets manager, nunca em arquivos commitados.

---

## Arquitetura em Camadas

### EditorTexto.Core

Domínio puro. Nenhuma dependência externa. Contém entidades, enums,
interfaces de repositórios e interfaces de serviços. Alterações aqui
representam mudanças no contrato entre todas as demais camadas.

Regra: nenhum pacote NuGet é permitido neste projeto.

### EditorTexto.Data

Infraestrutura de persistência. Implementa repositórios, DbContext e
seed. Toda configuração de mapeamento usa Fluent API em classes
IEntityTypeConfiguration separadas por entidade. Referencia apenas Core.

Regra: nunca referenciado pela camada Services ou Web diretamente
(apenas pelo contêiner de DI no Program.cs).

### EditorTexto.Services

Lógica de negócio e casos de uso. Integra Scriban para templates e
QuestPDF para geração de PDF. Depende exclusivamente das interfaces
do Core, nunca das implementações concretas do Data.

Regra: nunca instancia DbContext diretamente. Tudo via interfaces.

### EditorTexto.Web

Apresentação. Controllers MVC servem as Views Razor. Controllers de API
(prefixo Api) expõem endpoints JSON. O código Vue/JavaScript fica em
ClientApp e é compilado pelo Vite para wwwroot/dist.

Regra: Controllers não contêm regras de negócio. Toda lógica
passa pelos Services via injeção de dependência.

---

## Ponto de Extensão Principal

A interface `IPessoaExternaService` abstrai a fonte de dados de pessoas.
// EditorTexto.Core/Interfaces/Services/IPessoaExternaService.cs

public interface IPessoaExternaService { Task GetByIdAsync(string id); Task> BuscarAsync(string termo); Task GetByCpfAsync(string cpf); }

No projeto standalone, a implementação `PessoaDemoExternaService` lê
do cadastro fictício local. No projeto finalístico, crie sua própria
implementação e registre-a no contêiner de DI:
// Program.cs do projeto hospedeiro builder.Services.AddScoped();

Nenhuma outra camada precisa ser alterada.

---

## Integração ao Sistema Finalístico

Checklist completo para importar o EditorTexto em um sistema existente:

- [ ] Referenciar EditorTexto.Core, EditorTexto.Data e EditorTexto.Services
- [ ] Criar implementação de IPessoaExternaService para o cadastro real
- [ ] Registrar a implementação no contêiner de DI do projeto hospedeiro
- [ ] Configurar string de conexão PostgreSQL no appsettings do hospedeiro
- [ ] Substituir UseSqlite por UseNpgsql no Program.cs
- [ ] Opcionalmente configurar schema dedicado no EditorTextoDbContext
- [ ] Executar migrations do EditorTexto no banco PostgreSQL
- [ ] Incluir rotas do EditorTexto no menu de navegação do hospedeiro
- [ ] Executar npm run build em ClientApp e incluir assets no hospedeiro
- [ ] Verificar configurações de cartório e tabelião no appsettings
- [ ] Remover chamada a DatabaseSeeder.SeedAsync para ambiente limpo
- [ ] Testar geração de PDF em Linux verificando disponibilidade de fontes

---

## API REST — Referência Rápida

Todos os endpoints retornam JSON. Erros retornam { "erro": "mensagem" }.

### Documentos
GET /api/documentos Lista documentos (query: tipoAto, status) GET /api/documentos/{id} Retorna documento resumido GET /api/documentos/{id}/editor Retorna documento completo para o editor GET /api/documentos/buscar?termo={} Busca por título ou número do ato POST /api/documentos Cria novo documento PUT /api/documentos/{id} Atualiza documento existente POST /api/documentos/{id}/status Altera status { "novoStatus": 2 } GET /api/documentos/{id}/pdf Gera e retorna o PDF (application/pdf) POST /api/documentos/a-partir-de-modelo/{modeloId} Cria a partir de modelo

### Pessoas
GET /api/pessoas/buscar?termo={} Busca por nome ou CPF (mín. 2 chars) GET /api/pessoas/{id} Retorna pessoa pelo ID externo

### Snippets
GET /api/snippets Lista snippets (query: tipo) GET /api/snippets/por-modelo/{modeloId} Lista snippets de um modelo POST /api/snippets Cria ou atualiza snippet DELETE /api/snippets/{id} Remove snippet POST /api/snippets/instanciar Instancia snippet com valores do form

### Modelos
GET /api/modelos Lista modelos ativos (query: tipoAto) GET /api/modelos/{id} Retorna modelo com snippets vinculados POST /api/modelos Cria ou atualiza modelo DELETE /api/modelos/{id} Desativa modelo (soft delete) POST /api/modelos/{id}/duplicar Duplica modelo com seus snippets

### Imóveis
GET /api/imoveis Lista imóveis GET /api/imoveis/{id} Retorna imóvel pelo ID GET /api/imoveis/buscar?termo={} Busca por descrição ou matrícula POST /api/imoveis Cria ou atualiza imóvel DELETE /api/imoveis/{id} Remove imóvel

### Veículos
GET /api/veiculos Lista veículos GET /api/veiculos/{id} Retorna veículo pelo ID GET /api/veiculos/buscar?termo={} Busca por placa, marca ou modelo POST /api/veiculos Cria ou atualiza veículo DELETE /api/veiculos/{id} Remove veículo

---

## Geração de PDF

O PDF é gerado pelo QuestPDF com as seguintes características:

- Papel A4 (210 x 297 mm)
- Margens espelho: interna 3 cm (encadernação), externa 2 cm
- Superior 2.5 cm, inferior 2 cm
- Cabeçalho em páginas ímpares com título, livro, folha e termo
- Rodapé em todas as páginas com número da página e total
- Fonte Times New Roman tamanho 12
- Espaçamento entre linhas 1.5

Para ambientes Linux, instale as fontes Microsoft:
sudo apt-get install ttf-mscorefonts-installer

Ou ajuste a fonte em `EditorTexto.Services/Implementations/PdfService.cs`
para uma alternativa disponível como Liberation Serif.

---

## Motor de Templates

Os modelos de documentos usam a sintaxe Scriban. Variáveis disponíveis
no contexto de renderização:

### Dados do cartório e data
{{ Cartorio.Nome }} {{ Cartorio.Cidade }} {{ Cartorio.Estado }} {{ Tabeliao.Nome }} {{ Tabeliao.Cargo }} {{ Data.Hoje }} -> DD/MM/AAAA {{ Data.Extenso }} -> vinte e quatro de março de dois mil e vinte e seis {{ Data.Ano }} {{ Data.Mes }}

### Dados dos participantes
{{ Outorgante.NomeCompleto }} {{ Outorgante.Cpf }} {{ Outorgante.Rg }} {{ Outorgante.Nacionalidade }} {{ Outorgante.EstadoCivil }} {{ Outorgante.Profissao }} {{ Outorgante.Endereco }} {{ Outorgante.Cidade }} {{ Outorgante.Uf }} {{ Outorgante.QualificacaoCompleta }}

{{ Outorgado.NomeCompleto }} {{ Outorgado.QualificacaoCompleta }} {{ …mesmos atributos… }}

### Dados de imóvel e veículo
{{ Imovel.Tipo }} {{ Imovel.Logradouro }} {{ Imovel.Numero }} {{ Imovel.Complemento }} {{ Imovel.Bairro }} {{ Imovel.Cidade }} {{ Imovel.Uf }} {{ Imovel.Cep }} {{ Imovel.Matricula }} {{ Imovel.CartorioRegistro }}

{{ Veiculo.Marca }} {{ Veiculo.Modelo }} {{ Veiculo.AnoFabricacao }} {{ Veiculo.AnoModelo }} {{ Veiculo.Cor }} {{ Veiculo.Placa }} {{ Veiculo.Chassi }} {{ Veiculo.Renavam }}

### Schema de formulário de snippets
[ { "campo": "Placa", "label": "Placa", "tipo": "text", "obrigatorio": true }, { "campo": "Valor", "label": "Valor", "tipo": "number", "obrigatorio": true }, { "campo": "Data", "label": "Data", "tipo": "date", "obrigatorio": false }, { "campo": "Tipo", "label": "Tipo", "tipo": "select", "obrigatorio": true, "opcoes": ["Apartamento", "Casa", "Terreno"] } ]

Tipos de campo disponíveis: text, number, date, select.

---

## Scripts Disponíveis

### .NET
dotnet restore Restaura pacotes NuGet dotnet build Compila a solution dotnet run --project EditorTexto.Web Executa o projeto Web dotnet publish -c Release Publica para produção

### Frontend (dentro de ClientApp/)
npm install Instala dependências npm run dev Modo desenvolvimento com HMR npm run build Build de produção para wwwroot/dist npm run preview Pré-visualiza o build localmente

### Entity Framework
dotnet ef migrations add Nome --project EditorTexto.Data --startup-project EditorTexto.Web dotnet ef database update --project EditorTexto.Data --startup-project EditorTexto.Web dotnet ef migrations remove --project EditorTexto.Data --startup-project EditorTexto.Web

---

## Problemas Conhecidos

**Vite não encontra o servidor .NET**
Verifique se a porta no proxy do vite.config.js corresponde à porta
HTTPS definida em EditorTexto.Web/Properties/launchSettings.json.

**Erro "unable to open database file"**
O arquivo editortexto.db é criado na pasta de execução do projeto Web.
Garanta que o processo tem permissão de escrita nessa pasta.

**Migration falha com "ambiguous migrations assembly"**
Sempre especifique --project e --startup-project explicitamente nos
comandos dotnet ef. Sem esses flags o EF pode se confundir com múltiplos
projetos na solution.

**PDF com fontes incorretas em Linux**
O QuestPDF usa fontes do sistema operacional. Times New Roman pode não
estar disponível em servidores Linux. Instale ttf-mscorefonts-installer
ou substitua a fonte no PdfService.cs por Liberation Serif.

**Assets Vue não carregam em produção**
Confirme que npm run build foi executado antes do publish e que a pasta
wwwroot/dist foi incluída no pacote de publicação.

---

## Licença

Este projeto está licenciado sob a MIT License.

O QuestPDF utiliza licença Community gratuita para projetos
dentro dos limites estabelecidos em https://www.questpdf.com/license/

---

Desenvolvido como módulo portável para sistemas notariais em .NET 8.