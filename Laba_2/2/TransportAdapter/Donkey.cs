// Класс осла (НЕ транспорт)
public class Donkey
{
    public string Name { get; }
    
    public Donkey(string name)
    {
        Name = name;
    }
    
    // У осла только метод кушать, нет метода ехать
    public void Кушать()
    {
        Console.WriteLine($"Осёл {Name} кушает сено");
    }
}