public class Efectivo : IPagable
{
    public void Pagar(decimal monto)
    {
        Console.WriteLine($"Pago de ${monto} en efectivo.");
    }
}
