public class PostDelivery : DeliverySystem
{
    public override string Deliver(string address)
    {
        return $"Почтовая доставка по адресу: {address}";
    }

    public override decimal CalculateCost()
    {
        return 150; // Базовая стоимость почтовой доставки
    }

    public override string GetDescription()
    {
        return "Почтовая доставка (7-14 дней)";
    }
}