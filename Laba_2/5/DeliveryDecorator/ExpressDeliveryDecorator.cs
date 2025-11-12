public class ExpressDeliveryDecorator : DeliveryDecorator
{
    private ExpressDeliverySystem _expressSystem;

    public ExpressDeliveryDecorator(IDeliverySystem deliverySystem) : base(deliverySystem)
    {
        _expressSystem = new ExpressDeliverySystem();
    }

    public override string Deliver(string address)
    {
        string baseDelivery = _deliverySystem.Deliver(address);
        string expressDelivery = _expressSystem.Deliver(address);
        
        return $"{baseDelivery}\n{expressDelivery}";
    }

    public override decimal CalculateCost()
    {
        return _deliverySystem.CalculateCost() + _expressSystem.CalculateCost();
    }

    public override string GetDescription()
    {
        return $"{_deliverySystem.GetDescription()} + {_expressSystem.GetDescription()}";
    }


    public string TrackExpressDelivery()
    {
        string trackingNumber = "EXP-TRACK-12345";
        return _expressSystem.TrackDelivery(trackingNumber);
    }

    public decimal CalculateExpressCostWithDetails(decimal weight, string destination)
    {
        decimal baseCost = _deliverySystem.CalculateCost();
        decimal expressCost = _expressSystem.CalculateExpressCost(weight, destination);
        
        return baseCost + expressCost;
    }
}