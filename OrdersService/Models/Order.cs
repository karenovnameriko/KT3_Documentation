namespace OrdersService.Models;

/// <summary>
/// Представляет заказ пользователя.
/// </summary>
public class Order
{
    /// <summary>
    /// Получает или задаёт идентификатор заказа.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Получает или задаёт идентификатор пользователя, оформившего заказ.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// Получает или задаёт список товаров в заказе.
    /// </summary>
    public List<OrderItem> Items { get; set; } = [];

    /// <summary>
    /// Получает или задаёт общую стоимость заказа.
    /// </summary>
    public decimal TotalPrice { get; set; }

    /// <summary>
    /// Получает или задаёт статус заказа.
    /// </summary>
    public string Status { get; set; } = "Created";
}

/// <summary>
/// Представляет отдельную позицию заказа.
/// </summary>
public class OrderItem
{
    /// <summary>
    /// Получает или задаёт идентификатор товара.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Получает или задаёт количество товара.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Получает или задаёт цену одной единицы товара.
    /// </summary>
    public decimal UnitPrice { get; set; }
}

/// <summary>
/// Содержит данные для создания заказа.
/// </summary>
/// <param name="UserId">Идентификатор пользователя.</param>
/// <param name="Items">Список товаров заказа.</param>
public record CreateOrderRequest(int UserId, List<CreateOrderItem> Items);

/// <summary>
/// Содержит данные о товаре, добавляемом в заказ или корзину.
/// </summary>
/// <param name="ProductId">Идентификатор товара.</param>
/// <param name="Quantity">Количество товара.</param>
public record CreateOrderItem(int ProductId, int Quantity);