namespace RutasLogisticas;

public class Operacion
{
    public string Tipo { get; }          // "REGISTRO" o "DESPACHO"
    public Paquete Paquete { get; }
    public DateTime Fecha { get; }

    public Operacion(string tipo, Paquete paquete)
    {
        Tipo = tipo;
        Paquete = paquete;
        Fecha = DateTime.Now;
    }

    public override string ToString() => $"[{Fecha:HH:mm:ss}] {Tipo} -> Guia {Paquete.Guia}";
}

/// <summary>Pila enlazada (LIFO) para historial de auditoría y operaciones revertibles. Push/Pop: O(1).</summary>
public class Pila
{
    private class Nodo
    {
        public Operacion Dato;
        public Nodo? Siguiente;
        public Nodo(Operacion dato, Nodo? siguiente) { Dato = dato; Siguiente = siguiente; }
    }

    private Nodo? _tope;
    public int Tamano { get; private set; }
    public bool EstaVacia => _tope == null;

    public void Push(Operacion op) { _tope = new Nodo(op, _tope); Tamano++; }

    public Operacion Pop()
    {
        if (_tope == null) throw new InvalidOperationException("La pila de auditoría está vacía.");
        Operacion op = _tope.Dato;
        _tope = _tope.Siguiente;
        Tamano--;
        return op;
    }

    public Operacion Peek()
    {
        if (_tope == null) throw new InvalidOperationException("La pila de auditoría está vacía.");
        return _tope.Dato;
    }

    public void MostrarHistorial()
    {
        for (Nodo? n = _tope; n != null; n = n.Siguiente) Console.WriteLine("  " + n.Dato);
    }
}
