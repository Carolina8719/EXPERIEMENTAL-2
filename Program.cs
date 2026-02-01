using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace SistemaAsientosParque
{
    // Clase que representa a un visitante
    public class Visitante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime HoraLlegada { get; set; }
        public int NumeroAsiento { get; set; }

        public Visitante(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
            HoraLlegada = DateTime.Now;
            NumeroAsiento = -1; // Sin asiento asignado
        }

        public override string ToString()
        {
            if (NumeroAsiento == -1)
                return $"ID: {Id} | Nombre: {Nombre} | Hora: {HoraLlegada:HH:mm:ss} | Estado: En cola";
            else
                return $"ID: {Id} | Nombre: {Nombre} | Asiento: {NumeroAsiento} | Hora: {HoraLlegada:HH:mm:ss}";
        }
    }

    // Clase que representa un asiento
    public class Asiento
    {
        public int Numero { get; set; }
        public bool EstaOcupado { get; set; }
        public Visitante VisitanteAsignado { get; set; }

        public Asiento(int numero)
        {
            Numero = numero;
            EstaOcupado = false;
            VisitanteAsignado = null;
        }

        public void AsignarVisitante(Visitante visitante)
        {
            EstaOcupado = true;
            VisitanteAsignado = visitante;
            visitante.NumeroAsiento = Numero;
        }

        public void Liberar()
        {
            EstaOcupado = false;
            VisitanteAsignado = null;
        }
    }

    // Clase principal que maneja la atracción
    public class AtraccionParque
    {
        private const int CAPACIDAD_MAXIMA = 30;
        private Queue<Visitante> colaEspera;
        private List<Asiento> asientos;
        private List<Visitante> historialVisitantes;
        private int contadorVisitantes;

        public AtraccionParque()
        {
            colaEspera = new Queue<Visitante>();
            asientos = new List<Asiento>();
            historialVisitantes = new List<Visitante>();
            contadorVisitantes = 0;

            // Inicializar los 30 asientos
            for (int i = 1; i <= CAPACIDAD_MAXIMA; i++)
            {
                asientos.Add(new Asiento(i));
            }
        }

        // Agregar visitante a la cola
        public void AgregarVisitante(string nombre)
        {
            contadorVisitantes++;
            Visitante nuevoVisitante = new Visitante(contadorVisitantes, nombre);
            colaEspera.Enqueue(nuevoVisitante);
            Console.WriteLine($"\n✓ Visitante '{nombre}' agregado a la cola (ID: {contadorVisitantes})");
        }

        // Asignar asientos desde la cola
        public void AsignarAsientos()
        {
            if (colaEspera.Count == 0)
            {
                Console.WriteLine("\n⚠ No hay visitantes en la cola de espera.");
                return;
            }

            int asientosDisponibles = asientos.Count(a => !a.EstaOcupado);
            if (asientosDisponibles == 0)
            {
                Console.WriteLine("\n⚠ Todos los asientos están ocupados. La atracción está llena.");
                return;
            }

            Console.WriteLine("\n--- ASIGNANDO ASIENTOS ---");
            int asignados = 0;

            while (colaEspera.Count > 0 && asientosDisponibles > 0)
            {
                Visitante visitante = colaEspera.Dequeue();
                Asiento asientoLibre = asientos.FirstOrDefault(a => !a.EstaOcupado);

                if (asientoLibre != null)
                {
                    asientoLibre.AsignarVisitante(visitante);
                    historialVisitantes.Add(visitante);
                    Console.WriteLine($"  → {visitante.Nombre} asignado al asiento {asientoLibre.Numero}");
                    asignados++;
                    asientosDisponibles--;
                }
            }

            Console.WriteLine($"\n✓ Total asignados: {asignados}");
            Console.WriteLine($"  Asientos ocupados: {CAPACIDAD_MAXIMA - asientosDisponibles}/{CAPACIDAD_MAXIMA}");
            Console.WriteLine($"  Personas en cola: {colaEspera.Count}");

            if (asientosDisponibles == 0)
            {
                Console.WriteLine("\n🎉 ¡ATRACCIÓN COMPLETA! Todos los asientos vendidos.");
            }
        }

        // Liberar todos los asientos (reiniciar atracción)
        public void LiberarAsientos()
        {
            foreach (var asiento in asientos)
            {
                asiento.Liberar();
            }
            Console.WriteLine("\n✓ Todos los asientos han sido liberados. Atracción lista para nuevo ciclo.");
        }

        // Mostrar cola de espera
        public void MostrarColaEspera()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              COLA DE ESPERA - ORDEN DE LLEGADA                 ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");

            if (colaEspera.Count == 0)
            {
                Console.WriteLine("  [VACÍA] No hay personas esperando.");
            }
            else
            {
                Console.WriteLine($"  Total en cola: {colaEspera.Count} personas\n");
                int posicion = 1;
                foreach (var visitante in colaEspera)
                {
                    Console.WriteLine($"  {posicion}. {visitante}");
                    posicion++;
                }
            }
        }

        // Mostrar estado de asientos
        public void MostrarEstadoAsientos()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                   ESTADO DE ASIENTOS                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");

            int ocupados = asientos.Count(a => a.EstaOcupado);
            int disponibles = CAPACIDAD_MAXIMA - ocupados;

            Console.WriteLine($"  Ocupados: {ocupados}/{CAPACIDAD_MAXIMA} | Disponibles: {disponibles}");
            Console.WriteLine("\n  Distribución:");

            for (int i = 0; i < asientos.Count; i += 10)
            {
                Console.Write("  ");
                for (int j = i; j < i + 10 && j < asientos.Count; j++)
                {
                    if (asientos[j].EstaOcupado)
                        Console.Write("[■] ");
                    else
                        Console.Write("[□] ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n  Leyenda: [■] Ocupado  [□] Disponible");
        }

        // Mostrar asientos ocupados con detalles
        public void MostrarAsientosOcupados()
        {
            var ocupados = asientos.Where(a => a.EstaOcupado).ToList();

            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              ASIENTOS OCUPADOS - DETALLES                      ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");

            if (ocupados.Count == 0)
            {
                Console.WriteLine("  [VACÍO] No hay asientos ocupados.");
            }
            else
            {
                Console.WriteLine($"  Total: {ocupados.Count} asientos ocupados\n");
                foreach (var asiento in ocupados)
                {
                    Console.WriteLine($"  Asiento {asiento.Numero:D2}: {asiento.VisitanteAsignado.Nombre} (ID: {asiento.VisitanteAsignado.Id})");
                }
            }
        }

        // Mostrar historial completo
        public void MostrarHistorial()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              HISTORIAL DE VISITANTES                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");

            if (historialVisitantes.Count == 0)
            {
                Console.WriteLine("  [VACÍO] No hay historial registrado.");
            }
            else
            {
                Console.WriteLine($"  Total visitantes atendidos: {historialVisitantes.Count}\n");
                foreach (var visitante in historialVisitantes)
                {
                    Console.WriteLine($"  {visitante}");
                }
            }
        }

        // Análisis de complejidad temporal
        public void AnalizarComplejidadTemporal()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          ANÁLISIS DE COMPLEJIDAD TEMPORAL                      ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");

            // Prueba de rendimiento: Agregar visitantes
            Stopwatch sw = new Stopwatch();
            Queue<Visitante> colaTemp = new Queue<Visitante>();

            sw.Start();
            for (int i = 1; i <= 1000; i++)
            {
                colaTemp.Enqueue(new Visitante(i, $"Visitante_{i}"));
            }
            sw.Stop();

            Console.WriteLine("\n  Operación: Enqueue (Agregar a la cola)");
            Console.WriteLine($"  Elementos: 1000");
            Console.WriteLine($"  Tiempo: {sw.ElapsedTicks} ticks ({sw.Elapsed.TotalMilliseconds:F4} ms)");
            Console.WriteLine($"  Complejidad: O(1) por operación");

            // Prueba de rendimiento: Remover visitantes
            sw.Restart();
            while (colaTemp.Count > 0)
            {
                colaTemp.Dequeue();
            }
            sw.Stop();

            Console.WriteLine("\n  Operación: Dequeue (Remover de la cola)");
            Console.WriteLine($"  Elementos: 1000");
            Console.WriteLine($"  Tiempo: {sw.ElapsedTicks} ticks ({sw.Elapsed.TotalMilliseconds:F4} ms)");
            Console.WriteLine($"  Complejidad: O(1) por operación");

            Console.WriteLine("\n  CONCLUSIÓN:");
            Console.WriteLine("  ✓ La cola (Queue) mantiene complejidad O(1) constante");
            Console.WriteLine("  ✓ Ideal para sistema FIFO (First In, First Out)");
            Console.WriteLine("  ✓ Rendimiento óptimo incluso con muchos elementos");
        }

        public int ObtenerPersonasEnCola()
        {
            return colaEspera.Count;
        }

        public int ObtenerAsientosDisponibles()
        {
            return asientos.Count(a => !a.EstaOcupado);
        }
    }

    // Programa principal
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            AtraccionParque atraccion = new AtraccionParque();
            bool continuar = true;

            MostrarBanner();

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("\n📝 Ingrese el nombre del visitante: ");
                        string nombre = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(nombre))
                        {
                            atraccion.AgregarVisitante(nombre);
                        }
                        else
                        {
                            Console.WriteLine("⚠ Nombre inválido.");
                        }
                        break;

                    case "2":
                        atraccion.AsignarAsientos();
                        break;

                    case "3":
                        atraccion.MostrarColaEspera();
                        break;

                    case "4":
                        atraccion.MostrarEstadoAsientos();
                        break;

                    case "5":
                        atraccion.MostrarAsientosOcupados();
                        break;

                    case "6":
                        atraccion.MostrarHistorial();
                        break;

                    case "7":
                        atraccion.LiberarAsientos();
                        break;

                    case "8":
                        atraccion.AnalizarComplejidadTemporal();
                        break;

                    case "9":
                        CargarDatosPrueba(atraccion);
                        break;

                    case "0":
                        Console.WriteLine("\n👋 ¡Gracias por usar el sistema! Hasta pronto.");
                        continuar = false;
                        break;

                    default:
                        Console.WriteLine("\n⚠ Opción no válida. Intente nuevamente.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\n--- Presione cualquier tecla para continuar ---");
                    Console.ReadKey();
                    Console.Clear();
                    MostrarBanner();
                }
            }
        }

        static void MostrarBanner()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     SISTEMA DE ASIGNACIÓN DE ASIENTOS - PARQUE DIVERSIONES     ║");
            Console.WriteLine("║              Estructura de Datos: Cola (Queue)                 ║");
            Console.WriteLine("║                 Universidad Estatal Amazónica                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");
        }

        static void MostrarMenu()
        {
            Console.WriteLine("\n┌─────────────────── MENÚ PRINCIPAL ───────────────────┐");
            Console.WriteLine("│  1. Agregar visitante a la cola                      │");
            Console.WriteLine("│  2. Asignar asientos (procesar cola)                 │");
            Console.WriteLine("│  3. Ver cola de espera                               │");
            Console.WriteLine("│  4. Ver estado de asientos                           │");
            Console.WriteLine("│  5. Ver asientos ocupados (con detalles)             │");
            Console.WriteLine("│  6. Ver historial de visitantes                      │");
            Console.WriteLine("│  7. Liberar todos los asientos (reiniciar)           │");
            Console.WriteLine("│  8. Análisis de complejidad temporal                 │");
            Console.WriteLine("│  9. Cargar datos de prueba (demo)                    │");
            Console.WriteLine("│  0. Salir                                            │");
            Console.WriteLine("└──────────────────────────────────────────────────────┘");
            Console.Write("\n➤ Seleccione una opción: ");
        }

        static void CargarDatosPrueba(AtraccionParque atraccion)
        {
            Console.WriteLine("\n⏳ Cargando datos de prueba...");
            string[] nombres = {
                "Juan Pérez", "María García", "Carlos López", "Ana Martínez",
                "Luis Rodríguez", "Carmen Fernández", "José González",
                "Isabel Sánchez", "Miguel Torres", "Laura Ramírez",
                "Pedro Flores", "Sofía Castro", "Diego Morales", "Elena Ortiz",
                "Javier Ruiz", "Patricia Jiménez", "Fernando Álvarez",
                "Raquel Romero", "Alberto Navarro", "Cristina Gutiérrez"
            };

            foreach (var nombre in nombres)
            {
                atraccion.AgregarVisitante(nombre);
                System.Threading.Thread.Sleep(50); // Simular tiempo de llegada
            }

            Console.WriteLine($"\n✓ {nombres.Length} visitantes agregados a la cola.");
            Console.WriteLine("  Use la opción 2 para asignar asientos.");
        }
    }
}