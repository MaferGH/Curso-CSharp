public class Automovil : Vehiculo
{
    public int Puertas { get; set; }

    public Automovil(string marca, string modelo, int puertas) : base(marca, modelo)
    {
        Puertas = puertas;
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Automovil: {Marca} {Modelo}, puertas: {Puertas}");
    }
}
