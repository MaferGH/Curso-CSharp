public class Motocicleta : Vehiculo
{
    public int Cilindraje { get; set; }

    public Motocicleta(string marca, string modelo, int cilindraje) : base(marca, modelo)
    {
        Cilindraje = cilindraje;
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Motocicleta: {Marca} {Modelo}, cilindraje: {Cilindraje}");
    }
}
