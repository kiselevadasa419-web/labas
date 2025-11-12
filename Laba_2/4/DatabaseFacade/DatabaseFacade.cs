public class DatabaseFacade
{
    private UserDatabase _userDb;
    private ProductDatabase _productDb;

    public DatabaseFacade()
    {
        _userDb = new UserDatabase();
        _productDb = new ProductDatabase();
    }

    public User GetUserInfo(int userId)
    {
        Console.WriteLine($"Фасад: получение информации о пользователе {userId}");
        return _userDb.GetUserById(userId);
    }

    public Product GetProductInfo(int productId)
    {
        Console.WriteLine($"Фасад: получение информации о товаре {productId}");
        return _productDb.GetProductById(productId);
    }

    public void DisplayUserOrderHistory(int userId)
    {
        Console.WriteLine($"Фасад: получение истории заказов пользователя {userId}");
        
        var user = _userDb.GetUserById(userId);
        if (user == null)
        {
            Console.WriteLine("Пользователь не найден");
            return;
        }

        Console.WriteLine($"История заказов пользователя: {user.Name}");
        
        var orders = _productDb.GetUserOrders(userId);
        if (!orders.Any())
        {
            Console.WriteLine("Заказы не найдены");
            return;
        }

        foreach (var order in orders)
        {
            var product = _productDb.GetProductById(order.ProductId);
            Console.WriteLine($"  Заказ #{order.Id}: {product.Name} - {order.Quantity} шт. - {order.OrderDate:dd.MM.yyyy}");
        }
    }

    public void CreateNewOrder(int userId, int productId, int quantity)
    {
        Console.WriteLine($"Фасад: создание нового заказа");
        
        var user = _userDb.GetUserById(userId);
        if (user == null)
        {
            Console.WriteLine("Ошибка: пользователь не найден");
            return;
        }

        var product = _productDb.GetProductById(productId);
        if (product == null)
        {
            Console.WriteLine("Ошибка: товар не найден");
            return;
        }

        if (product.Stock < quantity)
        {
            Console.WriteLine($"Ошибка: недостаточно товара на складе (доступно: {product.Stock})");
            return;
        }

        _productDb.CreateOrder(userId, productId, quantity);
        _productDb.UpdateProductStock(productId, product.Stock - quantity);
        
        Console.WriteLine($"Заказ успешно создан для пользователя {user.Name}");
    }

    public void DisplaySystemSummary()
    {
        Console.WriteLine("Фасад: получение сводки по системе");
        
        var users = _userDb.GetAllUsers();
        var products = _productDb.GetAllProducts();
        
        Console.WriteLine($"Всего пользователей: {users.Count}");
        Console.WriteLine($"Всего товаров: {products.Count}");
        
        foreach (var product in products)
        {
            Console.WriteLine($"  {product.Name}: {product.Price:C} (остаток: {product.Stock})");
        }
    }
}