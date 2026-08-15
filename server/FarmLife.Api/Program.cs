using FarmLife.Api.Data;
using FarmLife.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<IFarmService, FarmService>();

builder.Services.AddDbContext<GameDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("GameDatabase"));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("UnityClient", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Dev local: tạm tắt HTTPS redirect để Unity gọi API dễ hơn.
// app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("UnityClient");

app.UseAuthorization();

app.MapControllers();

app.Run();
