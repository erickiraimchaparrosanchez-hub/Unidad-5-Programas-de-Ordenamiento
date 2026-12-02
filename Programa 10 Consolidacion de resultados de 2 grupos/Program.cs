using System;

class Program
{
    static void Main()
    {
        const int TAM = 5;

        int[] grupoA = new int[TAM];
        int[] grupoB = new int[TAM];

        Console.WriteLine("=== GRUPO A ===");
        for (int i = 0; i < TAM; i++)
        {
            Console.Write($"Calificación {i + 1}: ");
            grupoA[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\n=== GRUPO B ===");
        for (int i = 0; i < TAM; i++)
        {
            Console.Write($"Calificación {i + 1}: ");
            grupoB[i] = int.Parse(Console.ReadLine());
        }

        Burbuja(grupoA);
        Burbuja(grupoB);

        Console.WriteLine("\nGRUPO A ORDENADO:");
        Mostrar(grupoA);

        Console.WriteLine("\nGRUPO B ORDENADO:");
        Mostrar(grupoB);

        int comparaciones;
        int[] consolidado = Intercalar(grupoA, grupoB, out comparaciones);

        Console.WriteLine("\nLISTA CONSOLIDADA:");
        Mostrar(consolidado);

        Console.WriteLine($"\nComparaciones realizadas: {comparaciones}");

        Console.ReadKey();
    }

    static void Burbuja(int[] arreglo)
    {
        for (int i = 0; i < arreglo.Length - 1; i++)
        {
            for (int j = 0; j < arreglo.Length - i - 1; j++)
            {
                if (arreglo[j] > arreglo[j + 1])
                {
                    int aux = arreglo[j];
                    arreglo[j] = arreglo[j + 1];
                    arreglo[j + 1] = aux;
                }
            }
        }
    }

    static int[] Intercalar(int[] a, int[] b, out int comparaciones)
    {
        int[] resultado = new int[a.Length + b.Length];

        int i = 0;
        int j = 0;
        int k = 0;

        comparaciones = 0;

        while (i < a.Length && j < b.Length)
        {
            comparaciones++;

            if (a[i] <= b[j])
            {
                resultado[k++] = a[i++];
            }
            else
            {
                resultado[k++] = b[j++];
            }
        }

        while (i < a.Length)
        {
            resultado[k++] = a[i++];
        }

        while (j < b.Length)
        {
            resultado[k++] = b[j++];
        }

        return resultado;
    }

    static void Mostrar(int[] arreglo)
    {
        foreach (int num in arreglo)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
    }
}
