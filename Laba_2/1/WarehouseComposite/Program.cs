// Program.cs
using WarehouseComposite;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        // Создаем продукты
        var smartphone = new Product("Смартфон", 50000);
        var headphones = new Product("Наушники", 8000);
        var charger = new Product("Зарядное устройство", 2500);
        var caseProduct = new Product("Чехол", 1500);
        
        var laptop = new Product("Ноутбук", 75000);
        var mouse = new Product("Компьютерная мышь", 2000);
        
        var book = new Product("Книга", 500);
        var pen = new Product("Ручка", 100);

        // Создаем коробки разных уровней
        var smallBox1 = new Box("Маленькая коробка 1");
        smallBox1.Add(book);
        smallBox1.Add(pen);

        var smallBox2 = new Box("Маленькая коробка 2");
        smallBox2.Add(headphones);
        smallBox2.Add(charger);

        var mediumBox = new Box("Средняя коробка");
        mediumBox.Add(smartphone);
        mediumBox.Add(caseProduct);
        mediumBox.Add(smallBox2); // Добавляем маленькую коробку в среднюю

        var largeBox = new Box("Большая коробка");
        largeBox.Add(laptop);
        largeBox.Add(mouse);
        largeBox.Add(mediumBox); // Добавляем среднюю коробку в большую

        // Создаем заказы
        var order1 = new Order("Заказ №001");
        order1.AddComponent(largeBox);
        order1.AddComponent(smallBox1);

        var order2 = new Order("Заказ №002");
        order2.AddComponent(new Product("Планшет", 30000));
        order2.AddComponent(new Product("Клавиатура", 3500));

        // Демонстрация работы
        Console.WriteLine("=== СИСТЕМА СКЛАДА С ПАТТЕРНОМ COMPOSITE ===\n");
        
        // Отображаем заказы
        order1.Display();
        order2.Display();

        // Демонстрация отдельных компонентов
        Console.WriteLine("=== ТЕСТИРОВАНИЕ ОТДЕЛЬНЫХ КОМПОНЕНТОВ ===");
        
        Console.WriteLine($"\nСтоимость смартфона: {smartphone.GetPrice():C}");
        Console.WriteLine($"Стоимость средней коробки: {mediumBox.GetPrice():C}");
        Console.WriteLine($"Стоимость большой коробки: {largeBox.GetPrice():C}");

        // Дополнительный тест: создание сложной вложенной структуры
        Console.WriteLine("\n=== СЛОЖНАЯ ВЛОЖЕННАЯ СТРУКТУРА ===");
        
        var megaBox = new Box("Мега коробка");
        var innerBox1 = new Box("Внутренняя коробка 1");
        var innerBox2 = new Box("Внутренняя коробка 2");
        
        innerBox1.Add(new Product("Товар A", 1000));
        innerBox1.Add(new Product("Товар B", 2000));
        
        innerBox2.Add(new Product("Товар C", 3000));
        innerBox2.Add(innerBox1); // Рекурсивное добавление коробки в коробку
        
        megaBox.Add(innerBox2);
        megaBox.Add(new Product("Товар D", 4000));
        
        megaBox.Display();
        
        Console.WriteLine($"\nОбщая стоимость мега коробки: {megaBox.GetPrice():C}");
    }
}