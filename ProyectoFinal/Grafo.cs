namespace RutasLogisticas;

/// <summary>
/// Grafo ponderado con listas de adyacencia implementadas a mano
/// (sin List, Dictionary ni otras colecciones nativas).
/// Nodos: almacenes, centros de acopio y domicilios.
/// </summary>
public class Grafo
{
    private string[] _nombres;
    private Arista?[] _adyacencia;
    public int Cantidad { get; private set; }

    public Grafo(int capacidadInicial = 8)
    {
        _nombres = new string[capacidadInicial];
        _adyacencia = new Arista?[capacidadInicial];
    }

    public int AgregarNodo(string nombre)
    {
        if (BuscarIndice(nombre) != -1)
            throw new ArgumentException($"El nodo '{nombre}' ya existe.");

        if (Cantidad == _nombres.Length) Crecer();
        _nombres[Cantidad] = nombre;
        _adyacencia[Cantidad] = null;
        return Cantidad++;
    }

    public void AgregarArista(int origen, int destino, double peso, bool bidireccional = true)
    {
        ValidarIndice(origen);
        ValidarIndice(destino);
        _adyacencia[origen] = new Arista(destino, peso, _adyacencia[origen]);
        if (bidireccional)
            _adyacencia[destino] = new Arista(origen, peso, _adyacencia[destino]);
    }

    public Arista? Vecinos(int nodo)
    {
        ValidarIndice(nodo);
        return _adyacencia[nodo];
    }

    public string Nombre(int indice)
    {
        ValidarIndice(indice);
        return _nombres[indice];
    }

    /// <summary>Búsqueda secuencial O(n). Devuelve -1 si no existe.</summary>
    public int BuscarIndice(string nombre)
    {
        for (int i = 0; i < Cantidad; i++)
            if (_nombres[i] == nombre) return i;
        return -1;
    }

    private void ValidarIndice(int i)
    {
        if (i < 0 || i >= Cantidad)
            throw new ArgumentOutOfRangeException(nameof(i), "Nodo inexistente.");
    }

    private void Crecer()
    {
        int nueva = _nombres.Length * 2;
        string[] nn = new string[nueva];
        Arista?[] na = new Arista?[nueva];
        for (int i = 0; i < Cantidad; i++) { nn[i] = _nombres[i]; na[i] = _adyacencia[i]; }
        _nombres = nn;
        _adyacencia = na;
    }
}
