using Microsoft.EntityFrameworkCore;
using TarefasAPI.Data;
using TarefasAPI.Repositories;
using TarefasAPI.Serices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers(); // Ter controladores separados 

string? stringDeConexao = builder.Configuration.GetConnectionString("StringConexaoPostgres");

if (stringDeConexao is null)
{
    throw new Exception("A string de conexao nao foi definida no AppSettings");
}

builder.Services.AddDbContext<TarefasApiContext>(opt => opt.UseNpgsql(stringDeConexao));


//Adicao dos repositorios para ID
builder.Services.AddScoped<CategoriaRepository>();

//Adicao dos services para ID
builder.Services.AddScoped<CategoriaService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Isso me obriga a usar sempre Https
app.UseHttpsRedirection();

//Vou usar a Map pra gerenciar as rotas
app.MapControllers();

//run pra testar minha aplicacao web e aparecer o link
app.Run();

