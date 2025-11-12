// Класс дороги
public class Doroga : IDoroga
{
    public string Name { get; }
    
    public Doroga(string name)
    {
        Name = name;
    }
}