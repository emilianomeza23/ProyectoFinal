namespace RutasLogisticas;

/// <summary>Nodo de la lista enlazada de adyacencia: una conexión vial hacia otro nodo.</summary>
public class Arista
{
    public int Destino { get; }
    public double Peso { get; }          // distancia en km (o tiempo)
    public Arista? Siguiente { get; set; }

    public Arista(int destino, double peso, Arista? siguiente)
    {
        if (peso < 0) throw new ArgumentException("Dijkstra no admite pesos negativos.");
        Destino = destino;
        Peso = peso;
        Siguiente = siguiente;
    }
}
