using System;
using System.IO;
using System.Collections.Generic;

class Transaccion
{
    public int Operacion { get; set; }
    public double Monto { get; set; }
}

class Program
{
    static int pasadas = 0;
    static int registrosProcesados = 0;

    static void Main()
    {
        string archivo = "transacciones.csv";

        List<Transaccion> transacciones = LeerArchivo(archivo);

        Console.WriteLine("=== ARCHIVO ORIGINAL ===");
        Mostrar(transacciones);

        MergeSort(transacciones, 0, transacciones.Count - 1);

        Console.WriteLine("\n=== ARCHIVO ORDENADO ===");
        Mostrar(transacciones);

        Console.WriteLine($"\nPasadas realizadas: {pasadas}");
        Console.WriteLine($"Registros procesados: {registrosProcesados}");

        GuardarArchivo("transacciones_ordenadas.csv", transacciones);

        Console.WriteLine("\nArchivo generado: transacciones_ordenadas.csv");

        Console.ReadKey();
    }

    static List<Transaccion> LeerArchivo(string ruta)
    {
        List<Transaccion> lista = new List<Transaccion>();

        string[] lineas = File.ReadAllLines(ruta);

        for (int i = 1; i < lineas.Length; i++)
        {
            string[] datos = lineas[i].Split(',');

            lista.Add(new Transaccion
            {
                Operacion = int.Parse(datos[0]),
                Monto = double.Parse(datos[1])
            });
        }

        return lista;
    }

    static void GuardarArchivo(string ruta, List<Transaccion> lista)
    {
        using (StreamWriter sw = new StreamWriter(ruta))
        {
            sw.WriteLine("Operacion,Monto");

            foreach (var t in lista)
            {
                sw.WriteLine($"{t.Operacion},{t.Monto}");
            }
        }
    }

    static void MergeSort(List<Transaccion> lista, int izquierda, int derecha)
    {
        if (izquierda < derecha)
        {
            pasadas++;

            int medio = (izquierda + derecha) / 2;

            MergeSort(lista, izquierda, medio);
            MergeSort(lista, medio + 1, derecha);

            Mezclar(lista, izquierda, medio, derecha);
        }
    }

    static void Mezclar(List<Transaccion> lista,
                        int izquierda,
                        int medio,
                        int derecha)
    {
        int n1 = medio - izquierda + 1;
        int n2 = derecha - medio;

        Transaccion[] L = new Transaccion[n1];
        Transaccion[] R = new Transaccion[n2];

        for (int i = 0; i < n1; i++)
            L[i] = lista[izquierda + i];

        for (int j = 0; j < n2; j++)
            R[j] = lista[medio + 1 + j];

        int a = 0, b = 0;
        int k = izquierda;

        while (a < n1 && b < n2)
        {
            registrosProcesados++;

            if (L[a].Operacion <= R[b].Operacion)
            {
                lista[k] = L[a];
                a++;
            }
            else
            {
                lista[k] = R[b];
                b++;
            }

            k++;
        }

        while (a < n1)
        {
            lista[k++] = L[a++];
        }

        while (b < n2)
        {
            lista[k++] = R[b++];
        }
    }

    static void Mostrar(List<Transaccion> lista)
    {
        foreach (var t in lista)
        {
            Console.WriteLine(
                $"Operación: {t.Operacion}  Monto: ${t.Monto:F2}");
        }
    }
}
