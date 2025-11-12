public class ShopLogger : Logger
{
    public ShopLogger(ILoggerImplementor implementor) : base(implementor)
    {
    }

    public override void LogInfo(string message)
    {
        _implementor.Log(message, "INFO");
    }

    public override void LogError(string message)
    {
        _implementor.Log(message, "ERROR");
    }

    public override void LogWarning(string message)
    {
        _implementor.Log(message, "WARNING");
    }

    public void LogOrderCreated(int orderId, string customer)
    {
        LogInfo($"Заказ создан: ID={orderId}, Клиент={customer}");
    }

    public void LogPaymentProcessed(int orderId, decimal amount)
    {
        LogInfo($"Оплата обработана: Заказ={orderId}, Сумма={amount:C}");
    }

    public void LogProductOutOfStock(string productName)
    {
        LogWarning($"Товар закончился: {productName}");
    }

    public void LogShippingError(int orderId, string error)
    {
        LogError($"Ошибка доставки: Заказ={orderId}, Ошибка={error}");
    }
}