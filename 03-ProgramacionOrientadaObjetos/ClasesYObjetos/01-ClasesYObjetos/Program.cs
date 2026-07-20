// MODULO 3 - PROGRAMACION ORIENTADA A OBJETOS
// TEMA 1 - CLASES Y OBJETOS

// Una clase es un molde que define que datos y acciones tendra algo.
// Un objeto es una cosa concreta creada a partir de ese molde.

// new crea un objeto de la clase Producto.
Producto producto1 = new Producto();

// Asignamos valores a las propiedades del objeto producto1.
producto1.Nombre = "Teclado";
producto1.Precio = 450.00m;
producto1.Existencia = 8;

// El objeto puede ejecutar las acciones (metodos) definidas en su clase.
producto1.MostrarInformacion();

Console.WriteLine();

// Podemos crear otro objeto usando el mismo molde, con datos diferentes.
Producto producto2 = new Producto();
producto2.Nombre = "Monitor";
producto2.Precio = 3200.00m;
producto2.Existencia = 3;
producto2.MostrarInformacion();