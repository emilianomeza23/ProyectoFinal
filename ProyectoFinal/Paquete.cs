namespace RutasLogisticas;

/// <summary>TDA Paquete: unidad básica de envío.</summary>
public class Paquete
{
    public int Guia { get; }
    public string Destinatario { get; }
    public double Peso { get; }
    public int CodigoPostal { get; }
    public int Urgencia { get; }          // 0 = Express, 1 = Estándar
    public string Destino { get; }        // nombre del nodo de domicilio en el grafo
    public string Estado { get; set; } = "Registrado";

    public Paquete(int guia, string destinatario, double peso, int codigoPostal, int urgencia, string destino)
    {
        if (peso <= 0) throw new ArgumentException("El peso debe ser positivo.");
        if (urgencia != 0 && urgencia != 1) throw new ArgumentException("Urgencia inválida.");
        Guia = guia;
        Destinatario = destinatario;
        Peso = peso;
        CodigoPostal = codigoPostal;
        Urgencia = urgencia;
        Destino = destino;
    }

    public override string ToString() =>
        $"Guia {Guia} | {Destinatario} | {Peso:F1} kg | CP {CodigoPostal} | " +
        $"{(Urgencia == 0 ? "EXPRESS" : "ESTANDAR")} | {Destino} | {Estado}";
}
