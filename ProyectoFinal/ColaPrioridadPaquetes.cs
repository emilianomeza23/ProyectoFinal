namespace RutasLogisticas;

/// <summary>
/// Cola de prioridad de despacho (montículo binario hecho desde cero).
/// Express antes que estándar; a igual urgencia, menor número de guía primero (FIFO).
/// Insertar y extraer: O(log n).
/// </summary>
public class ColaPrioridadPaquetes
{
    private Paquete[] _datos;
    public int Tamano { get; private set; }
    public bool EstaVacia => Tamano == 0;

    public ColaPrioridadPaquetes(int capacidad = 16) => _datos = new Paquete[capacidad];

    public void Insertar(Paquete p)
    {
        if (p == null) throw new ArgumentNullException(nameof(p));
        if (Tamano == _datos.Length) Crecer();
        _datos[Tamano] = p;
        int i = Tamano++;
        while (i > 0)
        {
            int padre = (i - 1) / 2;
            if (!Menor(_datos[i], _datos[padre])) break;
            (_datos[i], _datos[padre]) = (_datos[padre], _datos[i]);
            i = padre;
        }
    }

    public Paquete ExtraerMin()
    {
        if (EstaVacia) throw new InvalidOperationException("La cola de despacho está vacía.");
        Paquete resultado = _datos[0];
        Tamano--;
        if (Tamano > 0)
        {
            _datos[0] = _datos[Tamano];
            int i = 0;
            while (true)
            {
                int izq = 2 * i + 1, der = 2 * i + 2, m = i;
                if (izq < Tamano && Menor(_datos[izq], _datos[m])) m = izq;
                if (der < Tamano && Menor(_datos[der], _datos[m])) m = der;
                if (m == i) break;
                (_datos[i], _datos[m]) = (_datos[m], _datos[i]);
                i = m;
            }
        }
        return resultado;
    }

    private static bool Menor(Paquete a, Paquete b) =>
        a.Urgencia < b.Urgencia || (a.Urgencia == b.Urgencia && a.Guia < b.Guia);

    private void Crecer()
    {
        Paquete[] nuevo = new Paquete[_datos.Length * 2];
        for (int i = 0; i < Tamano; i++) nuevo[i] = _datos[i];
        _datos = nuevo;
    }
}
