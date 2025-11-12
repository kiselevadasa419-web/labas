public abstract class DeliverySystem : IDeliverySystem
{
    public abstract string Deliver(string address);
    public abstract decimal CalculateCost();
    public abstract string GetDescription();
}