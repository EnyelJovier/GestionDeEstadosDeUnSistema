
namespace SistemaSolicitudes
{
    class Program
    {
        static List<Solicitud> lista = new List<Solicitud>();
        static int contadorId = 1;

        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.WriteLine("   SISTEMA DE SOLICITUDES");
                Console.WriteLine("==============================\n");

                Console.WriteLine("1. Registrar solicitud");
                Console.WriteLine("2. Mostrar solicitudes");
                Console.WriteLine("3. Cambiar estado");
                Console.WriteLine("4. Buscar por ID");
                Console.WriteLine("5. Salir\n");

                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nEntrada inválida\n");
                    continue;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Registrar();
                        break;
                    case 2:
                        MostrarTodas();
                        break;
                    case 3:
                        CambiarEstado();
                        break;
                    case 4:
                        BuscarPorId();
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del sistema...\n");
                        break;
                    default:
                        Console.WriteLine("Opción inválida\n");
                        break;
                }

            } while (opcion != 5);
        }

        static void Registrar()
        {
            Console.WriteLine("----- REGISTRAR SOLICITUD -----\n");

            Solicitud s = new Solicitud();

            s.Id = contadorId++;

            Console.Write("Nombre del cliente: ");
            s.NombreCliente = Console.ReadLine();

            Console.Write("Descripción: ");
            s.Descripcion = Console.ReadLine();

            Console.WriteLine("Seleccione estado:");
            Console.WriteLine("1. Pendiente");
            Console.WriteLine("2. EnProceso");
            Console.WriteLine("3. Completada");
            Console.WriteLine("4. Cancelada");

            Console.Write("Opción: ");

            int opcionEstado;

            if (!int.TryParse(Console.ReadLine(), out opcionEstado) || opcionEstado < 1 || opcionEstado > 4)
            {
                Console.WriteLine("\nEstado inválido\n");
                return;
            }

            s.Estado = (EstadoSolicitud)opcionEstado;

            lista.Add(s);

            Console.WriteLine("\nSolicitud registrada correctamente\n");
        }

        static void MostrarTodas()
        {
            Console.WriteLine("----- LISTA DE SOLICITUDES -----\n");

            if (lista.Count == 0)
            {
                Console.WriteLine("No hay solicitudes registradas.");
                return;
            }

            for (int i = 0; i < lista.Count; i++)
            {
                lista[i].Mostrar();
            }
        }

        static void CambiarEstado()
        {
            Console.WriteLine("----- CAMBIAR ESTADO -----\n");

            Console.Write("Ingrese ID: ");
            int id;

            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("\nID inválido");
                return;
            }

            bool encontrado = false;

            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Id == id)
                {
                    Console.WriteLine("\nSeleccione nuevo estado:");
                    Console.WriteLine("1. Pendiente");
                    Console.WriteLine("2. EnProceso");
                    Console.WriteLine("3. Completada");
                    Console.WriteLine("4. Cancelada");

                    Console.Write("Opción: ");

                    int opcion;

                    if (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 4)
                    {
                        Console.WriteLine("\nEstado inválido");
                        return;
                    }

                    lista[i].Estado = (EstadoSolicitud)opcion;

                    Console.WriteLine("\nEstado actualizado correctamente");

                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("\nSolicitud no encontrada");
            }
        }

        static void BuscarPorId()
        {
            Console.WriteLine("----- BUSCAR SOLICITUD -----\n");

            Console.Write("Ingrese ID: ");
            int id;

            if (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("\nID inválido");
                return;
            }

            bool encontrado = false;

            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Id == id)
                {
                    Console.WriteLine();
                    lista[i].Mostrar();
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("\nSolicitud no encontrada");
            }
        }
    }

    enum EstadoSolicitud
    {
        Pendiente = 1,
        EnProceso,
        Completada,
        Cancelada
    }

    class Solicitud
    {
        public int Id { get; set; }
        public string NombreCliente { get; set; }
        public string Descripcion { get; set; }
        public EstadoSolicitud Estado { get; set; }

        public void Mostrar()
        {
            Console.WriteLine("----- SOLICITUD -----");
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Cliente: " + NombreCliente);
            Console.WriteLine("Descripción: " + Descripcion);
            Console.WriteLine("Estado: " + Estado);
            Console.WriteLine("----------------------\n");
        }
    }
}