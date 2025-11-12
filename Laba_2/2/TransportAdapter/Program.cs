class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("=== ДЕМОНСТРАЦИЯ ПАТТЕРНА ADAPTER ===\n");
        
        // Создаем дороги
        var highway = new Doroga("Шоссе");
        var countryRoad = new Doroga("Проселочная дорога");
        
        // Обычный транспорт - машина
        var car = new Car();
        
        // Осёл (НЕ транспорт)
        var donkey = new Donkey("Дин");

        Console.WriteLine("1. ПОВЕДЕНИЕ ОСЛА БЕЗ СЕДЛА:");
        donkey.Кушать(); // Работает - это родной метод осла
        // donkey.Ехать(highway); // ЭТО НЕ СРАБОТАЕТ! У осла нет такого метода
        Console.WriteLine("Осёл без седла НЕ МОЖЕТ ехать - он не транспорт!");
        Console.WriteLine();

        Console.WriteLine("2. ПОВЕДЕНИЕ ОСЛА С СЕДЛОМ:");
        // Надеваем седло-адаптер на осла
        var donkeyWithSaddle = new SaddleAdapter(donkey);
        donkeyWithSaddle.Ехать(countryRoad); // Теперь работает!
        Console.WriteLine("Осёл с седлом МОЖЕТ ехать - он стал транспортом!");
        Console.WriteLine();

        Console.WriteLine("3. ИСПОЛЬЗОВАНИЕ В СИСТЕМЕ ТРАНСПОРТА:");
        
        // Создаем список транспорта
        var transports = new List<ITransport> { car, donkeyWithSaddle };
        
        Console.WriteLine("Все транспорты едут:");
        foreach (var transport in transports)
        {
            transport.Ехать(highway);
        }
        Console.WriteLine();

        Console.WriteLine("4. ЧТО БЫЛО БЫ БЕЗ АДАПТЕРА:");
        var transportsWithoutAdapter = new List<ITransport>();
        transportsWithoutAdapter.Add(car); // Машина подходит
        // transportsWithoutAdapter.Add(donkey); // ОСЁЛ НЕ ПОДХОДИТ - ОШИБКА КОМПИЛЯЦИИ!
        Console.WriteLine("Без адаптера: можем добавить только машину, осёл не подходит");
        Console.WriteLine($"С адаптером: добавили {transports.Count} транспорта (машину + осла с седлом)");
        Console.WriteLine();

        // ФИНАЛЬНЫЙ ВЫВОД
        Console.WriteLine("ВЫВОД");
        Console.WriteLine("ПАТТЕРН ADAPTER:");
        Console.WriteLine("Позволяет использовать несовместимые интерфейсы вместе");
        Console.WriteLine("СУТЬ: Adapter - это 'переходник' между несовместимыми вещами");
        Console.WriteLine("Как седло между ослом и всадником");
    }
}