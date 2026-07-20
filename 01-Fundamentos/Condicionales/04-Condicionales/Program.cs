// MODULO 1 - FUNDAMENTOS
// TEMA 5 - CONDICIONALES: if, else if Y else

// Un condicional permite ejecutar codigo solo cuando se cumple una condicion.
// Una condicion siempre produce true (verdadero) o false (falso).

int edad = 19;

// >= significa "mayor o igual que".
if (edad >= 18)
{
    // Estas llaves contienen las instrucciones que se ejecutan si la condicion es true.
    Console.WriteLine("Eres mayor de edad.");
}
else
{
    // else se ejecuta cuando la condicion es false.
    Console.WriteLine("Eres menor de edad.");
}

Console.WriteLine();

int calificacion = 82;

// else if permite comprobar otra condicion cuando la anterior no se cumplio.
if (calificacion >= 90)
{
    Console.WriteLine("Excelente.");
}
else if (calificacion >= 70)
{
    Console.WriteLine("Aprobaste.");
}
else
{
    Console.WriteLine("No aprobaste.");
}

Console.WriteLine();

bool tieneCredencial = true;

// && significa "y". Las dos condiciones deben ser true.
if (edad >= 18 && tieneCredencial == true)
{
    Console.WriteLine("Acceso permitido.");
}
else
{
    Console.WriteLine("Acceso denegado.");
}

// Tambien podrias escribir: if (edad >= 18 && tieneCredencial)
// No hace falta comparar un bool con true, porque ya contiene true o false.