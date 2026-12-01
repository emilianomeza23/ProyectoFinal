namespace RutasLogisticas;

/// <summary>
/// Árbol Binario de Búsqueda para indexar paquetes por número de guía.
/// Promedio O(log n); peor caso O(n) si el árbol se degenera.
/// </summary>
public class ABB
{
    private class Nodo
    {
        public Paquete Dato;
        public Nodo? Izq, Der;
        public Nodo(Paquete dato) => Dato = dato;
    }

    private Nodo? _raiz;
    public int Cantidad { get; private set; }

    public bool Insertar(Paquete p)
    {
        if (_raiz == null) { _raiz = new Nodo(p); Cantidad++; return true; }
        Nodo actual = _raiz;
        while (true)
        {
            if (p.Guia == actual.Dato.Guia) return false;   // guía duplicada
            if (p.Guia < actual.Dato.Guia)
            {
                if (actual.Izq == null) { actual.Izq = new Nodo(p); Cantidad++; return true; }
                actual = actual.Izq;
            }
            else
            {
                if (actual.Der == null) { actual.Der = new Nodo(p); Cantidad++; return true; }
                actual = actual.Der;
            }
        }
    }

    public Paquete? Buscar(int guia)
    {
        Nodo? n = _raiz;
        while (n != null)
        {
            if (guia == n.Dato.Guia) return n.Dato;
            n = guia < n.Dato.Guia ? n.Izq : n.Der;
        }
        return null;
    }

    public bool Eliminar(int guia)
    {
        bool eliminado = false;
        _raiz = EliminarRec(_raiz, guia, ref eliminado);
        if (eliminado) Cantidad--;
        return eliminado;
    }

    private static Nodo? EliminarRec(Nodo? n, int guia, ref bool eliminado)
    {
        if (n == null) return null;
        if (guia < n.Dato.Guia) n.Izq = EliminarRec(n.Izq, guia, ref eliminado);
        else if (guia > n.Dato.Guia) n.Der = EliminarRec(n.Der, guia, ref eliminado);
        else
        {
            eliminado = true;
            if (n.Izq == null) return n.Der;
            if (n.Der == null) return n.Izq;
            Nodo sucesor = n.Der;
            while (sucesor.Izq != null) sucesor = sucesor.Izq;
            n.Dato = sucesor.Dato;
            bool aux = false;
            n.Der = EliminarRec(n.Der, sucesor.Dato.Guia, ref aux);
        }
        return n;
    }
}
