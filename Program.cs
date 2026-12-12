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
                        Console.WriteLine("Opción 1: Pendiente.");
                        break;
                    case "2":
                        Console.WriteLine("Opción 2: Pendiente.");
                        break;
                    case "3":
                        Console.WriteLine("Opción 3: Pendiente.");
                        break;
                    case "4":
                        Console.WriteLine("Opción 4: Pendiente.");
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
