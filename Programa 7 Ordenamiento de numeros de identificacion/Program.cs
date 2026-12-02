using System;
using System.Collections.Generic;
using System.Linq;

namespace Programa7_Ordenamiento_de_numeros_de_identificacion
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Ordenamiento de números de identificación (Radix Sort) ===");
            Console.WriteLine("1. Capturar números");
            Console.WriteLine("2. Generar números aleatorios");
            Console.Write("Elige una opción: ");
            string opcion = Console.ReadLine();

            int[] numeros = opcion == "1" ? CapturarNumeros() : GenerarNumeros();

            Console.WriteLine("\nNúmeros ANTES de ordenar:");
            Mostrar(numeros);

            RadixSort(numeros);

            Console.WriteLine("\nNúmeros DESPUÉS de ordenar:");
            Mostrar(numeros);

            Console.ReadKey();
        }

        static int[] CapturarNumeros()
        {
            Console.Write("¿Cuántos números deseas capturar? ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                Console.Write("Valor inválido. Intenta de nuevo: ");

            int[] datos = new int[n];
            for (int i = 0; i < n; i++)
            {
                int valor;
                Console.Write($"Número {i + 1}: ");
                while (!int.TryParse(Console.ReadLine(), out valor) || valor < 0)
                    Console.Write("Debe ser un entero no negativo. Intenta de nuevo: ");
                datos[i] = valor;
            }
            return datos;
        }

        static int[] GenerarNumeros()
        {
            Console.Write("¿Cuántos números deseas generar? ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                Console.Write("Valor inválido. Intenta de nuevo: ");

            Random rnd = new Random();
            int[] datos = new int[n];
            for (int i = 0; i < n; i++)
                datos[i] = rnd.Next(0, 10000);
            return datos;
        }

        static void RadixSort(int[] arreglo)
        {
            if (arreglo.Length == 0) return;

            int max = arreglo.Max();

            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                Console.WriteLine($"\n--- Pasada por {NombreDigito(exp)} ---");

                List<int>[] cubetas = new List<int>[10];
                for (int i = 0; i < 10; i++)
                    cubetas[i] = new List<int>();

                foreach (int numero in arreglo)
                {
                    int digito = (numero / exp) % 10;
                    cubetas[digito].Add(numero);
                }

                int indice = 0;
                for (int d = 0; d < 10; d++)
                {
                    if (cubetas[d].Count > 0)
                        Console.WriteLine($"Cubeta {d}: {string.Join(", ", cubetas[d])}");

                    foreach (int numero in cubetas[d])
                        arreglo[indice++] = numero;
                }

                Console.WriteLine("Resultado de la pasada: " + string.Join(", ", arreglo));
            }
        }

        static string NombreDigito(int exp)
        {
            switch (exp)
            {
                case 1: return "unidades";
                case 10: return "decenas";
                case 100: return "centenas";
                case 1000: return "millares";
                case 10000: return "decenas de millar";
                default: return "posición 10^" + (int)Math.Log10(exp);
            }
        }

        static void Mostrar(int[] arreglo)
        {
            Console.WriteLine(string.Join(", ", arreglo));
        }
    }
}
