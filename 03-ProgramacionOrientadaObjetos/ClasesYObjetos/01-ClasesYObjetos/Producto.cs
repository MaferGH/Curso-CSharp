// Esta clase es el molde para representar productos.
public class Producto
{
    // Las propiedades guardan los datos que pertenecen a cada objeto Producto.
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int Existencia { get; set; }

    // Este metodo es una accion que puede realizar cada objeto Producto.
    public void MostrarInformacion()
    {
        Console.WriteLine("=== PRODUCTO ===");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Precio: ${Precio}");
        Console.WriteLine($"Existencia: {Existencia}");
    }
}
