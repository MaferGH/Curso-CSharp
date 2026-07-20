// -----------------------------------------------------------------
// RETO - FICHA DE UN PRODUCTO
// -----------------------------------------------------------------
// Crea variables para guardar los siguientes datos de un producto:
// - nombre del producto (string)
// - cantidad disponible (int)
// - precio (decimal)
// - disponible o no disponible (bool)
// - pasillo o categoria identificada por una letra (char)
//
// Despues muestra una ficha ordenada usando Console.WriteLine e interpolacion.
// Por ultimo, cambia la cantidad disponible y muestra el nuevo valor.
//
// Requisitos:
// - El precio debe usar decimal y terminar con m.
// - No repitas el tipo cuando cambies la cantidad.
// - Debes mostrar al menos cinco datos de la ficha.

string nombre = "Monitor";
int cantidad = 5;
decimal precio = 2500.87m;
bool disponible = true;
char pasillo = 'B';

Console.WriteLine($"Nombre del producto:{nombre}");
Console.WriteLine($"Cantidad:{cantidad}");
Console.WriteLine($"Precio: ${precio}");
Console.WriteLine($"Disponible:{disponible}");
Console.WriteLine($"Pasillo:{pasillo}");

cantidad = 3;

Console.WriteLine($"Cantidad:{cantidad}");

