using Microsoft.EntityFrameworkCore;
using PruebaAngular_Net.Model;

var builder = WebApplication.CreateBuilder(args);

// Asegura cargar config
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

var cs = builder.Configuration.GetConnectionString("connectionDB")
      ?? builder.Configuration["ConnectionStrings:connectionDB"];

if (string.IsNullOrWhiteSpace(cs))
{
    Console.WriteLine(builder.Configuration.GetDebugView()); 
    throw new InvalidOperationException("Falta connectionDB en appsettings.*");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("NuevaPolitica", app =>
    {
        app.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<DBContext>(o => o.UseSqlServer(cs));

var app = builder.Build();

using (var s = app.Services.CreateScope())
{
    var db = s.ServiceProvider.GetRequiredService<DBContext>();
    Console.WriteLine($"DB={db.Database.GetDbConnection().Database} on {db.Database.GetDbConnection().DataSource}");
    db.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1"); c.RoutePrefix = ""; });
app.UseCors("AllowSpecificOrigin");
app.MapControllers();
app.Run("https://localhost:5051");
