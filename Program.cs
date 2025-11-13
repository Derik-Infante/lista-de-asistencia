class Programa
{
    static void Main()
    {
        string[] nombres = { "Ana", "Carlos", "Beatriz", "Marcos", "Luis", "Sofía" };

        Console.Write("Ingresa el nombre del estudiante a buscar: ");
        string nombreBuscado = Console.ReadLine()!;

        int comparaciones;
        int posicion = BusquedaSecuencial(nombres, nombreBuscado, out comparaciones);

        if (posicion != -1)
        {
            Console.WriteLine("El estudiante " + nombreBuscado + " está presente. Índice: " + posicion);
        }
        else
        {
            Console.WriteLine("El estudiante no está en la lista.");
        }

        Console.WriteLine("Comparaciones realizadas: " + comparaciones);
    }

    static int BusquedaSecuencial(string[] arreglo, string valor, out int comparaciones)
    {
        comparaciones = 0;
        for (int i = 0; i < arreglo.Length; i++)
        {
            comparaciones++;
            if (arreglo[i].Equals(valor, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }
        return -1;
    }
}