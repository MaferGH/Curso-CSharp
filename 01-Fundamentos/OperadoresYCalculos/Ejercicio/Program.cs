// -----------------------------------------------------------------
// RETO - CALCULADORA DE COMPRA
// -----------------------------------------------------------------
// Declara las variables necesarias para representar:
// - el nombre de un producto
// - su precio unitario (decimal)
// - la cantidad comprada (int)
// - un descuento en dinero (decimal)
//
// Muestra ordenadamente:
// 1. El subtotal: precio por cantidad.
// 2. El descuento.
// 3. El total final: subtotal menos descuento.
// 4. Cuanto paga cada persona si la compra se divide entre 2.
//
// No uses valores escritos directamente dentro de los Console.WriteLine.
// Primero realiza cada calculo en una variable con un nombre claro.

string nombre = "Monitor";
decimal precio = 245.78m;
int cantidadComprada = 8;
decimal porcentajeDescuento = 0.30m;

decimal PrecioTotal = cantidadComprada * precio;

Console.WriteLine($"Subtotal: ${PrecioTotal}");

porcentajeDescuento = PrecioTotal * porcentajeDescuento;

Console.WriteLine($"Descuento: ${porcentajeDescuento}");

decimal total = PrecioTotal - porcentajeDescuento;

Console.WriteLine($"Total: ${total}");

Console.Write("Compra dividida en dos personas: ");
Console.Write($"{total / 2}");



