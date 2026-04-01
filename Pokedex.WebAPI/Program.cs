using Microsoft.EntityFrameworkCore;
using Pokedex.WebAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PokedexDb")));

var app = builder.Build();

app.MapControllers();

app.Run();