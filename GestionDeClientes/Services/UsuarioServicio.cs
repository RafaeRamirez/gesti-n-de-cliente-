using GestionDeClientes.Models;
using GestionDeClientes.Interfaces;
using GestionDeClientes.Repositories;

namespace GestionDeClientes.Services
{
public class UsuarioServicio
{
        private readonly IUsuariosRepositorio _usuarioRepositorio;

        public UsuarioServicio(IUsuariosRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public UsuarioServicio()
        {
            _usuarioRepositorio = new UsuarioRepositorio();
        }

        private int LeerEnteroSeguro(string mensaje = "")
        {
            int numero;
            do
            {
                if (!string.IsNullOrEmpty(mensaje))
                    Console.Write(mensaje);
                
                string? input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                    return 0;

                if (int.TryParse(input, out numero) && numero >= 0)
                    return numero;

                Console.Write("Por favor, ingrese un número válido (mayor o igual a 0): ");
            } while (true);
        }        // Obtener todos los usuarios
        public List<Usuario> ObtenerUsuarios()
        {
            return _usuarioRepositorio.ObtenerUsuarios();
        }

        // Obtener un usuario por ID
        public Usuario ObtenerUsuarioPorId(int id)
        {
            return _usuarioRepositorio.ObtenerUsuarioPorId(id);
        }

        // Listar usuarios desde consola
        public void ListarUsuarios()
        {
            var usuarios = ObtenerUsuarios();
            if (usuarios.Count == 0)
                Console.WriteLine("No hay clientes registrados.");
            else
                usuarios.ForEach(u => Console.WriteLine(u));
        }

        // Crear usuario desde consola
        public void CrearUsuario()
        {
            Console.WriteLine("=== CREAR CLIENTE ===");

            int id;
            do
            {
                id = LeerEnteroSeguro("ID: ");
                if (_usuarioRepositorio.ObtenerUsuarioPorId(id) != null)
                {
                    Console.WriteLine("Este ID ya existe. Por favor, use otro ID.");
                    continue;
                }
                break;
            } while (true);

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine()?.Trim() ?? "";
            while (string.IsNullOrEmpty(nombre))
            {
                Console.Write("El nombre no puede estar vacío. Nombre: ");
                nombre = Console.ReadLine()?.Trim() ?? "";
            }

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine()?.Trim() ?? "";
            while (string.IsNullOrEmpty(apellido))
            {
                Console.Write("El apellido no puede estar vacío. Apellido: ");
                apellido = Console.ReadLine()?.Trim() ?? "";
            }

            int edad = LeerEnteroSeguro("Edad: ");

            Console.Write("Email: ");
            string email = Console.ReadLine()?.Trim() ?? "";
            while (string.IsNullOrEmpty(email))
            {
                Console.Write("El email no puede estar vacío. Email: ");
                email = Console.ReadLine()?.Trim() ?? "";
            }

            var usuario = new Usuario(id, nombre, apellido, edad, email);
            _usuarioRepositorio.AgregarUsuario(usuario);

            Console.WriteLine("\nCliente agregado exitosamente.");
        }

        // Actualizar usuario desde consola
        public void ActualizarUsuario()
        {
            Console.WriteLine("=== ACTUALIZAR CLIENTE ===");

            int id = LeerEnteroSeguro("Ingrese el ID del cliente a actualizar: ");
            var usuarioExistente = _usuarioRepositorio.ObtenerUsuarioPorId(id);
            
            if (usuarioExistente == null)
            {
                Console.WriteLine("Cliente no encontrado.");
                return;
            }

            Console.Write("Nuevo nombre (deje vacío para mantener el actual): ");
            string? nombre = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(nombre))
            {
                usuarioExistente.Nombre = nombre;
            }

            Console.Write("Nuevo apellido (deje vacío para mantener el actual): ");
            string? apellido = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(apellido))
            {
                usuarioExistente.Apellido = apellido;
            }

            Console.Write("Nueva edad (deje vacío para mantener la actual): ");
            string? edadStr = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(edadStr) && int.TryParse(edadStr, out int nuevaEdad) && nuevaEdad >= 0)
            {
                usuarioExistente.Edad = nuevaEdad;
            }

            Console.Write("Nuevo email (deje vacío para mantener el actual): ");
            string? email = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(email))
            {
                usuarioExistente.Email = email;
            }

            _usuarioRepositorio.ActualizarUsuario(usuarioExistente);
            Console.WriteLine("\nCliente actualizado correctamente.");
        }

        // Eliminar usuario desde consola
        public void EliminarUsuario()
        {
            Console.WriteLine("=== ELIMINAR CLIENTE ===");

            int id = LeerEnteroSeguro("Ingrese el ID del cliente a eliminar: ");
            var usuario = _usuarioRepositorio.ObtenerUsuarioPorId(id);
            
            if (usuario == null)
            {
                Console.WriteLine("Cliente no encontrado.");
                return;
            }

            Console.WriteLine($"\nVa a eliminar al cliente:");
            Console.WriteLine(usuario);
            Console.Write("\n¿Está seguro? (S/N): ");
            
            var respuesta = Console.ReadLine()?.Trim().ToUpper() ?? "N";
            if (respuesta != "S")
            {
                Console.WriteLine("Operación cancelada.");
                return;
            }

            _usuarioRepositorio.EliminarUsuario(id);
            Console.WriteLine("\nCliente eliminado correctamente.");
        }

        // Buscar usuario por ID desde consola
        public void BuscarUsuarioPorId()
        {
            Console.WriteLine("=== BUSCAR CLIENTE POR ID ===");

            int id = LeerEnteroSeguro("Ingrese el ID del cliente: ");
            var usuario = _usuarioRepositorio.ObtenerUsuarioPorId(id);
            
            if (usuario == null)
            {
                Console.WriteLine("\nCliente no encontrado.");
                return;
            }

            Console.WriteLine("\nCliente encontrado:");
            Console.WriteLine(usuario);
        }

        // Método auxiliar para leer enteros de forma segura
        private int LeerEnteroSeguro()
        {
            int numero;
            string input;
            do
            {
                input = Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(input))
                    return 0;
            } while (!int.TryParse(input, out numero));
            return numero;
        }

    }
}
