// -----------------------------------------------------------------
// RETO - EMPLEADOS CON HERENCIA
// -----------------------------------------------------------------
// Crea una clase base Empleado con Nombre y Sueldo, asignados en constructor.
// Crea dos clases: Vendedor y Gerente, ambas deben heredar de Empleado.
// Vendedor agrega la propiedad Ventas; Gerente agrega Departamento.
// Cada clase debe tener un metodo MostrarInformacion que muestre sus datos
// junto con los datos heredados. Crea un objeto de cada tipo en Program.cs.

Vendedor vendedor = new Vendedor("Fernanda", 9500,5);
vendedor.MostrarDatos();

Gerente gerente = new Gerente("Fernanda", 9500, "Recursos Humanos");
gerente.MostrarDatos();