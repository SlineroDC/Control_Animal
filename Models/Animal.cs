
namespace Control_Animal.Models;

public abstract class Animal
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public double Peso { get; set; }
};

public void Comer()
{
    Console.WriteLine("El animal está comiendo");
}
public void Dormir()
{
    Console.WriteLine("El animal está durmiendo");
}
public void HacerSonido()
{
    Console.WriteLine("El animal está haciendo un sonido");
}
public void Caminar()
{
    Console.WriteLine("El animal está caminando");
}
public void Correr()
{
    Console.WriteLine("El animal está corriendo");
}
public void Nadar()
{
    Console.WriteLine("El animal está nadando");
}

