// -----------------------------------------------------------------
// RETO - DESCUENTO DE UNA TIENDA
// -----------------------------------------------------------------
// Pide el nombre de una persona y el total de su compra.
// Convierte el total a decimal.
//
// Reglas:
// - Si la compra es de 1000 o mas, aplica 15% de descuento.
// - Si es de 500 o mas, pero menor que 1000, aplica 10%.
// - Si es menor que 500, no aplica descuento.
//
// Muestra: nombre, total original, porcentaje de descuento y total a pagar.
// Guarda el porcentaje, el descuento en dinero y el total final en variables.
// Usa if, else if y else.

Console.Write("Escribe tu nombre: ");
string nombre = Console.ReadLine();

Console.Write("Escribe total de tu compra: ");
string totalTexto = Console.ReadLine();

decimal total = decimal.Parse(totalTexto);

Console.WriteLine("Descuento de Compra");
Console.WriteLine();
Console.WriteLine($"Nombre: {nombre}");
Console.WriteLine($"Total Original: ${total}");

decimal descuento = 0.15m;

if (total >= 1000)
{

    Console.WriteLine($"Descuento: {descuento * 100}%");
    descuento = total * descuento;
    Console.WriteLine($"Total Final: ${total - descuento}");

} else if (total >= 500)
{
    descuento = 0.10m;
    Console.WriteLine($"Descuento: {descuento * 100}%");
    descuento = total * descuento;
    Console.WriteLine($"Total Final: ${total - descuento}");
} else 
{
    Console.WriteLine($"Total Final: ${total}");
    Console.WriteLine("No aplica descuento.");
}