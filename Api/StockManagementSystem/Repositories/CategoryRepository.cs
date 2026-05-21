using Dapper;
using Npgsql;
using StockManagementSystem.Models;

namespace StockManagementSystem.Repositories;

public class CategoryRepository(IConfiguration config) : ICategoryRepository
{
    private NpgsqlConnection CreateConnection() =>
        new(config.GetConnectionString("DefaultConnection"));

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<Category>(
            "SELECT id, name, created_at FROM categories ORDER BY id");
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        using var conn = CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<Category>(
            "SELECT id, name, created_at FROM categories WHERE id = @Id",
            new { Id = id });
    }

    public async Task<Category> CreateAsync(Category category)
    {
        using var conn = CreateConnection();
        var id = await conn.ExecuteScalarAsync<int>(
            "INSERT INTO categories (name, created_at) VALUES (@Name, NOW()) RETURNING id",
            new { category.Name });
        return (await GetByIdAsync(id))!;
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        using var conn = CreateConnection();
        var rows = await conn.ExecuteAsync(
            "UPDATE categories SET name = @Name WHERE id = @Id",
            new { category.Name, category.Id });
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = CreateConnection();
        var rows = await conn.ExecuteAsync(
            "DELETE FROM categories WHERE id = @Id",
            new { Id = id });
        return rows > 0;
    }
}
