// -----------------------------------------------------------------
// RETO - METODOS PARA UNA TIENDA
// -----------------------------------------------------------------
// Crea y usa estos tres metodos:
//
// 1. MostrarBienvenida
//    - No recibe datos y no devuelve valor.
//    - Debe mostrar el nombre de tu tienda.
//
// 2. MostrarProducto
//    - Recibe el nombre de un producto y su precio.
//    - Debe mostrar ambos datos ordenados.
//
// 3. CalcularDescuento
//    - Recibe un total y un porcentaje de descuento.
//    - Debe devolver el total despues de aplicar ese porcentaje.
//
// Llama los tres metodos desde la parte superior del programa.
// Guarda el resultado de CalcularDescuento en una variable y muestralo.


Console.WriteLine("Ingresa nombre del producto: ");
string nombre = Console.ReadLine();

Console.WriteLine("Ingresa precio del producto: ");
string precioTexto = Console.ReadLine();
decimal precio = decimal.Parse(precioTexto);

Console.WriteLine("Ingresa total: ");
string totalTexto = Console.ReadLine();
decimal total = decimal.Parse(totalTexto);

Console.WriteLine("Ingresa pordentaje de descuento: ");
string descuentoTexto = Console.ReadLine();
decimal descuento = decimal.Parse(descuentoTexto);




MostrarBienvenida();
MostrarProducto(nombre, precio);
CalcularDescuento(total, descuento);

decimal resultado = CalcularDescuento(total, descuento);
Console.WriteLine($"Total con descuento: {resultado}");


static void MostrarBienvenida()
{
    Console.WriteLine("=== Tienda García ===");
    
}

static void MostrarProducto(string nombre, decimal precio)
{
    Console.WriteLine($"Nombre: {nombre}");
    Console.WriteLine($"Precio: {precio}");
}

static decimal CalcularDescuento(decimal total, decimal descuento)
{
    decimal montoDescuento = total * (descuento / 100);
    return total - montoDescuento;
}