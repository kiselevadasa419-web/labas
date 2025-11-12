// Класс машины (уже транспорт)
public class Car : ITransport
{
    public void Ехать(IDoroga doroga)
    {
        Console.WriteLine($"Машина едет по дороге: {doroga.Name}");
    }
}