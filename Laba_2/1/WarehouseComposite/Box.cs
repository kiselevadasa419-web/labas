// Box.cs
namespace WarehouseComposite
{
    // Класс Коробка - составной элемент (может содержать другие компоненты)
    public class Box : IWarehouseComponent
    {
        public string Name { get; }
        private List<IWarehouseComponent> _children = new List<IWarehouseComponent>();

        public Box(string name)
        {
            Name = name;
        }

        // Метод для добавления компонентов в коробку
        public void Add(IWarehouseComponent component)
        {
            _children.Add(component);
        }

        // Метод для удаления компонентов из коробки
        public void Remove(IWarehouseComponent component)
        {
            _children.Remove(component);
        }

        public decimal GetPrice()
        {
            decimal total = 0;
            foreach (var child in _children)
            {
                total += child.GetPrice();
            }
            return total;
        }

        public void Display(int depth = 0)
        {
            Console.WriteLine($"{new string('-', depth)} Коробка: {Name} (Общая стоимость: {GetPrice():C})");
            
            // Рекурсивно отображаем содержимое коробки
            foreach (var child in _children)
            {
                child.Display(depth + 2);
            }
        }

        // Дополнительный метод для получения количества элементов в коробке
        public int GetComponentCount()
        {
            return _children.Count;
        }
    }
}