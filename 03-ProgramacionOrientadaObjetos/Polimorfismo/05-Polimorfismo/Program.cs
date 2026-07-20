// MODULO 3 - PROGRAMACION ORIENTADA A OBJETOS
// TEMA 5 - POLIMORFISMO

// Todos son Vehiculo, pero cada uno ejecuta Moverse de una forma distinta.
Vehiculo[] vehiculos =
{
    new Automovil("Kia"),
    new Motocicleta("Honda")
};

for (int i = 0; i < vehiculos.Length; i++)
{
    vehiculos[i].Moverse();
}