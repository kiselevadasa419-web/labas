class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("СИСТЕМА УПРАВЛЕНИЯ БАЗАМИ ДАННЫХ");
        Console.WriteLine("ПАТТЕРН FACADE: Единый шлюз к разным базам данных");
        Console.WriteLine();

        var database = new DatabaseFacade();

        Console.WriteLine("1. ПОЛУЧЕНИЕ ИНФОРМАЦИИ О ПОЛЬЗОВАТЕЛЕ:");
        var user = database.GetUserInfo(1);
        if (user != null)
        {
            Console.WriteLine($"Пользователь: {user.Name}, Email: {user.Email}");
        }
        Console.WriteLine();

        Console.WriteLine("2. ПОЛУЧЕНИЕ ИНФОРМАЦИИ О ТОВАРЕ:");
        var product = database.GetProductInfo(2);
        if (product != null)
        {
            Console.WriteLine($"Товар: {product.Name}, Цена: {product.Price:C}, Остаток: {product.Stock}");
        }
        Console.WriteLine();

        Console.WriteLine("3. ИСТОРИЯ ЗАКАЗОВ ДИНА ВИНЧЕСТЕРА:");
        database.DisplayUserOrderHistory(1);
        Console.WriteLine();

        Console.WriteLine("4. ИСТОРИЯ ЗАКАЗОВ СЭМА ВИНЧЕСТЕРА:");
        database.DisplayUserOrderHistory(2);
        Console.WriteLine();

        Console.WriteLine("5. СОЗДАНИЕ НОВОГО ЗАКАЗА:");
        database.CreateNewOrder(2, 4, 5);
        Console.WriteLine();

        Console.WriteLine("6. СВОДКА ПО СИСТЕМЕ:");
        database.DisplaySystemSummary();
        Console.WriteLine();

        Console.WriteLine("7. ПРОВЕРКА ОШИБОК:");
        database.CreateNewOrder(999, 1, 1);
        database.CreateNewOrder(1, 999, 1);
        database.CreateNewOrder(1, 1, 1000);
    }
}