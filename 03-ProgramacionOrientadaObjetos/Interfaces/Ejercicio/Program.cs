// RETO: crea la interfaz IEncendible con Encender(). Crea Lampara y Television
// que implementen la interfaz. Guarda ambos objetos en un IEncendible[] y
// recorre el arreglo llamando Encender().

IEncendible[] encender = { new Lampara(), new Television()};

for (int i = 0; i < encender.Length; i++)
{
    encender[i].Encender();
}

