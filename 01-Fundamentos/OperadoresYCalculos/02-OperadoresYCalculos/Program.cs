// MODULO 1 - FUNDAMENTOS
// TEMA 3 - OPERADORES Y CALCULOS

// Los operadores permiten trabajar con valores.
// + suma, - resta, * multiplicacion, / division y % residuo de una division.

int primerNumero = 10;
int segundoNumero = 3;

Console.WriteLine("=== OPERACIONES CON ENTEROS ===");
Console.WriteLine($"Suma: {primerNumero + segundoNumero}");
Console.WriteLine($"Resta: {primerNumero - segundoNumero}");
Console.WriteLine($"Multiplicacion: {primerNumero * segundoNumero}");

// Como ambos valores son int, la division conserva solo la parte entera.
// 10 / 3 es 3, no 3.33.
Console.WriteLine($"Division entera: {primerNumero / segundoNumero}");

// % devuelve lo que sobra. 10 entre 3 deja un residuo de 1.
Console.WriteLine($"Residuo: {primerNumero % segundoNumero}");

Console.WriteLine();
Console.WriteLine("=== CALCULO CON DINERO ===");

decimal precio = 150.00m;
int cantidad = 4;

// Multiplicamos precio por cantidad para obtener un total.
decimal total = precio * cantidad;
Console.WriteLine($"Precio unitario: ${precio}");
Console.WriteLine($"Cantidad: {cantidad}");
Console.WriteLine($"Total: ${total}");

Console.WriteLine();
Console.WriteLine("=== OPERADORES DE ASIGNACION ===");

int existencia = 10;

// += significa: toma el valor actual y sumale 5.
existencia += 5;
Console.WriteLine($"Existencia despues de una entrada: {existencia}");

// -= significa: toma el valor actual y restale 2.
existencia -= 2;
Console.WriteLine($"Existencia despues de una salida: {existencia}");