using GestionDeClientes.Services;
using System;

namespace GestionDeClientes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var usuarioServicio = new UsuarioServicio();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE CLIENTES ===");
                Console.WriteLine("1. Listar clientes");
                Console.WriteLine("2. Crear cliente");
                Console.WriteLine("3. Actualizar cliente");
                Console.WriteLine("4. Eliminar cliente");
                Console.WriteLine("5. Buscar cliente por ID");
                Console.WriteLine("0. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine() ?? "";

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        usuarioServicio.ListarUsuarios();
                        break;
                    case "2":
                        Console.Clear();
                        usuarioServicio.CrearUsuario();
                        break;
                    case "3":
                        Console.Clear();
                        usuarioServicio.ActualizarUsuario();
                        break;
                    case "4":
                        Console.Clear();
                        usuarioServicio.EliminarUsuario();
                        break;
                    case "5":
                        Console.Clear();
                        usuarioServicio.BuscarUsuarioPorId();
                        break;
                    case "0":
                        Console.WriteLine("Saliendo del sistema...");
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        break;
                }

                Console.WriteLine("\nPresiona una tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}
