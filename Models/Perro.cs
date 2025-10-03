namespace Control_Animal.Models;

public class Perro : Animal
{
    public string Raza { get; set; }
    public bool EsDomestico { get; set; }
};


public void Ladrar()
{
    Console.WriteLine("¡Guau Guau!");
}
