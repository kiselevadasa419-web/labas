class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("СИСТЕМА ЛОГИРОВАНИЯ ИНТЕРНЕТ-МАГАЗИНА");
        Console.WriteLine("ПАТТЕРН BRIDGE: Разделяем абстракцию и реализацию");
        Console.WriteLine();

        Console.WriteLine("1. ЛОГИРОВАНИЕ В КОНСОЛЬ:");
        Console.WriteLine("-----------------------");
        var consoleLogger = new ShopLogger(new ConsoleLogger());
        TestShopLogging(consoleLogger);

        Console.WriteLine("\n2. ЛОГИРОВАНИЕ В ФАЙЛ:");
        Console.WriteLine("--------------------");
        var fileLogger = new ShopLogger(new FileLogger("shop_log.txt"));
        TestShopLogging(fileLogger);

        Console.WriteLine("\n3. ЛОГИРОВАНИЕ В БАЗУ ДАННЫХ:");
        Console.WriteLine("---------------------------");
        var dbLogger = new ShopLogger(new DatabaseLogger());
        TestShopLogging(dbLogger);

        Console.WriteLine("\n4. ГИБКОСТЬ ПАТТЕРНА BRIDGE:");
        Console.WriteLine("---------------------------");
        
        var shopWithConsole = new ShopLogger(new ConsoleLogger());
        var shopWithFile = new ShopLogger(new FileLogger("orders_log.txt"));
        
        Console.WriteLine("Один магазин - разные способы логирования:");
        shopWithConsole.LogOrderCreated(1001, "Сэм Винчестер");
        shopWithFile.LogPaymentProcessed(1001, 15000.50m);
    }

    static void TestShopLogging(ShopLogger logger)
    {
        logger.LogOrderCreated(123, "Дин Винчестер");
        logger.LogPaymentProcessed(123, 5000.75m);
        logger.LogProductOutOfStock("Масляные краски Winsor & Newton");
        logger.LogShippingError(123, "Неверный адрес доставки");
    }
}