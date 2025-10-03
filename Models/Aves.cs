namespace Control_Animal.Models;

public class Aves : Animal
{
    public string ColorPlumas { get; set; }
    public bool Vuela { get; set; }
     
};
public void Volar()
{
    if (Vuela)
    {
        Console.WriteLine("El ave está volando");
    }
    else
    {
        Console.WriteLine("Esta ave no puede volar");
    }
}
