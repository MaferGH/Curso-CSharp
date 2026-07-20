// -----------------------------------------------------------------
// RETO - LISTA DE COMPRAS
// -----------------------------------------------------------------
// Crea una List<string> vacia llamada compras.
// Agrega al menos cinco productos con Add.
// Muestra todos los productos numerados usando un ciclo for.
// Elimina uno usando Remove y otro usando RemoveAt.
// Muestra nuevamente la lista y la cantidad final con Count.
// Finalmente, agrega un producto nuevo y muestra la lista final.

List<string> compras = new List<string>();

compras.Add("Jitomate");
compras.Add("Cebolla");
compras.Add("Manzanas");
compras.Add("Lechuga");
compras.Add("Naranjas");

for (int i = 0; i < compras.Count; i++)
{
    Console.WriteLine($"Compra {i + 1}. {compras[i]}");
}

compras.Remove("Cebolla");
compras.RemoveAt(3);
compras.Add("Sandia");


for (int i = 0; i < compras.Count; i++)
{
    Console.WriteLine($"Compra {i + 1}. {compras[i]}");
}
Console.WriteLine($"Total compras: {compras.Count}");