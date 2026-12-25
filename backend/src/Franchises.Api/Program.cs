using Franchises.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
var sqlite = config["Database:Provider"] == "Sqlite";

builder.Services.AddDbContext<AppDbContext>(o =>
{
    if (sqlite) o.UseSqlite(config.GetConnectionString("Sqlite"));
    else o.UseSqlServer(config.GetConnectionString("SqlServer"), s => s.EnableRetryOnFailure());
});
builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(config.GetSection("Cors:Origins").Get<string[]>() ?? [])
    .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();
app.MapApi();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!sqlite && db.Database.GetMigrations().Any()) await db.Database.MigrateAsync();
    else await db.Database.EnsureCreatedAsync();

    if (config.GetValue<bool>("Database:Seed") && !await db.Franchises.AnyAsync())
    {
        db.Add(new Franchise { Name = "Demo Franchise" });
        await db.SaveChangesAsync();
    }
}

app.Run();

public partial class Program;
