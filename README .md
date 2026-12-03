# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

Proyecto Integrador · Ingeniería Informática, III semestre
Tecnológico Nacional de México · Instituto Tecnológico Superior de Monclova
Asignaturas: **Estructura de Datos (AED-1026)** y **Fundamentos de Sistemas de Información (IFE-1015)**
Periodo: agosto – diciembre 2026

## Integrantes

| Integrante | Rol |
|---|---|
| Leonardo Emiliano Meza Mancha | A – Arquitectura, algoritmos de ruteo y gestión |
| Ángel Daniel Muñiz Esparza | B – Gestión de datos, despacho y aseguramiento de calidad |

Docentes: M.C. Rubén M. Riojas Rodríguez (Estructura de Datos) · Ing. Mayela del C. Valadez Zamarrón (Fundamentos de Sistemas de Información)

## Descripción

Aplicación de consola en C# que administra envíos de paquetería: registra paquetes, los despacha por prioridad (express antes que estándar), guarda un historial de auditoría con operaciones reversibles, indexa los paquetes por número de guía y calcula la ruta de menor distancia desde el almacén hasta el domicilio de entrega.

**Todas las estructuras de datos están programadas desde cero**, usando solo arreglos y nodos enlazados (sin `List`, `Dictionary` ni otras colecciones nativas).

## Requerimientos

- [.NET SDK 8.0 o superior](https://dotnet.microsoft.com/download) (probado con .NET 8 y .NET 9)
- Visual Studio 2022 o superior (opcional) o cualquier terminal con `dotnet`
- No requiere paquetes externos ni conexión a internet

## Compilación y ejecución

Desde la raíz del repositorio:

```bash
cd ProyectoFinal
dotnet build -c Release
dotnet run -c Release
```

O en Visual Studio: abrir la solución y presionar **Ctrl + F5**.

> Para el benchmark (opción 8) se recomienda ejecutar en **Release**; en Debug los tiempos absolutos son mayores.

## Uso del menú

| Opción | Función |
|---|---|
| 1 | Registrar paquete (destinatario, peso, código postal, urgencia, domicilio 1–3) |
| 2 | Despachar el siguiente paquete (muestra la hoja de ruta) |
| 3 | Buscar paquete por número de guía |
| 4 | Ver la ruta óptima de un paquete |
| 5 | Deshacer la última operación (registro o despacho) |
| 6 | Ver historial de auditoría |
| 7 | Traza paso a paso del algoritmo de Dijkstra |
| 8 | Benchmark de ordenamiento y búsqueda (guarda `resultados_benchmark.csv`) |
| 0 | Salir |

El sistema inicia con tres paquetes de ejemplo (guías 1001–1003) y una red de seis nodos.

## Arquitectura

Los archivos `.cs` están dentro de la carpeta `ProyectoFinal/`.

| Archivo | Contenido |
|---|---|
| `Program.cs` | Menú de consola y red logística de ejemplo |
| `Paquete.cs` | TDA Paquete con validaciones |
| `Pila.cs` | Pila enlazada (`Operacion` + `Pila`) para la auditoría |
| `ColaPrioridadPaquetes.cs` | Cola de prioridad (montículo binario) de despacho |
| `ABB.cs` | Árbol binario de búsqueda: índice por guía |
| `Grafo.cs`, `Arista.cs` | Grafo ponderado con listas de adyacencia |
| `MinHeap.cs` | Montículo mínimo de (nodo, distancia) para Dijkstra |
| `Dijkstra.cs` | Camino mínimo y reconstrucción recursiva de la ruta |
| `Ordenamiento.cs` | QuickSort 3 vías (pivote mediana de tres) e InsertionSort |
| `Benchmark.cs` | Banco de pruebas con 10,000, 50,000 y 100,000 elementos |

## Complejidad

| Estructura | Operación | Tiempo |
|---|---|---|
| Cola de prioridad / MinHeap | Insertar, extraer | O(log n) |
| Pila | Push, Pop | O(1) |
| ABB | Insertar, buscar, eliminar | O(log n) promedio, O(n) peor caso |
| Grafo (listas de adyacencia) | Espacio | O(V + E) |
| Dijkstra con heap | Camino mínimo | O((V + E) log V) |
| QuickSort 3 vías | Ordenar | O(n log n) promedio |
| InsertionSort | Ordenar | O(n²) |

## Resultados del benchmark

Semilla fija `Random(42)`; medición con `Stopwatch` (ejecución en Debug, .NET 9).

| n | QuickSort (ms) | InsertionSort (ms) | Búsqueda secuencial, 1,000 consultas (ms) | ABB, 1,000 consultas (ms) |
|---|---|---|---|---|
| 10,000 | 8.14 | 685.75 | 54.44 | 0.72 |
| 50,000 | 32.61 | 44,942.33 | 337.30 | 1.77 |
| 100,000 | 82.38 | 212,937.60 | 955.39 | 1.77 |

El análisis completo y las gráficas están en el documento técnico final (PDF).

## Pruebas

La suite `PruebasUnitarias.cs` contiene 26 pruebas (unitarias, de borde, de integración y de estrés) sobre las estructuras y algoritmos. Resultado de la última ejecución: **26 aprobadas, 0 fallidas**. El detalle está en `resultados_pruebas.txt`.

Como la suite tiene su propio `Main`, debe ejecutarse como un proyecto de consola separado (por ejemplo, una carpeta `Pruebas/` con su propio `.csproj` que referencie los archivos `.cs` de las estructuras, sin `Program.cs` ni `Benchmark.cs`). Si el proyecto principal tiene esa carpeta dentro, agrega esta línea en su `.csproj` para que no se compile dos veces:

```xml
<ItemGroup>
  <Compile Remove="Pruebas/**" />
</ItemGroup>
```

## Documentación

El documento técnico final (PDF) incluye viabilidad, costo/beneficio, matriz de riesgos, cronograma de Gantt, catálogo de requerimientos, diagramas UML de casos de uso y clases, diseño de pruebas, justificación y análisis de complejidad de las estructuras, trazas de Dijkstra y ABB, y gráficas comparativas.

## Limitaciones conocidas

- El ABB no se balancea: si las guías se insertan en orden, su rendimiento baja a O(n). Mejora propuesta: árbol AVL.
- Los tiempos del benchmark son de una sola corrida en configuración Debug.
- Pendientes frente a la guía: entidades de flota vehicular, clientes y pedidos, y asignación de carga a vehículos.

## Video demostrativo

[Enlace al video en YouTube]
