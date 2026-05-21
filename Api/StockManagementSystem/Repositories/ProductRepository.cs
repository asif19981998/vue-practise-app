using Dapper;
using Npgsql;
using StockManagementSystem.Models;

namespace StockManagementSystem.Repositories;

public class ProductRepository(IConfiguration config) : IProductRepository
{
    private NpgsqlConnection CreateConnection() =>
        new(config.GetConnectionString("DefaultConnection"));

    public async Task<IEnumerable<ProductResponse>> GetAllAsync()
    {
        using var conn = CreateConnection();
        return await conn.QueryAsync<ProductResponse>("""
            SELECT p.id, p.name, p.category_id, c.name AS category_name,
                   p.price, p.quantity, p.created_at
            FROM products p
            LEFT JOIN categories c ON c.id = p.category_id
            ORDER BY p.id
            """);
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        using var conn = CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<ProductResponse>("""
            SELECT p.id, p.name, p.category_id, c.name AS category_name,
                   p.price, p.quantity, p.created_at
            FROM products p
            LEFT JOIN categories c ON c.id = p.category_id
            WHERE p.id = @Id
            """, new { Id = id });
    }

    public async Task<ProductResponse> CreateAsync(Product product)
    {
        using var conn = CreateConnection();
        var id = await conn.ExecuteScalarAsync<int>("""
            INSERT INTO products (name, category_id, price, quantity, created_at)
            VALUES (@Name, @CategoryId, @Price, @Quantity, NOW())
            RETURNING id
            """, new { product.Name, product.CategoryId, product.Price, product.Quantity });
        return (await GetByIdAsync(id))!;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        using var conn = CreateConnection();
        var rows = await conn.ExecuteAsync("""
            UPDATE products
            SET name = @Name, category_id = @CategoryId, price = @Price, quantity = @Quantity
            WHERE id = @Id
            """, new { product.Name, product.CategoryId, product.Price, product.Quantity, product.Id });
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = CreateConnection();
        var rows = await conn.ExecuteAsync(
            "DELETE FROM products WHERE id = @Id",
            new { Id = id });
        return rows > 0;
    }
}
