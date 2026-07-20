// -----------------------------------------------------------------
// RETO - PRODUCTO CON STOCK PROTEGIDO
// -----------------------------------------------------------------
// Crea la clase Producto en Producto.cs.
// Debe tener Nombre (public string) y Stock (public int con private set).
// Recibe nombre y stock inicial en el constructor.
// Crea los metodos AgregarStock(int cantidad) y Vender(int cantidad).
// Vender solo debe restar si hay suficientes unidades; si no, muestra un mensaje.
// En Program.cs crea un producto, agrega stock, realiza una venta valida,
// intenta una venta mayor al stock y muestra la informacion final.


Producto producto1 = new Producto("Computadoras", 5);
producto1.MostrarProducto();

producto1.AgregarStock(10);
producto1.MostrarProducto();

producto1.Vender(15);
producto1.MostrarProducto();

producto1.Vender(5);
producto1.MostrarProducto();