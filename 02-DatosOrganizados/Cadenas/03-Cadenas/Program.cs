// MODULO 2 - DATOS ORGANIZADOS
// TEMA 3 - CADENAS DE TEXTO (string)

string nombreCompleto = "  Fernanda Garcia  ";

// Length cuenta todos los caracteres, incluidos los espacios.
Console.WriteLine($"Caracteres originales: {nombreCompleto.Length}");

// Trim elimina espacios al inicio y al final del texto.
string nombreSinEspacios = nombreCompleto.Trim();
Console.WriteLine($"Nombre limpio: {nombreSinEspacios}");

// ToUpper convierte a mayusculas; ToLower convierte a minusculas.
Console.WriteLine(nombreSinEspacios.ToUpper());
Console.WriteLine(nombreSinEspacios.ToLower());

// Contains responde true o false segun si el texto contiene otra cadena.
bool contieneGarcia = nombreSinEspacios.Contains("Garcia");
Console.WriteLine($"¿Contiene Garcia?: {contieneGarcia}");

// Replace cambia una parte del texto por otra.
string mensaje = "Curso de Java";
string mensajeCorregido = mensaje.Replace("Java", "C#");
Console.WriteLine(mensajeCorregido);