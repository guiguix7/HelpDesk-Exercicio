using HelpDeskMvc.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Chamados.Any())
    {
        db.Chamados.AddRange(
            new HelpDeskMvc.Models.Chamado
            {
                Titulo = "Sistema normal",
                Descricao = "O sistema está respondendo corretamente com status 200.",
                StatusCode = 200,
                Status = "Aberto",
                DataAbertura = DateTime.Now,
                Detalhes = "Monitoramento inicial realizado com sucesso."
            },
            new HelpDeskMvc.Models.Chamado
            {
                Titulo = "Sistema lento",
                Descricao = "O sistema está apresentando lentidão no carregamento das páginas.",
                StatusCode = 500,
                Status = "Em análise",
                DataAbertura = DateTime.Now.AddHours(-2),
                Detalhes = "Verificar consumo de memória e tempo de resposta."
            }
        );

        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
