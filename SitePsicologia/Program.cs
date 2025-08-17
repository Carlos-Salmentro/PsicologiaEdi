using Microsoft.EntityFrameworkCore;
using SitePsicologia.Repositorio;
using SitePsicologia.Repositorio.Implementacoes;
using SitePsicologia.Repositorio.Interfaces;
using SitePsicologia.Servicos;
using SixLabors.ImageSharp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

//Adicionando conecção MySql como servico
string MySqlConnectionString = builder.Configuration.GetConnectionString("MySqlConnectionString");

builder.Services.AddDbContext<Context>(options =>
options.UseMySql(MySqlConnectionString, ServerVersion.AutoDetect(MySqlConnectionString)));


//registrando as implementações na chamada da interface
builder.Services.AddScoped(typeof(IRepositorioBase<>), typeof(RepositorioBase<>));
builder.Services.AddScoped<IPacienteRepositorio, PacienteRepositorio>();
builder.Services.AddScoped<IConsultaRepositorio, ConsultaRepositorio>();

//registrando UseCases
builder.Services.RegistrarUseCases();

builder.Services.AddControllersWithViews();
builder.Services.AddControllers();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();

}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();


//Teste mapeamento Controllers
app.MapControllers();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home/}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
