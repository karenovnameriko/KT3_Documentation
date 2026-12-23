using Microsoft.AspNetCore.Mvc;
using ProductsService.Models;

namespace ProductsService.Controllers;

/// <summary>
/// Обрабатывает запросы к каталогу товаров.
/// </summary>
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> Products =
    [
        new() { Id = 1, Name = "Laptop", Description = "Ноутбук", Price = 75000, Stock = 10 },
        new() { Id = 2, Name = "Mouse", Description = "Компьютерная мышь", Price = 1500, Stock = 30 },
        new() { Id = 3, Name = "Keyboard", Description = "Клавиатура", Price = 3500, Stock = 20 }
    ];

    /// <summary>
    /// Возвращает список всех товаров.
    /// </summary>
    /// <returns>Список товаров.</returns>
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(Products);

    /// <summary>
    /// Находит товар по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор товара.</param>
    /// <returns>Найденный товар или ответ 404.</returns>
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : Ok(product);
    }

    /// <summary>
    /// Выполняет поиск товаров по названию или описанию.
    /// </summary>
    /// <param name="query">Поисковая строка.</param>
    /// <returns>Список товаров, соответствующих запросу.</returns>
    [HttpGet("search")]
    public ActionResult<IEnumerable<Product>> Search([FromQuery] string query)
    {
        var result = Products
            .Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                     || p.Description.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(result);
    }

    /// <summary>
    /// Добавляет новый товар в каталог.
    /// </summary>
    /// <param name="product">Данные нового товара.</param>
    /// <returns>Созданный товар.</returns>
    [HttpPost]
    public ActionResult<Product> Create(Product product)
    {
        product.Id = Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1;
        Products.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    /// <summary>
    /// Обновляет данные существующего товара.
    /// </summary>
    /// <param name="id">Идентификатор товара.</param>
    /// <param name="updated">Новые данные товара.</param>
    /// <returns>Ответ 204 при успешном обновлении или 404, если товар не найден.</returns>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Product updated)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product is null) return NotFound();

        product.Name = updated.Name;
        product.Description = updated.Description;
        product.Price = updated.Price;
        product.Stock = updated.Stock;

        return NoContent();
    }

    /// <summary>
    /// Удаляет товар из каталога.
    /// </summary>
    /// <param name="id">Идентификатор товара.</param>
    /// <returns>Ответ 204 при удалении или 404, если товар не найден.</returns>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product is null) return NotFound();

        Products.Remove(product);
        return NoContent();
    }
}