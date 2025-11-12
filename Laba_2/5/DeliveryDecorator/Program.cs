class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("СИСТЕМА ДОСТАВКИ ИНТЕРНЕТ-МАГАЗИНА");
        Console.WriteLine("ПАТТЕРН DECORATOR: Гибкое добавление функций доставки");
        Console.WriteLine();

        // Базовые способы доставки
        Console.WriteLine("1. БАЗОВЫЕ СПОСОБЫ ДОСТАВКИ:");
        
        IDeliverySystem courier = new CourierDelivery();
        DisplayDeliveryInfo(courier, "ул. Пушкина, д. 10");
        
        IDeliverySystem post = new PostDelivery();
        DisplayDeliveryInfo(post, "ул. Лермонтова, д. 25");
        
        IDeliverySystem pickup = new PickupDelivery();
        DisplayDeliveryInfo(pickup, "ТЦ 'Метрополис'");
        
        Console.WriteLine();

        // Декорирование базовой доставки
        Console.WriteLine("2. ДОСТАВКА С ДОПОЛНИТЕЛЬНЫМИ УСЛУГАМИ:");
        
        IDeliverySystem expressCourier = new ExpressDeliveryDecorator(new CourierDelivery());
        DisplayDeliveryInfo(expressCourier, "ул. Пушкина, д. 10");
        
        IDeliverySystem insuredPost = new InsuranceDecorator(new PostDelivery(), 10000);
        DisplayDeliveryInfo(insuredPost, "ул. Лермонтова, д. 25");
        
        IDeliverySystem giftCourier = new GiftWrapDecorator(new CourierDelivery());
        DisplayDeliveryInfo(giftCourier, "ул. Гоголя, д. 15");
        
        Console.WriteLine();

        // Комбинирование нескольких декораторов
        Console.WriteLine("3. КОМБИНИРОВАННЫЕ УСЛУГИ ДОСТАВКИ:");
        
        IDeliverySystem premiumDelivery = new InsuranceDecorator(
            new GiftWrapDecorator(
                new ExpressDeliveryDecorator(
                    new CourierDelivery()
                )
            ), 50000
        );
        DisplayDeliveryInfo(premiumDelivery, "ул. Толстого, д. 5");
        
        Console.WriteLine();

        // Использование специфичных методов экспресс-доставки
        Console.WriteLine("4. СПЕЦИФИЧНЫЕ МЕТОДЫ ЭКСПРЕСС-ДОСТАВКИ:");
        
        var expressDecorator = new ExpressDeliveryDecorator(new CourierDelivery());
        Console.WriteLine(expressDecorator.TrackExpressDelivery());
        
        decimal detailedCost = expressDecorator.CalculateExpressCostWithDetails(2.5m, "Москва");
        Console.WriteLine($"Детальный расчет экспресс-доставки: {detailedCost:C}");
        
        Console.WriteLine();

        // Сравнение разных вариантов доставки
        Console.WriteLine("5. СРАВНЕНИЕ ВАРИАНТОВ ДОСТАВКИ:");
        
        CompareDeliveryOptions();
    }

    static void DisplayDeliveryInfo(IDeliverySystem delivery, string address)
    {
        Console.WriteLine($"Описание: {delivery.GetDescription()}");
        Console.WriteLine($"Стоимость: {delivery.CalculateCost():C}");
        Console.WriteLine($"Информация: {delivery.Deliver(address)}");
        Console.WriteLine();
    }

    static void CompareDeliveryOptions()
    {
        var baseCourier = new CourierDelivery();
        var expressCourier = new ExpressDeliveryDecorator(new CourierDelivery());
        var insuredCourier = new InsuranceDecorator(new CourierDelivery(), 15000);
        var fullService = new InsuranceDecorator(
            new ExpressDeliveryDecorator(new CourierDelivery()), 15000);

        Console.WriteLine("Варианты курьерской доставки:");
        Console.WriteLine($"1. Базовая: {baseCourier.GetDescription()} - {baseCourier.CalculateCost():C}");
        Console.WriteLine($"2. Экспресс: {expressCourier.GetDescription()} - {expressCourier.CalculateCost():C}");
        Console.WriteLine($"3. Со страховкой: {insuredCourier.GetDescription()} - {insuredCourier.CalculateCost():C}");
        Console.WriteLine($"4. Полный пакет: {fullService.GetDescription()} - {fullService.CalculateCost():C}");
    }
}