// MODULO 1 - FUNDAMENTOS
// TEMA 6 - CICLOS: for Y while

// Un ciclo repite instrucciones. Es util cuando no queremos escribir
// la misma linea de codigo muchas veces.

Console.WriteLine("=== CICLO for ===");

// for tiene tres partes:
// 1. int numero = 1: valor inicial.
// 2. numero <= 5: el ciclo continua mientras esta condicion sea true.
// 3. numero++: al terminar cada vuelta, aumenta numero en 1.
for (int numero = 1; numero <= 5; numero++)
{
    Console.WriteLine($"Numero: {numero}");
}

Console.WriteLine();
Console.WriteLine("=== CICLO while ===");

// while repite mientras la condicion sea true.
// A diferencia de for, inicializamos y aumentamos la variable por separado.
int contador = 1;

while (contador <= 3)
{
    Console.WriteLine($"Vuelta numero {contador}");
    contador++; // Es indispensable actualizarlo, o el ciclo no terminaria.
}

Console.WriteLine();
Console.WriteLine("=== SUMA ACUMULADA ===");

// Una variable acumuladora guarda un resultado que cambia en cada vuelta.
int suma = 0;

for (int numero = 1; numero <= 5; numero++)
{
    suma = suma + numero;
}

Console.WriteLine($"La suma del 1 al 5 es: {suma}");