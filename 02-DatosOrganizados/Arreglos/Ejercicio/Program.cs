// -----------------------------------------------------------------
// RETO - INVENTARIO BASICO
// -----------------------------------------------------------------
// Crea dos arreglos con exactamente cinco elementos cada uno:
// - productos: nombres de productos (string).
// - existencias: cantidades de esos productos (int).
//
// Ambos arreglos deben guardar los datos en el mismo orden. Por ejemplo,
// productos[0] y existencias[0] corresponden al mismo producto.
//
// Usa un ciclo for para mostrar todos los productos y su existencia.
// Usa otra variable acumuladora para obtener y mostrar el total de unidades.
// Finalmente muestra el producto que esta en la posicion 2.

string[] nombres = { "teclado", "monitor", "mouse", "display", "bocina" };
int[] existencias = { 2, 4, 6, 1, 8 };

for (int i = 0; i < nombres.Length; i++)
{
    Console.WriteLine($"Producto {i + 1}: {nombres[i]}; ");
    Console.WriteLine($"Existencia: {existencias[i]}");
}


int suma = 0;

for (int i = 0; i < existencias.Length; i++)
{
    suma += existencias[i];
}
Console.WriteLine($"Total de unidades: {suma}");

Console.WriteLine($"Producto 2: {nombres[2]}; ");
