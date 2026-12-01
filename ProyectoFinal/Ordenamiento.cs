namespace RutasLogisticas;

public enum Criterio { Peso, CodigoPostal, Urgencia }

/// <summary>
/// QuickSort con pivote mediana-de-tres y partición de tres vías (maneja claves repetidas,
/// como Urgencia que solo tiene 2 valores). Promedio O(n log n). Se incluye InsertionSort O(n^2)
/// como referencia para la comparativa empírica.
/// </summary>
public static class Ordenamiento
{
    public static double Clave(Paquete p, Criterio c) => c switch
    {
        Criterio.Peso => p.Peso,
        Criterio.CodigoPostal => p.CodigoPostal,
        _ => p.Urgencia
    };

    public static void QuickSort(Paquete[] a, Criterio c)
    {
        if (a == null) throw new ArgumentNullException(nameof(a));
        Qs(a, 0, a.Length - 1, c);
    }

    private static void Qs(Paquete[] a, int lo, int hi, Criterio c)
    {
        while (lo < hi)
        {
            double pivote = Mediana(Clave(a[lo], c), Clave(a[(lo + hi) / 2], c), Clave(a[hi], c));
            int lt = lo, i = lo, gt = hi;
            while (i <= gt)
            {
                double k = Clave(a[i], c);
                if (k < pivote) Intercambiar(a, lt++, i++);
                else if (k > pivote) Intercambiar(a, i, gt--);
                else i++;
            }
            // Recursión sobre la parte más chica, iteración sobre la grande: profundidad O(log n)
            if (lt - lo < hi - gt) { Qs(a, lo, lt - 1, c); lo = gt + 1; }
            else { Qs(a, gt + 1, hi, c); hi = lt - 1; }
        }
    }

    public static void InsertionSort(Paquete[] a, Criterio c)
    {
        for (int i = 1; i < a.Length; i++)
        {
            Paquete x = a[i];
            double k = Clave(x, c);
            int j = i - 1;
            while (j >= 0 && Clave(a[j], c) > k) { a[j + 1] = a[j]; j--; }
            a[j + 1] = x;
        }
    }

    public static bool EstaOrdenado(Paquete[] a, Criterio c)
    {
        for (int i = 1; i < a.Length; i++)
            if (Clave(a[i - 1], c) > Clave(a[i], c)) return false;
        return true;
    }

    private static double Mediana(double x, double y, double z) =>
        Math.Max(Math.Min(x, y), Math.Min(Math.Max(x, y), z));

    private static void Intercambiar(Paquete[] a, int i, int j) => (a[i], a[j]) = (a[j], a[i]);
}
