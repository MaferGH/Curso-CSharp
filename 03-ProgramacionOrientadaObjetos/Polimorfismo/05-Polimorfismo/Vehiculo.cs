public class Vehiculo
{
    public string Marca { get; set; }
    public Vehiculo(string marca) { Marca = marca; }

    // virtual permite que las clases hijas cambien este comportamiento.
    public virtual void Moverse()
    {
        Console.WriteLine($"El vehiculo {Marca} se mueve.");
    }
}
