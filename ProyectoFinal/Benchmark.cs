using System.Diagnostics;
using System.Text;

namespace RutasLogisticas;

/// <summary>Banco de pruebas: ordenamiento (QuickSort vs Insertion) y búsqueda (secuencial vs ABB).</summary>
public static class Benchmark
{
    private static readonly int[] Tamanos = { 10000, 50000, 100000 };

    public static Paquete[] Generar(int n, Random rnd)
    {
        // Guías únicas 1..n mezcladas (Fisher-Yates)
        int[] guias = new int[n];
        for (int i = 0; i < n; i++) guias[i] = i + 1;
        for (int i = n - 1; i > 0; i--)
        {
            int j = rnd.Next(i + 1);
            (guias[i], guias[j]) = (guias[j], guias[i]);
        }
        Paquete[] datos = new Paquete[n];
        for (int i = 0; i < n; i++)
            datos[i] = new Paquete(guias[i], "Cliente " + guias[i],
                Math.Round(0.1 + rnd.NextDouble() * 49.9, 1),
                25000 + rnd.Next(2000), rnd.Next(2), "Domicilio 1");
        return datos;
    }

    public static void Ejecutar()
    {
        Random rnd = new Random(42);   // semilla fija = resultados reproducibles
        StringBuilder csv = new StringBuilder("prueba,n,quicksort_ms,insertion_ms,n_log2_n,n_cuadrado\n");

        Console.WriteLine("=== ORDENAMIENTO por peso (tiempo en ms) ===");
        Console.WriteLine($"{"n",8} {"QuickSort",12} {"Insertion",12} {"QS/(n·log2n)",16}");
        foreach (int n in Tamanos)
        {
            Paquete[] original = Generar(n, rnd);

            Paquete[] a = (Paquete[])original.Clone();
            Stopwatch sw = Stopwatch.StartNew();
            Ordenamiento.QuickSort(a, Criterio.Peso);
            sw.Stop();
            double tQs = sw.Elapsed.TotalMilliseconds;
            if (!Ordenamiento.EstaOrdenado(a, Criterio.Peso)) Console.WriteLine("ERROR: QuickSort no ordenó");

            Paquete[] b = (Paquete[])original.Clone();
            sw.Restart();
            Ordenamiento.InsertionSort(b, Criterio.Peso);
            sw.Stop();
            double tIns = sw.Elapsed.TotalMilliseconds;

            double nlogn = n * Math.Log2(n);
            Console.WriteLine($"{n,8} {tQs,12:F2} {tIns,12:F2} {tQs / nlogn,16:F6}");
            csv.AppendLine($"ordenamiento,{n},{tQs:F3},{tIns:F3},{nlogn:F0},{(double)n * n:F0}");
        }

        Console.WriteLine("\n=== BÚSQUEDA: 1,000 consultas por guía (tiempo total en ms) ===");
        Console.WriteLine($"{"n",8} {"Secuencial",12} {"ABB",12}");
        csv.AppendLine("\nprueba,n,secuencial_ms,abb_ms");
        foreach (int n in Tamanos)
        {
            Paquete[] datos = Generar(n, rnd);
            ABB arbol = new ABB();
            foreach (Paquete p in datos) arbol.Insertar(p);

            int[] objetivos = new int[1000];
            for (int i = 0; i < objetivos.Length; i++) objetivos[i] = rnd.Next(1, n + 1);

            Stopwatch sw = Stopwatch.StartNew();
            int hallados1 = 0;
            foreach (int g in objetivos)
                for (int i = 0; i < datos.Length; i++)
                    if (datos[i].Guia == g) { hallados1++; break; }
            sw.Stop();
            double tSec = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            int hallados2 = 0;
            foreach (int g in objetivos) if (arbol.Buscar(g) != null) hallados2++;
            sw.Stop();
            double tAbb = sw.Elapsed.TotalMilliseconds;

            if (hallados1 != hallados2) Console.WriteLine("ERROR: resultados distintos");
            Console.WriteLine($"{n,8} {tSec,12:F2} {tAbb,12:F2}");
            csv.AppendLine($"busqueda,{n},{tSec:F3},{tAbb:F3}");
        }

        File.WriteAllText("resultados_benchmark.csv", csv.ToString());
        Console.WriteLine("\nResultados guardados en resultados_benchmark.csv (para graficar en Excel).");
    }
}
