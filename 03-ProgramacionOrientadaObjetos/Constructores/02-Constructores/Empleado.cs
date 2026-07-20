public class Empleado
{
    public string Nombre { get; set; }
    public string Departamento { get; set; }
    public decimal Sueldo { get; set; }

    // Tiene el mismo nombre de la clase y no indica tipo de retorno.
    public Empleado(string nombre, string departamento, decimal sueldo)
    {
        Nombre = nombre;
        Departamento = departamento;
        Sueldo = sueldo;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine("=== EMPLEADO ===");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Departamento: {Departamento}");
        Console.WriteLine($"Sueldo: ${Sueldo}");
    }
}
