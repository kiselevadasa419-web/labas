public class CourierDelivery : DeliverySystem
{
    public override string Deliver(string address)
    {
        return $"Курьерская доставка по адресу: {address}";
    }

    public override decimal CalculateCost()
    {
        return 300;
    }

    public override string GetDescription()
    {
        return "Курьерская доставка (5-7 дней)";
    }
}