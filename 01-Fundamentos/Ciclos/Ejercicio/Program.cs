// -----------------------------------------------------------------
// RETO - TABLA DE MULTIPLICAR
// -----------------------------------------------------------------
// Pide un numero entero al usuario.
// Con un ciclo for, muestra su tabla de multiplicar del 1 al 10.
// Cada linea debe tener este formato:
// 7 x 3 = 21
//
// Despues, usa un ciclo while para contar del 10 al 1 y mostrar cada numero.
// Al final muestra el texto: "Conteo terminado".
//
// No escribas manualmente las diez operaciones: deben generarse con el ciclo.

Console.WriteLine("Ingrese un numero entero: ");
string numeroTexto = Console.ReadLine();
Console.WriteLine();

int numero = int.Parse(numeroTexto);

for (int i = 1; i <= 10; i++)
{
    int resultado = numero * i;
    Console.WriteLine($"{numero} x {i} = {resultado}");
}

Console.WriteLine();

int contador = 10;

while (contador >= 1)
{
    Console.WriteLine(contador);
    contador--;
} 
Console.WriteLine("Conteo terminado");