public interface IDeliverySystem
{
    string Deliver(string address);
    decimal CalculateCost();
    string GetDescription();
}