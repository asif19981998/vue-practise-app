using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using StockManagementSystem.Data;
using StockManagementSystem.Repositories;

DefaultTypeMap.MatchNamesWithUnderscores = true;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Create the database if it doesn't exist, then run migrations
var connStr = builder.Configuration.GetConnectionString("DefaultConnection")!;
var connBuilder = new NpgsqlConnectionStringBuilder(connStr);
var dbName = connBuilder.Database!;
connBuilder.Database = "postgres";

using (var conn = new NpgsqlConnection(connBuilder.ConnectionString))
{
    conn.Open();
    var exists = (long)new NpgsqlCommand(
        $"SELECT COUNT(*) FROM pg_database WHERE datname = '{dbName}'", conn).ExecuteScalar()!;
    if (exists == 0)
        new NpgsqlCommand($"CREATE DATABASE \"{dbName}\"", conn).ExecuteNonQuery();
}

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseAuthorization();
app.MapControllers();
app.Run();
