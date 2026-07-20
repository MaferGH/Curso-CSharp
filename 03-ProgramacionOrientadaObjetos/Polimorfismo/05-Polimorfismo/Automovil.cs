public class Automovil : Vehiculo
{
    public Automovil(string marca) : base(marca) { }
    public override void Moverse()
    {
        Console.WriteLine($"El automovil {Marca} circula por la carretera.");
    }
}
