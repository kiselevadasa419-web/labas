public class GiftWrapDecorator : DeliveryDecorator
{
    public GiftWrapDecorator(IDeliverySystem deliverySystem) : base(deliverySystem)
    {
    }

    public override string Deliver(string address)
    {
        return $"{_deliverySystem.Deliver(address)}\nПодарочная упаковка";
    }

    public override decimal CalculateCost()
    {
        return _deliverySystem.CalculateCost() + 200;
    }

    public override string GetDescription()
    {
        return $"{_deliverySystem.GetDescription()} + Подарочная упаковка";
    }
}