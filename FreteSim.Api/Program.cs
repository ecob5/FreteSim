using FreteSim.Api;
using FreteSim.Api.Data;
using FreteSim.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var conexao = builder.Configuration.GetConnectionString("FreteSim")
    ?? throw new InvalidOperationException("Configure ConnectionStrings:FreteSim antes de iniciar a API.");

builder.Services.AddControllers();
builder.Services.AddProblemDetails(opcoes => opcoes.CustomizeProblemDetails = ErrosApi.Personalizar);
builder.Services.AddScoped<CalculadoraFrete>();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<FreteSimContext>(opcoes => opcoes.UseSqlServer(conexao));

var app = builder.Build();

app.UseExceptionHandler(erro => erro.Run(ErrosApi.TratarExcecao));
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.Run();
