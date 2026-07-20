// MODULO 2 - DATOS ORGANIZADOS
// TEMA 1 - ARREGLOS

// Un arreglo guarda varios datos del MISMO tipo en una sola variable.
// Esta linea crea un arreglo de string con tres elementos.
string[] productos = { "Mouse", "Teclado", "Monitor" };

// Cada elemento tiene una posicion, llamada indice.
// El primer indice siempre es 0: productos[0] es "Mouse".
Console.WriteLine($"Primer producto: {productos[0]}");
Console.WriteLine($"Segundo producto: {productos[1]}");

// Length indica cuantos elementos contiene el arreglo.
Console.WriteLine($"Cantidad de productos: {productos.Length}");

Console.WriteLine();
Console.WriteLine("=== RECORRER UN ARREGLO ===");

// i comienza en 0 y llega hasta Length - 1, que es el ultimo indice valido.
for (int i = 0; i < productos.Length; i++)
{
    Console.WriteLine($"Producto {i + 1}: {productos[i]}");
}

Console.WriteLine();

int[] calificaciones = { 85, 70, 95, 60 };
int suma = 0;

// Recorremos el arreglo y acumulamos cada valor en suma.
for (int i = 0; i < calificaciones.Length; i++)
{
    suma += calificaciones[i];
}

decimal promedio = (decimal)suma / calificaciones.Length;
Console.WriteLine($"Promedio: {promedio}");