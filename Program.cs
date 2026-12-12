namespace GestorTareas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<(string Nombre, int Prioridad, bool Hecha)> tareas = new();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\n=== GESTOR DE TAREAS ===");
                Console.WriteLine("1. Agregar tarea");
                Console.WriteLine("2. Listar tareas");
                Console.WriteLine("3. Marcar como hecha");
                Console.WriteLine("4. Eliminar tarea");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese el nombre de la tarea: ");
                        string nombre = Console.ReadLine() ?? string.Empty;
                        if (string.IsNullOrWhiteSpace(nombre))
                        {
                            Console.WriteLine("El nombre de la tarea no puede estar vacío.");
                            break;
                        }
                        Console.Write("Ingrese la prioridad (1 = Alta, 2 = Media, 3 = Baja): ");
                        if (!int.TryParse(Console.ReadLine(), out int prioridad) || prioridad < 1 || prioridad > 3)
                        {
                            Console.WriteLine("Prioridad no válida. Debe ser 1, 2 o 3.");
                            break;
                        }
                        string nombreLimpio = nombre.Trim();
                        tareas.Add((nombreLimpio, prioridad, false));
                        Console.WriteLine($"Tarea '{nombreLimpio}' agregada con prioridad {prioridad} y estado pendiente.");
                        break;
                    case "2":
                        if (tareas.Count == 0)
                        {
                            Console.WriteLine("No hay tareas registradas.");
                            break;
                        }
                        var ordenadas = tareas
                            .Select((t, idx) => new { Numero = idx + 1, t.Nombre, t.Prioridad, t.Hecha })
                            .OrderBy(t => t.Prioridad)
                            .ToList();
                        Console.WriteLine("\n--- LISTA DE TAREAS (ORDENADAS POR PRIORIDAD) ---");
                        foreach (var item in ordenadas)
                        {
                            string estado = item.Hecha ? "[X] Hecha" : "[ ] Pendiente";
                            Console.WriteLine($"{item.Numero}. [Prioridad {item.Prioridad}] {item.Nombre} - {estado}");
                        }
                        break;
                    case "3":
                        if (tareas.Count == 0)
                        {
                            Console.WriteLine("No hay tareas registradas para marcar.");
                            break;
                        }
                        Console.Write($"Ingrese el número de tarea a marcar como hecha (1 a {tareas.Count}): ");
                        if (!int.TryParse(Console.ReadLine(), out int numHecha) || numHecha < 1 || numHecha > tareas.Count)
                        {
                            Console.WriteLine("Número de tarea no válido.");
                            break;
                        }
                        var tareaActual = tareas[numHecha - 1];
                        tareas[numHecha - 1] = (tareaActual.Nombre, tareaActual.Prioridad, true);
                        Console.WriteLine($"Tarea '{tareaActual.Nombre}' marcada como hecha.");
                        break;
                    case "4":
                        if (tareas.Count == 0)
                        {
                            Console.WriteLine("No hay tareas registradas para eliminar.");
                            break;
                        }
                        Console.Write($"Ingrese el número de tarea a eliminar (1 a {tareas.Count}): ");
                        if (!int.TryParse(Console.ReadLine(), out int numEliminar) || numEliminar < 1 || numEliminar > tareas.Count)
                        {
                            Console.WriteLine("Número de tarea no válido.");
                            break;
                        }
                        string nombreEliminada = tareas[numEliminar - 1].Nombre;
                        tareas.RemoveAt(numEliminar - 1);
                        Console.WriteLine($"Tarea '{nombreEliminada}' eliminada correctamente.");
                        break;
                    case "5":
                        salir = true;
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }
    }
}
