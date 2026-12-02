using System;
using System.Collections.Generic;

class Registro
{
    public DateTime Fecha { get; set; }
    public string Evento { get; set; }
}

class Program
{
    static int corridasDetectadas = 0;
    static int pasadas = 0;

    static void Main()
    {
        List<Registro> bitacora = new List<Registro>()
        {
            new Registro{ Fecha=new DateTime(2024,6,1), Evento="Inicio"},
            new Registro{ Fecha=new DateTime(2024,6,3), Evento="Respaldo"},
            new Registro{ Fecha=new DateTime(2024,6,5), Evento="Actualizacion"},
            new Registro{ Fecha=new DateTime(2024,5,28), Evento="Falla"},
            new Registro{ Fecha=new DateTime(2024,5,30), Evento="Reinicio"},
            new Registro{ Fecha=new DateTime(2024,6,2), Evento="Mantenimiento"},
            new Registro{ Fecha=new DateTime(2024,5,25), Evento="Cierre"}
        };

        Console.WriteLine("=== BITÁCORA ORIGINAL ===");
        Mostrar(bitacora);

        var corridas = DetectarCorridas(bitacora);

        corridasDetectadas = corridas.Count;

        Console.WriteLine("\nCorridas detectadas: " + corridasDetectadas);

        while (corridas.Count > 1)
        {
            pasadas++;

            List<List<Registro>> nuevasCorridas =
                new List<List<Registro>>();

            for (int i = 0; i < corridas.Count; i += 2)
            {
                if (i + 1 < corridas.Count)
                    nuevasCorridas.Add(
                        Fusionar(corridas[i], corridas[i + 1]));
                else
                    nuevasCorridas.Add(corridas[i]);
            }

            corridas = nuevasCorridas;
        }

        Console.WriteLine("\n=== BITÁCORA ORDENADA ===");
        Mostrar(corridas[0]);

        Console.WriteLine($"\nCorridas detectadas: {corridasDetectadas}");
        Console.WriteLine($"Pasadas realizadas: {pasadas}");

        Console.ReadKey();
    }

    static List<List<Registro>> DetectarCorridas(
        List<Registro> datos)
    {
        List<List<Registro>> corridas =
            new List<List<Registro>>();

        List<Registro> actual =
            new List<Registro>();

        actual.Add(datos[0]);

        for (int i = 1; i < datos.Count; i++)
        {
            if (datos[i].Fecha >= datos[i - 1].Fecha)
            {
                actual.Add(datos[i]);
            }
            else
            {
                corridas.Add(actual);

                actual = new List<Registro>();
                actual.Add(datos[i]);
            }
        }

        corridas.Add(actual);

        return corridas;
    }

    static List<Registro> Fusionar(
        List<Registro> a,
        List<Registro> b)
    {
        List<Registro> resultado =
            new List<Registro>();

        int i = 0;
        int j = 0;

        while (i < a.Count && j < b.Count)
        {
            if (a[i].Fecha <= b[j].Fecha)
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
            resultado.Add(a[i++]);

        while (j < b.Count)
            resultado.Add(b[j++]);

        return resultado;
    }

    static void Mostrar(List<Registro> lista)
    {
        foreach (var r in lista)
        {
            Console.WriteLine(
                $"{r.Fecha:yyyy-MM-dd} - {r.Evento}");
        }
    }
}
