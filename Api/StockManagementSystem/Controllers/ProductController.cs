using Microsoft.AspNetCore.Mvc;
using StockManagementSystem.Models;
using StockManagementSystem.Repositories;

namespace StockManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(ICategoryRepository categoryRepo, IProductRepository productRepo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await productRepo.GetAllAsync();
        return Ok(response);
    } 

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await productRepo.GetByIdAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        var category = await categoryRepo.GetByIdAsync(product.CategoryId);
        if (category is null)
            return BadRequest(new { error = $"Category {product.CategoryId} not found." });

        var created = await productRepo.CreateAsync(product);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Product product)
    {
        var category = await categoryRepo.GetByIdAsync(product.CategoryId);
        if (category is null)
            return BadRequest(new { error = $"Category {product.CategoryId} not found." });

        product.Id = id;
        return await productRepo.UpdateAsync(product) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await productRepo.DeleteAsync(id) ? NoContent() : NotFound();
}
