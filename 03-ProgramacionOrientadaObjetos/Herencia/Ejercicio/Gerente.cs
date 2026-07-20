public class Gerente : Empleado
{
    public string Departamento {get; set;}

    public Gerente(string nombre, decimal sueldo, string departamento) : base(nombre, sueldo)
    {
        Departamento = departamento;
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Empleado: {Nombre}, Sueldo: {Sueldo}, Departamento: {Departamento}");
    }
}