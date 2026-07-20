// MODULO 1 - FUNDAMENTOS
// TEMA 7 - METODOS

// Un metodo es un bloque de codigo con un nombre. Sirve para reutilizar
// una tarea sin copiar las mismas instrucciones muchas veces.

// Llamamos al metodo escribiendo su nombre y parentesis.
MostrarTitulo();

// Enviamos un dato al metodo. Ese dato se llama argumento.
Saludar("Fernanda");
Saludar("Luis");

// Un metodo tambien puede devolver un resultado.
int resultadoSuma = Sumar(8, 5);
Console.WriteLine($"Resultado de la suma: {resultadoSuma}");

decimal total = CalcularTotal(125.50m, 3);
Console.WriteLine($"Total de compra: ${total}");


// void significa que este metodo realiza una accion, pero no devuelve un valor.
// static permite usar el metodo desde este programa sin crear objetos.
static void MostrarTitulo()
{
    Console.WriteLine("=== MI PROGRAMA ===");
}

// string nombre es un parametro: una variable que recibe el dato enviado.
static void Saludar(string nombre)
{
    Console.WriteLine($"Hola, {nombre}.");
}

// int antes del nombre indica que el metodo debe devolver un entero.
static int Sumar(int primerNumero, int segundoNumero)
{
    int suma = primerNumero + segundoNumero;
    return suma; // return entrega el resultado a quien llamo el metodo.
}

static decimal CalcularTotal(decimal precio, int cantidad)
{
    return precio * cantidad;
}