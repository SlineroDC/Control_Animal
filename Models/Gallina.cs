
namespace Control_Animal.Models;

public class Gallina : Aves
{
    public int HuevosPorDia { get; set; }
    
};

public void Cantar()
{
    Console.WriteLine("¡Cocorocó!");
}