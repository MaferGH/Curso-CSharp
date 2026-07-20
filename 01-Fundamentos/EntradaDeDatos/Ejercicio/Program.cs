// -----------------------------------------------------------------
// RETO - REGISTRO DE UNA COMPRA
// -----------------------------------------------------------------
// Pide al usuario, mediante Console.Write y Console.ReadLine:
// - Su nombre.
// - El nombre de un producto.
// - El precio unitario del producto.
// - La cantidad que comprara.
//
// Convierte el precio a decimal y la cantidad a int.
// Calcula el total de la compra en una variable.
// Finalmente muestra un resumen ordenado con el nombre del cliente, producto,
// precio unitario, cantidad y total.
//
// No uses valores fijos para los datos: todos deben venir de Console.ReadLine.

Console.Write("Escribe tu nombre: ");
string nombre = Console.ReadLine();

Console.Write("Escribe nombre del producto: ");
string producto = Console.ReadLine();

Console.Write("Escribe precio del producto: ");
string precioTexto = Console.ReadLine();

Console.Write("Escribe cantidad comprada: ");
string cantidadTexto = Console.ReadLine();

decimal precio = decimal.Parse(precioTexto);
int cantidad = int.Parse(cantidadTexto);

decimal total = cantidad * precio;


Console.WriteLine();
Console.WriteLine("=== Resumen de Compra ===");
Console.WriteLine();
Console.WriteLine($"Nombre del cliente: {nombre}");
Console.WriteLine($"Nombre del producto: {producto}");
Console.WriteLine($"Precio unitario: ${precio}");
Console.WriteLine($"Canidad: {cantidad}");
Console.WriteLine();
Console.WriteLine($"Total: ${total}");