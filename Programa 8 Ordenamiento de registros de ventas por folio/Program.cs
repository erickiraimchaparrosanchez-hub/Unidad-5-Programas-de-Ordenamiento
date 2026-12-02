using System;
using System.Collections.Generic;
using System.Linq;

namespace Programa8_RadixFolios
{
    class Venta
    {
        public int Folio { get; set; }
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }

        public override string ToString()
        {
            return $"Folio: {Folio,-6} | {Descripcion,-12} | Cantidad: {Cantidad}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Ordenamiento de registros de ventas por folio (Radix Sort) ===");

            List<Venta> ventas = GenerarVentas(10);

            Console.WriteLine("\nRegistros ANTES de ordenar:");
            Mostrar(ventas);

            RadixSort(ventas);

            Console.WriteLine("\nRegistros DESPUÉS de ordenar por folio:");
            Mostrar(ventas);

            Console.ReadKey();
        }

        static List<Venta> GenerarVentas(int cantidad)
        {
            string[] productos = { "Laptop", "Mouse", "Teclado", "Monitor", "Impresora",
                                   "Bocinas", "USB 32GB", "Disco duro", "Webcam", "Tablet" };
            Random rnd = new Random();
            HashSet<int> usados = new HashSet<int>(); 
            List<Venta> lista = new List<Venta>();

            for (int i = 0; i < cantidad; i++)
            {
                int folio;
                do { folio = rnd.Next(1, 5000); } while (!usados.Add(folio));

                lista.Add(new Venta
                {
                    Folio = folio,
                    Descripcion = productos[rnd.Next(productos.Length)],
                    Cantidad = rnd.Next(1, 20)
                });
            }
            return lista;
        }

        static void RadixSort(List<Venta> ventas)
        {
            if (ventas.Count == 0) return;

            if (ventas.Any(v => v.Folio < 0))
                throw new ArgumentException("Radix Sort no admite folios negativos.");

            int max = ventas.Max(v => v.Folio);

            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                List<Venta>[] cubetas = new List<Venta>[10];
                for (int i = 0; i < 10; i++)
                    cubetas[i] = new List<Venta>();

                foreach (Venta v in ventas)
                {
                    int digito = (v.Folio / exp) % 10;
                    cubetas[digito].Add(v);
                }

                ventas.Clear();
                for (int d = 0; d < 10; d++)
                    ventas.AddRange(cubetas[d]);

                Console.WriteLine($"\nPasada con exp = {exp}: " +
                                  string.Join(", ", ventas.Select(v => v.Folio)));
            }
        }

        static void Mostrar(List<Venta> ventas)
        {
            foreach (Venta v in ventas)
                Console.WriteLine(v);
        }
    }
}
