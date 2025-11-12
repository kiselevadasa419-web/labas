public class ExpressDeliverySystem : DeliverySystem
{
    public override string Deliver(string address)
    {
        string trackingNumber = GenerateTrackingNumber();
        return $"Экспресс-доставка по адресу: {address}. Трек-номер: {trackingNumber}";
    }

    public override decimal CalculateCost()
    {
        return 700; // Базовая стоимость экспресс-доставки
    }

    public override string GetDescription()
    {
        return "Экспресс-доставка (1-2 дня)";
    }

    // Специфичные методы для экспресс-доставки
    public string TrackDelivery(string trackingNumber)
    {
        // Заглушка для API курьерской службы
        return $"Статус экспресс-доставки {trackingNumber}: В пути, прибытие завтра";
    }

    public decimal CalculateExpressCost(decimal weight, string destination)
    {
        decimal baseCost = 700;
        decimal weightCost = weight * 50;
        decimal distanceCost = destination.Length * 10;
        
        return baseCost + weightCost + distanceCost;
    }

    private string GenerateTrackingNumber()
    {
        return $"EXP-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
    }
}