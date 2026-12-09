using Microsoft.EntityFrameworkCore;
using Reunioes.Contextos;
using Reunioes.Negocio;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<SalaService>();
builder.Services.AddScoped<ReservaService>();

var connectionString = builder.Configuration.GetConnectionString("Conexao")
    ?? "Data Source=reunioes.db";

builder.Services.AddDbContext<ReunioesDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var contexto = scope.ServiceProvider.GetRequiredService<ReunioesDbContext>();
    contexto.Database.EnsureCreated();
}

app.Run();
