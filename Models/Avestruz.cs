namespace Control_Animal.Models;

public class Avestruz : Aves, ITerrestres
{
    public string ColorPlumas { get; set; }
    public double Altura { get; set; }
    public double Velocidad { get; set; } 
};

public void Correr()
{
    Console.WriteLine("El avestruz está corriendo");
}