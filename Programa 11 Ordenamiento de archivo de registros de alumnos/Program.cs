using System;
using System.IO;

class Alumno
{
    public int Matricula { get; set; }
    public string Nombre { get; set; }
}

class Program
{
    static void Main()
    {
        string archivo = "alumnos.csv";

        Alumno[] alumnos = CargarArchivo(archivo);

        Console.WriteLine("=== ARCHIVO ORIGINAL ===");
        Mostrar(alumnos);

        MergeSort(alumnos, 0, alumnos.Length - 1);

        Console.WriteLine("\n=== ARCHIVO ORDENADO ===");
        Mostrar(alumnos);

        Console.ReadKey();
    }

    static Alumno[] CargarArchivo(string ruta)
    {
        string[] lineas = File.ReadAllLines(ruta);
        Alumno[] alumnos = new Alumno[lineas.Length - 1];

        for (int i = 1; i < lineas.Length; i++)
        {
            string[] datos = lineas[i].Split(',');

            alumnos[i - 1] = new Alumno
            {
                Matricula = int.Parse(datos[0]),
                Nombre = datos[1]
            };
        }

        return alumnos;
    }

    static void MergeSort(Alumno[] arreglo, int izquierda, int derecha)
    {
        if (izquierda < derecha)
        {
            int medio = (izquierda + derecha) / 2;

            MergeSort(arreglo, izquierda, medio);
            MergeSort(arreglo, medio + 1, derecha);

            Mezclar(arreglo, izquierda, medio, derecha);
        }
    }

    static void Mezclar(Alumno[] arreglo, int izquierda,
                        int medio, int derecha)
    {
        int n1 = medio - izquierda + 1;
        int n2 = derecha - medio;

        Alumno[] L = new Alumno[n1];
        Alumno[] R = new Alumno[n2];

        for (int i = 0; i < n1; i++)
            L[i] = arreglo[izquierda + i];

        for (int j = 0; j < n2; j++)
            R[j] = arreglo[medio + 1 + j];

        int a = 0, b = 0;
        int k = izquierda;

        while (a < n1 && b < n2)
        {
            if (L[a].Matricula <= R[b].Matricula)
            {
                arreglo[k] = L[a];
                a++;
            }
            else
            {
                arreglo[k] = R[b];
                b++;
            }
            k++;
        }

        while (a < n1)
        {
            arreglo[k++] = L[a++];
        }

        while (b < n2)
        {
            arreglo[k++] = R[b++];
        }
    }

    static void Mostrar(Alumno[] alumnos)
    {
        foreach (Alumno alumno in alumnos)
        {
            Console.WriteLine(
                $"{alumno.Matricula} - {alumno.Nombre}");
        }
    }
}
