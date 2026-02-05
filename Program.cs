internal class Program
{
    private static void Main(string[] args)
    {

        int eleccion;
        List<Robot> robots = new List<Robot>();

        do
        {
            eleccion = Menu();

            switch (eleccion)
            {
                case 1:
                    GenerarRobot(robots);
                    break;

                case 2:
                    RenombrarRobot(robots);
                    break;

                case 3:
                    VerRobotPorLista(robots);
                    break;

                case 4:
                    EliminarRobot(robots);
                    break;

                case 5:
                    ListarRobots(robots);
                    break;

                case 6:
                    Console.WriteLine("Saliendo del programa...");
                    break;
            }

        } while (eleccion != 6);
    }

    public static int Menu()
    {
        int opcion;

        do
        {
            Console.WriteLine("--- MENÚ ---");
            Console.WriteLine("1. Generar robot");
            Console.WriteLine("2. Renombrar robot");
            Console.WriteLine("3. Ver robot por lista");
            Console.WriteLine("4. Eliminar robot");
            Console.WriteLine("5. Listar todos los robots");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = Convert.ToInt32(Console.ReadLine());

        } while (opcion < 1 || opcion > 6);

        return opcion;
    }

    public static void GenerarRobot(List<Robot> robots)
    {
        var rand = new Random();
        Robot nuevoRobot = new Robot();

        System.Console.WriteLine("Ingrese el nombre del robot: ");
        nuevoRobot.Nombre = Console.ReadLine();
        nuevoRobot.Nombre = nuevoRobot.Nombre + rand.Next(1, 10).ToString() + rand.Next(1, 10).ToString() + rand.Next(1, 10).ToString();
        System.Console.WriteLine("Ingrese el modelo del robot: ");
        nuevoRobot.modelo = Console.ReadLine();
        robots.Add(nuevoRobot);

        Console.WriteLine($"Robot generado con nombre: {nuevoRobot.Nombre} y modelo: {nuevoRobot.modelo}");
    }

    public static void ListarRobots(List<Robot> robots)
    {
        Console.WriteLine("--- Lista de Robots ---");
        foreach (var robot in robots)
        {
            Console.WriteLine($"Nombre: {robot.Nombre}, Modelo: {robot.modelo}");
        }
    }

    public static void RenombrarRobot(List<Robot> robots)
    {
        System.Console.WriteLine("Ingrese la posicion del robot que desea renombrar: ");
        int posicion = Convert.ToInt32(Console.ReadLine());

        if (posicion >= 0 && posicion < robots.Count)
        {
            System.Console.WriteLine("Ingrese el nuevo nombre del robot: ");
            robots[posicion].Nombre = Console.ReadLine();
            robots[posicion].Nombre = robots[posicion].Nombre + new Random().Next(1, 10).ToString() + new Random().Next(1, 10).ToString() + new Random().Next(1, 10).ToString();
            System.Console.WriteLine("Robot renombrado correctamente.");
        }
        else
        {
            System.Console.WriteLine("Posición inválida.");
        }
    }

    public static void VerRobotPorLista(List<Robot> robots)
    {
        System.Console.WriteLine("Ingrese la posicion del robot que desea ver: ");
        int posicion = Convert.ToInt32(Console.ReadLine());

        if (posicion >= 0 && posicion < robots.Count)
        {
            Console.WriteLine($"Nombre: {robots[posicion].Nombre}, Modelo: {robots[posicion].modelo}");
        }
        else
        {
            System.Console.WriteLine("Posición inválida.");
        }
    }

    public static void EliminarRobot(List<Robot> robots)
    {
        System.Console.WriteLine("Ingrese la posicion del robot que desea eliminar: ");
        int posicion = Convert.ToInt32(Console.ReadLine());

        if (posicion >= 0 && posicion < robots.Count)
        {
            robots.RemoveAt(posicion);
            System.Console.WriteLine("Robot eliminado correctamente.");
        }
        else
        {
            System.Console.WriteLine("Posición inválida.");
        }
    }
}

internal class Robot
{
    public string Nombre { get; set; }
    public string modelo { get; set; }
}