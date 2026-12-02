using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] calificaciones = { 60, 70, 85, 40, 50, 90, 30, 35, 80 };

        Console.WriteLine("=== ARCHIVO ORIGINAL ===");
        Mostrar(calificaciones);

        List<List<int>> corridas = DetectarCorridas(calificaciones);

        Console.WriteLine("\n=== CORRIDAS DETECTADAS ===");

        for (int i = 0; i < corridas.Count; i++)
        {
            Console.Write($"Corrida {i + 1}: ");
            foreach (int n in corridas[i])
                Console.Write(n + " ");
            Console.WriteLine();
        }

        while (corridas.Count > 1)
        {
            List<List<int>> nuevasCorridas = new List<List<int>>();

            for (int i = 0; i < corridas.Count; i += 2)
            {
                if (i + 1 < corridas.Count)
                {
                    nuevasCorridas.Add(
                        Mezclar(corridas[i], corridas[i + 1]));
                }
                else
                {
                    nuevasCorridas.Add(corridas[i]);
                }
            }

            corridas = nuevasCorridas;
        }

        Console.WriteLine("\n=== ARCHIVO ORDENADO ===");
        foreach (int n in corridas[0])
        {
            Console.Write(n + " ");
        }

        Console.ReadKey();
    }

    static List<List<int>> DetectarCorridas(int[] datos)
    {
        List<List<int>> corridas = new List<List<int>>();

        List<int> actual = new List<int>();
        actual.Add(datos[0]);

        for (int i = 1; i < datos.Length; i++)
        {
            if (datos[i] >= datos[i - 1])
            {
                actual.Add(datos[i]);
            }
            else
            {
                corridas.Add(actual);

                actual = new List<int>();
                actual.Add(datos[i]);
            }
        }

        corridas.Add(actual);

        return corridas;
    }

    static List<int> Mezclar(List<int> a, List<int> b)
    {
        List<int> resultado = new List<int>();

        int i = 0;
        int j = 0;

        while (i < a.Count && j < b.Count)
        {
            if (a[i] <= b[j])
            {
                resultado.Add(a[i]);
                i++;
            }
            else
            {
                resultado.Add(b[j]);
                j++;
            }
        }

        while (i < a.Count)
        {
            resultado.Add(a[i]);
            i++;
        }

        while (j < b.Count)
        {
            resultado.Add(b[j]);
            j++;
        }

        return resultado;
    }

    static void Mostrar(int[] arreglo)
    {
        foreach (int n in arreglo)
        {
            Console.Write(n + " ");
        }
        Console.WriteLine();
    }
}
