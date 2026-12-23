namespace ProductsService.Models;

/// <summary>
/// Представляет товар в каталоге.
/// </summary>
public class Product
{
    /// <summary>
    /// Получает или задаёт идентификатор товара.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Получает или задаёт название товара.
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Получает или задаёт описание товара.
    /// </summary>
    public string Description { get; set; } = "";

    /// <summary>
    /// Получает или задаёт цену товара.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Получает или задаёт количество товара на складе.
    /// </summary>
    public int Stock { get; set; }
}