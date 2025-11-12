public abstract class DeliveryDecorator : IDeliverySystem
{
    protected IDeliverySystem _deliverySystem;

    protected DeliveryDecorator(IDeliverySystem deliverySystem)
    {
        _deliverySystem = deliverySystem;
    }

    public virtual string Deliver(string address)
    {
        return _deliverySystem.Deliver(address);
    }

    public virtual decimal CalculateCost()
    {
        return _deliverySystem.CalculateCost();
    }

    public virtual string GetDescription()
    {
        return _deliverySystem.GetDescription();
    }
}