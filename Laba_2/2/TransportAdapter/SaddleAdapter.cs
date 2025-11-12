public class SaddleAdapter : ITransport
{
    private Donkey _donkey;
    
    public SaddleAdapter(Donkey donkey)
    {
        _donkey = donkey;
        Console.WriteLine($"Надели седло на осла {donkey.Name}!");
    }
    
    public void Ехать(IDoroga doroga)
    {
        Console.WriteLine($"Осёл {_donkey.Name} с седлом уверенно едет по дороге: {doroga.Name}");
    }
}