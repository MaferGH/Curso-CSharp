// RETO: pide dos numeros decimales y divide el primero entre el segundo.
// Usa try, catch y finally. Si el usuario escribe texto, muestra un mensaje.
// Si intenta dividir entre cero, muestra otro mensaje especifico.

try
{
    Console.WriteLine("Ingresa un numero decimal: ");
    decimal numero1 = decimal.Parse(Console.ReadLine());
    Console.WriteLine("Ingresa un numero decimal: ");
    decimal numero2 = decimal.Parse(Console.ReadLine());
    decimal division = numero1 / numero2;
    Console.WriteLine($"Resultado de división: {division}");

}
catch (FormatException) //FormatException ocurre cuando escribes letras en lugar de un número.
{
    Console.WriteLine("Favor de introducir un numero decimal valido.");
}
catch (DivideByZeroException) //DivideByZeroException ocurre cuando el segundo número es 0.
{
    Console.WriteLine("No se puede dividir entre cero.");
}
finally
{
    Console.WriteLine("Fin del programa.");
}