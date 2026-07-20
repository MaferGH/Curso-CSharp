// -----------------------------------------------------------------
// RETO - CLASE AUTOMOVIL
// -----------------------------------------------------------------
// En tu proyecto Ejercicio crea una clase Automovil en Automovil.cs.
// Debe tener las propiedades Marca (string), Modelo (string), Anio (int)
// y Precio (decimal).
//
// Crea un constructor publico que reciba esos cuatro datos y los asigne
// a sus propiedades.
// Crea un metodo MostrarInformacion que muestre los datos ordenados.
// En Program.cs crea dos objetos Automovil usando el constructor y llama
// MostrarInformacion para cada uno.

Automovil automovil1 = new Automovil("KIA", "K3 SEDAN", 2026, 250.89m);
automovil1.MostrarInformacion();

Automovil automovil2 = new Automovil("chevrolet", "AVEO SEDAN", 2026, 250.89m);
automovil2.MostrarInformacion();