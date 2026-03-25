using EditorTexto.Data.Context;
using EditorTexto.Data.DependencyInjection;
using EditorTexto.Data.Seed;
using EditorTexto.Core.Interfaces.Services;
using EditorTexto.Services.DependencyInjection;
using EditorTexto.Services.Implementations;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------------------------
// Banco de dados
// SQLite para o projeto standalone de demonstração.
// No projeto finalístico, substitua por:
//     options.UseNpgsql(connectionString)
// sem alterar nenhuma outra linha desta seção.
// -------------------------------------------------------------------------
builder.Services.AddDbContext<EditorTextoDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("EditorTexto.Data")
    )
);

// -------------------------------------------------------------------------
// Repositórios (camada Data)
// -------------------------------------------------------------------------
builder.Services.AddEditorTextoRepositories();

// -------------------------------------------------------------------------
// Serviços de domínio (camada Services)
// -------------------------------------------------------------------------
builder.Services.AddEditorTextoServices();

// -------------------------------------------------------------------------
// Fonte de pessoas: implementação DEMO (standalone).
// No projeto finalístico, substitua esta linha por:
//     builder.Services.AddScoped<IPessoaExternaService, SuaImplementacaoReal>();
// -------------------------------------------------------------------------
builder.Services.AddScoped<IPessoaExternaService, PessoaDemoExternaService>();

// -------------------------------------------------------------------------
// MVC
// -------------------------------------------------------------------------
builder.Services.AddControllersWithViews();

// -------------------------------------------------------------------------
// Configuração do pipeline Vite (desenvolvimento)
// Em produção, o Vite já terá compilado os assets para wwwroot/dist.
// -------------------------------------------------------------------------

var app = builder.Build();

// -------------------------------------------------------------------------
// Seed do banco de dados
// -------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<EditorTextoDbContext>();
    await DatabaseSeeder.SeedAsync(context);
}

// -------------------------------------------------------------------------
// Pipeline HTTP
// -------------------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();