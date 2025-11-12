public class InsuranceDecorator : DeliveryDecorator
{
    private decimal _insuranceAmount;

    public InsuranceDecorator(IDeliverySystem deliverySystem, decimal insuranceAmount) : base(deliverySystem)
    {
        _insuranceAmount = insuranceAmount;
    }

    public override string Deliver(string address)
    {
        return $"{_deliverySystem.Deliver(address)}\nЗастрахованная доставка на сумму {_insuranceAmount:C}";
    }

    public override decimal CalculateCost()
    {
        return _deliverySystem.CalculateCost() + (_insuranceAmount * 0.02m); // 2% от суммы страховки
    }

    public override string GetDescription()
    {
        return $"{_deliverySystem.GetDescription()} + Страхование ({_insuranceAmount:C})";
    }
}