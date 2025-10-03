// See https://aka.ms/new-console-template for more information


Console.WriteLine("Bienvendio al Control de Animales de la Granja de Don Pepe!");

list<Animal> animales = new List<Animal>();

var gallina1 = new Gallina()
{
    Nombre = "Clara",
    Edad = 2,
    ColorPlumas = "Blanca",
    Vuela = false
};

var perro1 = new Perro()
{
    Nombre = "Rex",
    Edad = 3,
    Raza = "Pastor Alemán",
    EsDomestico = true
}; 

