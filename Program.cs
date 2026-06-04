using System;

internal class Program
{
    private static Robot[] robots = new Robot[50]; 
    private static Random rand = new Random();

    private static void Main(string[] args)
    {
        int eleccion;
        do
        {
            eleccion = Menu();

            switch (eleccion)
            {
                case 1:
                    GenerarRobot();
                    break;
                case 2:
                    RenombrarRobot();
                    break;
                case 3:
                    VerRobotPorPosicion();
                    break;
                case 4:
                    EliminarRobot();
                    break;
                case 5:
                    ListarRobots();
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
            Console.WriteLine("--- MENU ---");
            Console.WriteLine("1. Generar robot");
            Console.WriteLine("2. Renombrar robot (Restablecer)");
            Console.WriteLine("3. Ver robot por posicion");
            Console.WriteLine("4. Eliminar robot");
            Console.WriteLine("5. Listar todos los robots");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opcion: ");
            
            if (!int.TryParse(Console.ReadLine(), out opcion)) 
                opcion = 0;

        } while (opcion < 1 || opcion > 6);

        return opcion;
    }

    public static string GenerarNombreUnico()
    {
        string letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string nombreGenerado;
        bool esDuplicado;

        do
        {
            esDuplicado = false;
            char letra1 = letras[rand.Next(0, letras.Length)];
            char letra2 = letras[rand.Next(0, letras.Length)];
            int digitos = rand.Next(100, 1000); 

            nombreGenerado = $"{letra1}{letra2}{digitos}";

            for (int i = 0; i < robots.Length; i++)
            {
                if (robots[i] != null && robots[i].Nombre == nombreGenerado)
                {
                    esDuplicado = true;
                    break;
                }
            }
        } while (esDuplicado);

        return nombreGenerado;
    }

    public static void GenerarRobot()
    {
        int posicionLibre = -1;
        for (int i = 0; i < robots.Length; i++)
        {
            if (robots[i] == null)
            {
                posicionLibre = i;
                break;
            }
        }

        if (posicionLibre == -1)
        {
            Console.WriteLine("La fabrica esta llena, no se pueden construir mas robots.");
            return;
        }

        Console.WriteLine("Seleccione el modelo de robot: 1. R2D2 | 2. C3PO | 3. BBB");
        string opcionModelo = Console.ReadLine();
        string modeloAsignado = "";

        if (opcionModelo == "1") modeloAsignado = "R2D2";
        else if (opcionModelo == "2") modeloAsignado = "C3PO";
        else if (opcionModelo == "3") modeloAsignado = "BBB";
        else
        {
            Console.WriteLine("Modelo no valido. Operacion cancelada.");
            return;
        }

        Robot nuevoRobot = new Robot();
        nuevoRobot.Nombre = GenerarNombreUnico();
        nuevoRobot.Modelo = modeloAsignado;

        robots[posicionLibre] = nuevoRobot;
        Console.WriteLine($"Robot generado con exito en la posicion {posicionLibre}. Nombre: {nuevoRobot.Nombre}, Modelo: {nuevoRobot.Modelo}");
    }

    public static void ListarRobots()
    {
        Console.WriteLine("--- Lista de Robots en la Fabrica ---");
        bool algunRobot = false;

        for (int i = 0; i < robots.Length; i++)
        {
            if (robots[i] != null)
            {
                Console.WriteLine($"Posicion {i} -> Nombre: {robots[i].Nombre}, Modelo: {robots[i].Modelo}");
                algunRobot = true;
            }
        }

        if (!algunRobot) Console.WriteLine("No hay ningun robot en la fabrica.");
    }

    public static void RenombrarRobot()
    {
        Console.Write("Ingrese la posicion del robot que desea restablecer de fabrica: ");
        if (int.TryParse(Console.ReadLine(), out int posicion))
        {
            if (posicion >= 0 && posicion < robots.Length && robots[posicion] != null)
            {
                string antiguoNombre = robots[posicion].Nombre;
                robots[posicion].Nombre = GenerarNombreUnico();
                Console.WriteLine($"Robot restablecido. Antiguo: {antiguoNombre} -> Nuevo Nombre: {robots[posicion].Nombre}");
            }
            else
            {
                Console.WriteLine("Posicion vacia o invalida.");
            }
        }
    }

    public static void VerRobotPorPosicion()
    {
        Console.Write("Ingrese la posicion del robot que desea ver: ");
        if (int.TryParse(Console.ReadLine(), out int posicion))
        {
            if (posicion >= 0 && posicion < robots.Length && robots[posicion] != null)
            {
                Console.WriteLine($"[POSICION {posicion}] Nombre: {robots[posicion].Nombre}, Modelo: {robots[posicion].Modelo}");
            }
            else
            {
                Console.WriteLine("No hay ningun robot en esa posicion.");
            }
        }
    }

    public static void EliminarRobot()
    {
        Console.Write("Ingrese la posicion del robot que desea eliminar: ");
        if (int.TryParse(Console.ReadLine(), out int posicion))
        {
            if (posicion >= 0 && posicion < robots.Length && robots[posicion] != null)
            {
                robots[posicion] = null;
                Console.WriteLine("Robot eliminado de la fabrica correctamente.");
            }
            else
            {
                Console.WriteLine("Posicion invalida o ya vacia.");
            }
        }
    }
}

internal class Robot
{
    public string Nombre { get; set; }
    public string Modelo { get; set; }
}
