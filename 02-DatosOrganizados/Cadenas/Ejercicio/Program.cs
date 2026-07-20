// -----------------------------------------------------------------
// RETO - FORMATO DE USUARIO
// -----------------------------------------------------------------
// Pide al usuario su nombre completo y su correo electronico.
// Guarda ambos valores en variables string.
//
// Muestra el nombre sin espacios al inicio ni al final usando Trim.
// Muestra el nombre en mayusculas.
// Indica si el correo contiene el simbolo @ usando Contains.
// Crea una variable llamada usuario que contenga el correo en minusculas.
// Finalmente, muestra un resumen ordenado de los datos.

Console.WriteLine("Introduzca su nombre: ");
string nombre = Console.ReadLine();

Console.WriteLine("Introduzca su correo electronico: ");
string correo = Console.ReadLine();

string nombreSinEspacios = nombre.Trim();


Console.WriteLine(nombreSinEspacios.ToUpper());

bool contieneArroba = correo.Contains("@");
Console.WriteLine($"¿Contiene @?: {contieneArroba}");

string usuario = correo.ToLower();

Console.WriteLine($"Nombre: {nombre}");
Console.WriteLine($"Nombre sin espacio: {nombreSinEspacios}");
Console.WriteLine(correo);
Console.WriteLine(usuario);