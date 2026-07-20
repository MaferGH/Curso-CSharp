public class Producto
{
    public string Nombre {get; set;}
    public int Stock {get;  private set;}

    public Producto (string nombre, int stock)
    {
        Nombre = nombre;
        Stock = stock;
    }

    public void AgregarStock(int cantidad)
    {
        if (cantidad > 0)
        {
            Stock += cantidad;
        }
    }

     public void Vender(int cantidad)
    {
       if (cantidad > 0 && cantidad <= Stock)
        {
            Stock -= cantidad;
        }
        else
        {
            Console.WriteLine("No hay suficiente stock");
        }
    }

     public void MostrarProducto()
    {
        Console.WriteLine($"Nombre: {Nombre} | Stock: {Stock}");
    }
}