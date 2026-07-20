public class Vendedor : Empleado
{

    public int Ventas {get; set;}

    public Vendedor(string nombre, decimal sueldo, int ventas) : base(nombre, sueldo)
    {
        Ventas = ventas;
    }

     public void MostrarDatos()
    {
        Console.WriteLine($"Empleado: {Nombre}, Sueldo: {Sueldo}, Ventas: {Ventas}");
    }

}


   