// IWarehouseComponent.cs
namespace WarehouseComposite
{
    // Базовый интерфейс для всех компонентов (Продуктов и Коробок)
    public interface IWarehouseComponent
    {
        string Name { get; }
        decimal GetPrice();
        void Display(int depth = 0);
    }
}