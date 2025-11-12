public class PickupDelivery : DeliverySystem
{
    public override string Deliver(string address)
    {
        return $"Самовывоз из пункта выдачи: {address}";
    }

    public override decimal CalculateCost()
    {
        return 0;
    }

    public override string GetDescription()
    {
        return "Самовывоз из пункта выдачи";
    }
}