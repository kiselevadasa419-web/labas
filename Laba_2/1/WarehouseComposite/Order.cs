// Order.cs
namespace WarehouseComposite
{
    // Класс Заказ - тоже составной элемент
    public class Order : IWarehouseComponent
    {
        public string Name { get; }
        private List<IWarehouseComponent> _components = new List<IWarehouseComponent>();

        public Order(string name)
        {
            Name = name;
        }

        public void AddComponent(IWarehouseComponent component)
        {
            _components.Add(component);
        }

        public void RemoveComponent(IWarehouseComponent component)
        {
            _components.Remove(component);
        }

        public decimal GetPrice()
        {
            decimal total = 0;
            foreach (var component in _components)
            {
                total += component.GetPrice();
            }
            return total;
        }

        public void Display(int depth = 0)
        {
            Console.WriteLine($"{new string('-', depth)} ЗАКАЗ: {Name}");
            Console.WriteLine($"{new string('-', depth)} Состав заказа:");
            
            foreach (var component in _components)
            {
                component.Display(depth + 2);
            }
            
            Console.WriteLine($"{new string('-', depth)} ИТОГО ЗА ЗАКАЗ: {GetPrice():C}");
            Console.WriteLine();
        }
    }
}