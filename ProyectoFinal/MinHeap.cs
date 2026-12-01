namespace RutasLogisticas;

/// <summary>
/// Montículo binario mínimo (cola de prioridad) hecho desde cero, en arreglos.
/// Insertar y extraer: O(log n).
/// </summary>
public class MinHeap
{
    private int[] _nodos;
    private double[] _prioridades;
    public int Tamano { get; private set; }
    public bool EstaVacio => Tamano == 0;

    public MinHeap(int capacidad = 16)
    {
        _nodos = new int[capacidad];
        _prioridades = new double[capacidad];
    }

    public void Insertar(int nodo, double prioridad)
    {
        if (Tamano == _nodos.Length) Crecer();
        _nodos[Tamano] = nodo;
        _prioridades[Tamano] = prioridad;
        SubirDesde(Tamano);
        Tamano++;
    }

    public int ExtraerMin(out double prioridad)
    {
        if (EstaVacio) throw new InvalidOperationException("El montículo está vacío.");
        int nodo = _nodos[0];
        prioridad = _prioridades[0];
        Tamano--;
        if (Tamano > 0)
        {
            _nodos[0] = _nodos[Tamano];
            _prioridades[0] = _prioridades[Tamano];
            BajarDesde(0);
        }
        return nodo;
    }

    private void SubirDesde(int i)
    {
        while (i > 0)
        {
            int padre = (i - 1) / 2;
            if (_prioridades[i] >= _prioridades[padre]) break;
            Intercambiar(i, padre);
            i = padre;
        }
    }

    private void BajarDesde(int i)
    {
        while (true)
        {
            int izq = 2 * i + 1, der = 2 * i + 2, menor = i;
            if (izq < Tamano && _prioridades[izq] < _prioridades[menor]) menor = izq;
            if (der < Tamano && _prioridades[der] < _prioridades[menor]) menor = der;
            if (menor == i) break;
            Intercambiar(i, menor);
            i = menor;
        }
    }

    private void Intercambiar(int a, int b)
    {
        (_nodos[a], _nodos[b]) = (_nodos[b], _nodos[a]);
        (_prioridades[a], _prioridades[b]) = (_prioridades[b], _prioridades[a]);
    }

    private void Crecer()
    {
        int nueva = _nodos.Length * 2;
        int[] nn = new int[nueva];
        double[] np = new double[nueva];
        for (int i = 0; i < Tamano; i++) { nn[i] = _nodos[i]; np[i] = _prioridades[i]; }
        _nodos = nn;
        _prioridades = np;
    }
}
