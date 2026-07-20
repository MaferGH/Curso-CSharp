// MODULO 1 - FUNDAMENTOS
// TEMA 2 - VARIABLES Y TIPOS DE DATOS

// Una variable es un espacio con nombre donde guardamos un dato.
// La forma general es: tipo nombre = valor;

// string guarda texto. El texto siempre usa comillas dobles.
string nombre = "Fernanda";

// int guarda numeros enteros: no admite decimales.
int edad = 20;

// decimal guarda numeros con decimales. La m indica que el numero es decimal.
// Lo usaremos para precios y dinero porque es mas preciso que otros tipos.
decimal saldo = 1250.50m;

// bool solo puede guardar true (verdadero) o false (falso).
bool estudianteActivo = true;

// char guarda UN solo caracter y usa comillas simples.
char grupo = 'A';

Console.WriteLine("=== DATOS DEL ESTUDIANTE ===");

// $ antes de las comillas permite insertar variables entre llaves: {nombre}.
// A esto se le llama interpolacion de cadenas.
Console.WriteLine($"Nombre: {nombre}");
Console.WriteLine($"Edad: {edad}");
Console.WriteLine($"Saldo: ${saldo}");
Console.WriteLine($"Estudiante activo: {estudianteActivo}");
Console.WriteLine($"Grupo: {grupo}");

Console.WriteLine(); // Muestra una linea vacia para separar secciones.
Console.WriteLine("=== ACTUALIZAR UNA VARIABLE ===");

// Una variable puede cambiar durante la ejecucion.
// No escribimos otra vez int: solo usamos el nombre de la variable.
edad = 21;
Console.WriteLine($"Nueva edad: {edad}");