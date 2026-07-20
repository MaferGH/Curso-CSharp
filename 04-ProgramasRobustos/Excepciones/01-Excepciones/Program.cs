// MODULO 4 - PROGRAMAS ROBUSTOS
// TEMA 1 - EXCEPCIONES: try, catch y finally

try
{
    Console.Write("Escribe un numero entero: ");
    int numero = int.Parse(Console.ReadLine());
    Console.WriteLine($"El doble es: {numero * 2}");
}
catch (FormatException)
{
    // Se ejecuta si int.Parse no puede convertir el texto a numero.
    Console.WriteLine("Error: debes escribir un numero entero valido.");
}
finally
{
    // finally se ejecuta siempre: haya ocurrido un error o no.
    Console.WriteLine("Fin del programa.");
}