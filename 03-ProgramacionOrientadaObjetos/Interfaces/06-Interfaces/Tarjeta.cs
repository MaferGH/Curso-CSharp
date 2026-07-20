public class Tarjeta : IPagable
{
    public void Pagar(decimal monto)
    {
        Console.WriteLine($"Pago de ${monto} con tarjeta.");
    }
}
