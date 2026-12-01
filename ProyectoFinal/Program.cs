using RutasLogisticas;

Grafo red = new Grafo();
int almacen = red.AgregarNodo("Almacen Central");
int norte = red.AgregarNodo("Acopio Norte");
int sur = red.AgregarNodo("Acopio Sur");
int d1 = red.AgregarNodo("Domicilio 1");
int d2 = red.AgregarNodo("Domicilio 2");
int d3 = red.AgregarNodo("Domicilio 3");
red.AgregarArista(almacen, norte, 12);
red.AgregarArista(almacen, sur, 8);
red.AgregarArista(norte, d1, 5);
red.AgregarArista(norte, sur, 3);
red.AgregarArista(sur, d2, 7);
red.AgregarArista(d1, d3, 4);
red.AgregarArista(d2, d3, 6);

ColaPrioridadPaquetes cola = new ColaPrioridadPaquetes();
Pila auditoria = new Pila();
ABB indice = new ABB();
int siguienteGuia = 1001;

void Registrar(string nombre, double peso, int cp, int urgencia, string destino)
{
    Paquete p = new Paquete(siguienteGuia++, nombre, peso, cp, urgencia, destino);
    indice.Insertar(p);
    cola.Insertar(p);
    auditoria.Push(new Operacion("REGISTRO", p));
    Console.WriteLine("Registrado: " + p);
}

string LeerTexto(string msg) { Console.Write(msg); return Console.ReadLine() ?? ""; }

int LeerEntero(string msg)
{
    while (true)
    {
        Console.Write(msg);
        if (int.TryParse(Console.ReadLine(), out int v)) return v;
        Console.WriteLine("Entrada inválida, intenta de nuevo.");
    }
}

double LeerDecimal(string msg)
{
    while (true)
    {
        Console.Write(msg);
        if (double.TryParse(Console.ReadLine(), out double v) && v > 0) return v;
        Console.WriteLine("Entrada inválida, intenta de nuevo.");
    }
}

void MostrarRuta(Paquete p)
{
    int destino = red.BuscarIndice(p.Destino);
    if (destino == -1) { Console.WriteLine("El destino no existe en la red."); return; }
    ResultadoDijkstra r = Dijkstra.Calcular(red, almacen);
    string dist = double.IsPositiveInfinity(r.Distancias[destino]) ? "inf" : r.Distancias[destino].ToString();
    Console.WriteLine($"Hoja de ruta: {Dijkstra.ReconstruirRuta(red, r, destino)}  ({dist} km)");
}

// Datos de ejemplo
Registrar("Ana Lopez", 2.5, 25700, 1, "Domicilio 1");
Registrar("Luis Perez", 10.0, 25710, 0, "Domicilio 2");
Registrar("Marta Ruiz", 1.2, 25720, 1, "Domicilio 3");

bool salir = false;
while (!salir)
{
    Console.WriteLine("\n===== SISTEMA DE LOGISTICA Y RUTEO =====");
    Console.WriteLine("1) Registrar paquete   2) Despachar siguiente   3) Buscar por guia");
    Console.WriteLine("4) Ver ruta de un paquete   5) Deshacer ultima operacion");
    Console.WriteLine("6) Ver historial   7) Traza de Dijkstra   8) Benchmark   0) Salir");
    int op = LeerEntero("Opcion: ");
    try
    {
        switch (op)
        {
            case 1:
                string nombre = LeerTexto("Destinatario: ");
                double peso = LeerDecimal("Peso (kg): ");
                int cp = LeerEntero("Codigo postal: ");
                int urg = LeerEntero("Urgencia (0 = express, 1 = estandar): ");
                int dom = LeerEntero("Domicilio (1-3): ");
                Registrar(nombre, peso, cp, urg, "Domicilio " + dom);
                break;
            case 2:
                Paquete? sig = null;
                while (!cola.EstaVacia && sig == null)
                {
                    Paquete cand = cola.ExtraerMin();
                    if (cand.Estado == "Registrado") sig = cand;   // omite cancelados
                }
                if (sig == null) { Console.WriteLine("No hay paquetes pendientes."); break; }
                sig.Estado = "Despachado";
                auditoria.Push(new Operacion("DESPACHO", sig));
                Console.WriteLine("Despachado: " + sig);
                MostrarRuta(sig);
                break;
            case 3:
                Paquete? hallado = indice.Buscar(LeerEntero("Guia: "));
                Console.WriteLine(hallado == null ? "No encontrado." : hallado.ToString());
                break;
            case 4:
                Paquete? pr = indice.Buscar(LeerEntero("Guia: "));
                if (pr == null) Console.WriteLine("No encontrado."); else MostrarRuta(pr);
                break;
            case 5:
                if (auditoria.EstaVacia) { Console.WriteLine("Nada que deshacer."); break; }
                Operacion ult = auditoria.Pop();
                if (ult.Tipo == "DESPACHO")
                {
                    ult.Paquete.Estado = "Registrado";
                    cola.Insertar(ult.Paquete);
                    Console.WriteLine("Despacho revertido: " + ult.Paquete);
                }
                else
                {
                    ult.Paquete.Estado = "Cancelado";
                    Console.WriteLine("Registro revertido (cancelado): " + ult.Paquete);
                }
                break;
            case 6:
                Console.WriteLine("Historial (mas reciente primero):");
                auditoria.MostrarHistorial();
                break;
            case 7:
                Dijkstra.Calcular(red, almacen, mostrarTraza: true);
                break;
            case 8:
                Benchmark.Ejecutar();
                break;
            case 0:
                salir = true;
                break;
            default:
                Console.WriteLine("Opcion no valida.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}
