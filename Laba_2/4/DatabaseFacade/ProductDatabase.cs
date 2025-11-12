public class ProductDatabase
{
    private List<Product> _products;
    private List<Order> _orders;

    public ProductDatabase()
    {
        _products = new List<Product>
        {
            new Product(1, "Соль", 500, 100),
            new Product(2, "Железные пули", 1200, 200),
            new Product(3, "Серебряные пули", 2500, 50),
            new Product(4, "Святая вода", 300, 150),
            new Product(5, "Книга заклинаний", 5000, 10),
            new Product(6, "Оберег от демонов", 1500, 30)
        };

        _orders = new List<Order>
        {
            new Order(1, 1, 1, 10, DateTime.Now.AddDays(-5)),
            new Order(2, 1, 2, 50, DateTime.Now.AddDays(-3)),
            new Order(3, 2, 5, 1, DateTime.Now.AddDays(-2)),
            new Order(4, 2, 3, 20, DateTime.Now.AddDays(-1))
        };
    }

    public Product GetProductById(int id)
    {
        Console.WriteLine($"Поиск товара {id} в базе товаров...");
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public List<Product> GetAllProducts()
    {
        Console.WriteLine("Получение всех товаров из базы товаров...");
        return _products;
    }

    public List<Order> GetUserOrders(int userId)
    {
        Console.WriteLine($"Поиск заказов пользователя {userId} в базе товаров...");
        return _orders.Where(o => o.UserId == userId).ToList();
    }

    public void CreateOrder(int userId, int productId, int quantity)
    {
        Console.WriteLine($"Создание заказа в базе товаров: пользователь={userId}, товар={productId}, количество={quantity}");
        var order = new Order(_orders.Count + 1, userId, productId, quantity, DateTime.Now);
        _orders.Add(order);
    }

    public void UpdateProductStock(int productId, int newStock)
    {
        Console.WriteLine($"Обновление остатков товара {productId} в базе товаров...");
        var product = _products.FirstOrDefault(p => p.Id == productId);
        if (product != null)
        {
            product.Stock = newStock;
        }
    }
}