namespace RutasLogisticas;

public class ResultadoDijkstra
{
    public double[] Distancias { get; }
    public int[] Previo { get; }
    public int Origen { get; }

    public ResultadoDijkstra(double[] distancias, int[] previo, int origen)
    {
        Distancias = distancias;
        Previo = previo;
        Origen = origen;
    }
}

/// <summary>
/// Dijkstra con montículo binario: O((V + E) log V) en tiempo, O(V) en espacio extra.
/// </summary>
public static class Dijkstra
{
    public static ResultadoDijkstra Calcular(Grafo g, int origen, bool mostrarTraza = false)
    {
        int n = g.Cantidad;
        double[] dist = new double[n];
        int[] previo = new int[n];
        bool[] visitado = new bool[n];

        for (int i = 0; i < n; i++) { dist[i] = double.PositiveInfinity; previo[i] = -1; }
        dist[origen] = 0;

        MinHeap cola = new MinHeap();
        cola.Insertar(origen, 0);
        int paso = 1;

        while (!cola.EstaVacio)
        {
            int u = cola.ExtraerMin(out double d);
            if (visitado[u]) continue;          // entrada obsoleta del heap
            visitado[u] = true;

            if (mostrarTraza)
                Console.WriteLine($"Paso {paso++}: visito '{g.Nombre(u)}' con distancia {d}");

            for (Arista? a = g.Vecinos(u); a != null; a = a.Siguiente)
            {
                double nueva = dist[u] + a.Peso;
                if (nueva < dist[a.Destino])
                {
                    dist[a.Destino] = nueva;
                    previo[a.Destino] = u;
                    cola.Insertar(a.Destino, nueva);
                    if (mostrarTraza)
                        Console.WriteLine($"    relajo '{g.Nombre(a.Destino)}' -> {nueva} (vía '{g.Nombre(u)}')");
                }
            }
        }
        return new ResultadoDijkstra(dist, previo, origen);
    }

    /// <summary>Reconstrucción recursiva del camino mínimo (hoja de ruta).</summary>
    public static string ReconstruirRuta(Grafo g, ResultadoDijkstra r, int destino)
    {
        if (double.IsPositiveInfinity(r.Distancias[destino]))
            return "Sin ruta disponible (grafo no conexo).";
        return ConstruirRecursivo(g, r.Previo, destino);
    }

    private static string ConstruirRecursivo(Grafo g, int[] previo, int nodo)
    {
        if (previo[nodo] == -1) return g.Nombre(nodo);
        return ConstruirRecursivo(g, previo, previo[nodo]) + " -> " + g.Nombre(nodo);
    }
}
