// MODULO 1 - FUNDAMENTOS
// TEMA 4 - ENTRADA DE DATOS Y CONVERSIONES

// Console.Write muestra una pregunta sin bajar de linea.
Console.Write("Escribe tu nombre: ");

// ReadLine espera a que la persona escriba texto y presione Enter.
// Todo lo que se recibe inicialmente es texto, por eso usamos string.
string nombre = Console.ReadLine();

Console.WriteLine($"Hola, {nombre}.");

Console.WriteLine();

Console.Write("Escribe tu edad: ");
string edadComoTexto = Console.ReadLine();

// int.Parse convierte el texto recibido en un numero entero.
// Solo funciona si la persona escribe un numero entero valido.
int edad = int.Parse(edadComoTexto);

Console.WriteLine($"El proximo año tendras {edad + 1} años.");

Console.WriteLine();

Console.Write("Escribe el precio de un producto: ");
string precioComoTexto = Console.ReadLine();

// decimal.Parse convierte el texto a decimal; es apropiado para dinero.
decimal precio = decimal.Parse(precioComoTexto);

Console.WriteLine($"Con IVA del 16%, el precio seria: ${precio * 1.16m}");


// NOTA IMPORTANTE
// Por ahora Parse requiere datos correctos. Si se escribe una letra en edad,
// el programa mostrara un error. Mas adelante aprenderemos a validar entradas
// y a manejar esos errores correctamente.