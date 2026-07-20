public class Empleado
{
    public string Nombre {get; set;}
    public decimal Sueldo {get; set;}

public Empleado(string nombre, decimal sueldo)
    {
        Nombre = nombre;
        Sueldo = sueldo;
    }

}