using System;

class Program
{
    static void Main()
    {
        int[] lista1 = new int[5];
        int[] lista2 = new int[5];

        Console.WriteLine("CAPTURA DE LA PRIMERA LISTA (ORDENADA)");
        for (int i = 0; i < lista1.Length; i++)
        {
            Console.Write($"Número {i + 1}: ");
            lista1[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nCAPTURA DE LA SEGUNDA LISTA (ORDENADA)");
        for (int i = 0; i < lista2.Length; i++)
        {
            Console.Write($"Número {i + 1}: ");
            lista2[i] = int.Parse(Console.ReadLine());
        }

        int[] resultado = Intercalar(lista1, lista2);

        Console.WriteLine("\nLISTA 1:");
        Mostrar(lista1);

        Console.WriteLine("\nLISTA 2:");
        Mostrar(lista2);

        Console.WriteLine("\nLISTA INTERCALADA:");
        Mostrar(resultado);

        Console.ReadKey();
    }

    static int[] Intercalar(int[] a, int[] b)
    {
        int[] c = new int[a.Length + b.Length];

        int i = 0; 
        int j = 0; 
        int k = 0; 

        while (i < a.Length && j < b.Length)
        {
            if (a[i] <= b[j])
            {
                c[k] = a[i];
                i++;
            }
            else
            {
                c[k] = b[j];
                j++;
            }

            k++;
        }

        while (i < a.Length)
        {
            c[k] = a[i];
            i++;
            k++;
        }

        while (j < b.Length)
        {
            c[k] = b[j];
            j++;
            k++;
        }

        return c;
    }

    static void Mostrar(int[] arreglo)
    {
        foreach (int numero in arreglo)
        {
            Console.Write(numero + " ");
        }
        Console.WriteLine();
    }
}
