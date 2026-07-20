public class Motocicleta : Vehiculo
{
    public Motocicleta(string marca) : base(marca) { }
    public override void Moverse()
    {
        Console.WriteLine($"La motocicleta {Marca} circula en dos ruedas.");
    }
}
