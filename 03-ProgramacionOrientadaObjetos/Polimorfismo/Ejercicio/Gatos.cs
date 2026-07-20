public class Gatos : Animal
{
    public Gatos(string nombre) : base (nombre) {}

    public override void HacerSonido()
    {
        Console.WriteLine($"El gato {Nombre} hace miau.");
    }

}
