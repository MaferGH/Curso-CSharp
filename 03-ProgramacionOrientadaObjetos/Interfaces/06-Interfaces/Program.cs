// MODULO 3 - PROGRAMACION ORIENTADA A OBJETOS
// TEMA 6 - INTERFACES

// Una interfaz es un contrato: quien la implemente debe tener sus metodos.
IPagable[] pagos = { new Tarjeta(), new Efectivo() };

for (int i = 0; i < pagos.Length; i++)
{
    pagos[i].Pagar(250.00m);
}