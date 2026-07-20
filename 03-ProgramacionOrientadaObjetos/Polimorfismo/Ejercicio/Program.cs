// -----------------------------------------------------------------
// RETO - ANIMALES
// -----------------------------------------------------------------
// Crea una clase base Animal con Nombre y un metodo virtual HacerSonido.
// Crea Perro y Gato que hereden de Animal.
// Cada clase hija debe sobrescribir HacerSonido con override y mostrar
// un sonido diferente. En Program.cs crea un arreglo Animal[] con un perro
// y un gato. Recorre el arreglo y llama HacerSonido para cada elemento.

Animal[] animales =
{
    new Perro("Chihuahua"),
    new Gatos("Garfield")
};

for (int i = 0; i < animales.Length; i++)
{
    animales[i].HacerSonido();
}