public class Automovil
{

    public string Marca {get; set;}
    public string Modelo {get; set;}
    public int Anio {get; set;}
    public decimal Precio {get; set;}

public Automovil(string marca, string modelo, int anio, decimal precio)
    {
        Marca = marca;
        Modelo = modelo;
        Anio = anio;
        Precio = precio;
    } 

public void MostrarInformacion()
    {
        Console.WriteLine("=== Automoviles ===");
        Console.WriteLine($"Marca: {Marca}");
        Console.WriteLine($"Modelo: {Modelo}");
        Console.WriteLine($"Año: {Anio}");
        Console.WriteLine($"Precio: ${Precio}");
    }

}