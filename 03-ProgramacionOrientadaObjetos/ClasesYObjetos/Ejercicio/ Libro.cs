public class Libro
{
    public string Titulo {get; set;}
    public string Autor {get; set;}
    public int AnioPublicacion {get; set;}

    public void MostrarInformacion()
{
    Console.WriteLine($"Titulo: {Titulo}");
    Console.WriteLine($"Autor: {Autor}");
    Console.WriteLine($"Año publicación: {AnioPublicacion}");
}

} 
 
 
