// Product.cs
namespace WarehouseComposite
{
    // Класс Продукт - листовой элемент (не может содержать другие компоненты)
    public class Product : IWarehouseComponent
    {
        public string Name { get; }
        public decimal Price { get; }

        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public decimal GetPrice()
        {
            return Price;
        }

        public void Display(int depth = 0)
        {
            Console.WriteLine($"{new string('-', depth)} Продукт: {Name} - {Price:C}");
        }
    }
}
