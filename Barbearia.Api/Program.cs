using Barbearia.Api.Endpoints;
using Barbearia.Application.Interfaces;
using Barbearia.Application.Services;
using Barbearia.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IAgendamentoRepository, AgendamentoRepository>();
builder.Services.AddScoped<AgendamentoService>();

builder.Services.AddSingleton<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<ClienteService>();

builder.Services.AddSingleton<IBarbeiroRepository, BarbeiroRepository>();
builder.Services.AddScoped<BarbeiroService>();

builder.Services.AddSingleton<IServicoRepository, ServicoRepository>();
builder.Services.AddScoped<ServicoService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapAgendamentoEndpoints();
app.MapClienteEndpoints();
app.MapBarbeiroEndpoints();
app.MapServicoEndpoints();

app.Run();
