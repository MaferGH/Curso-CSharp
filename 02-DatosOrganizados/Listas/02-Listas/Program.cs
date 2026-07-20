// MODULO 2 - DATOS ORGANIZADOS
// TEMA 2 - LISTAS

// List<T> guarda varios datos del mismo tipo, igual que un arreglo.
// La diferencia importante: una lista puede agregar o eliminar elementos.
List<string> tareas = new List<string>();

// Add agrega un elemento al final de la lista.
tareas.Add("Estudiar C#");
tareas.Add("Resolver ejercicio");
tareas.Add("Practicar ciclos");

Console.WriteLine($"Tareas registradas: {tareas.Count}");

// Una lista tambien usa indices que comienzan en 0.
Console.WriteLine($"Primera tarea: {tareas[0]}");

Console.WriteLine();
Console.WriteLine("=== TODAS LAS TAREAS ===");

// Count indica cuantos elementos hay en una lista.
for (int i = 0; i < tareas.Count; i++)
{
    Console.WriteLine($"{i + 1}. {tareas[i]}");
}

Console.WriteLine();

// Remove elimina un elemento por su valor.
tareas.Remove("Resolver ejercicio");

// RemoveAt elimina un elemento por su indice.
tareas.RemoveAt(0);

Console.WriteLine("=== LISTA DESPUES DE ELIMINAR ===");
for (int i = 0; i < tareas.Count; i++)
{
    Console.WriteLine(tareas[i]);
}