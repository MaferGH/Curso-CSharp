public class CuentaBancaria
{
    public string Titular { get; set; }

    // Cualquiera puede leer Saldo, pero solo la propia clase puede modificarlo.
    public decimal Saldo { get; private set; }

    public CuentaBancaria(string titular, decimal saldoInicial)
    {
        Titular = titular;
        Saldo = saldoInicial;
    }

    public void Depositar(decimal cantidad)
    {
        if (cantidad > 0)
        {
            Saldo += cantidad;
        }
    }

    public void Retirar(decimal cantidad)
    {
        if (cantidad > 0 && cantidad <= Saldo)
        {
            Saldo -= cantidad;
        }
        else
        {
            Console.WriteLine("No es posible realizar el retiro.");
        }
    }

    public void MostrarSaldo()
    {
        Console.WriteLine($"Titular: {Titular} | Saldo: ${Saldo}");
    }
}
