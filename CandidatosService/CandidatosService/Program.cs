using CandidatosService.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Registramos el DbContext usando la cadena "CandidatosDb"
builder.Services.AddDbContext<CandidatosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CandidatosDb")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();