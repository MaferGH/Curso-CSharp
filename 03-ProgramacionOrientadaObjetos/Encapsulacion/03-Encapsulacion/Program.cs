// MODULO 3 - PROGRAMACION ORIENTADA A OBJETOS
// TEMA 3 - ENCAPSULACION

// Encapsular significa proteger los datos para que no se cambien sin control.
CuentaBancaria cuenta = new CuentaBancaria("Fernanda", 1000.00m);

cuenta.MostrarSaldo();
cuenta.Depositar(250.00m);
cuenta.Retirar(500.00m);
cuenta.Retirar(1000.00m);
cuenta.MostrarSaldo();