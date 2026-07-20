// -----------------------------------------------------------------
// RETO - CLASE LIBRO
// -----------------------------------------------------------------
// En tu proyecto Ejercicio crea dos archivos:
//
// 1. Libro.cs
//    Crea una clase publica llamada Libro con estas propiedades:
//    - Titulo (string)
//    - Autor (string)
//    - AnioPublicacion (int)
//    Tambien crea un metodo publico llamado MostrarInformacion que muestre
//    los tres datos del libro.
//
// 2. Program.cs
//    Crea dos objetos Libro con new Libro().
//    Asigna datos diferentes a cada uno y llama MostrarInformacion en ambos.
//
// Recuerda: la clase es el molde; cada objeto es un libro concreto.


Libro libro1 = new Libro();

libro1.Titulo = "Boulevard";
libro1.Autor = "Flor M. Salvador";
libro1.AnioPublicacion = 2022;

libro1.MostrarInformacion();


Libro libro2 = new Libro();

libro2.Titulo = "El Hombre En Busca de Sentido";
libro2.Autor = "Antartica";
libro2.AnioPublicacion = 2021;

libro2.MostrarInformacion();