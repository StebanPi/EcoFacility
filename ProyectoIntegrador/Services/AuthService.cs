using System.Text.RegularExpressions;
using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Services
{
    public class AuthService
    {
        private readonly RepositoryUsuario _repo;

        public AuthService(RepositoryUsuario repo)
        {
            _repo = repo;
        }

        public bool HayAdministrador => _repo.GetAll().Any(u => u.Rol == Roles.Administrador);

        public Usuario Registrar(string nombreUsuario, string nombreCompleto, string contrasena, string confirmacion, string rol)
        {
            nombreUsuario = Limpiar(nombreUsuario);
            nombreCompleto = Limpiar(nombreCompleto);

            if (!Regex.IsMatch(nombreUsuario, @"^[A-Za-z0-9._-]{3,30}$"))
            {
                throw new InvalidOperationException("El usuario debe tener entre 3 y 30 caracteres: letras, números, punto, guion o guion bajo.");
            }
            if (nombreCompleto.Length == 0)
            {
                throw new InvalidOperationException("Escriba el nombre completo.");
            }
            if (contrasena.Length < 6)
            {
                throw new InvalidOperationException("La contraseña debe tener al menos 6 caracteres.");
            }
            if (contrasena != confirmacion)
            {
                throw new InvalidOperationException("La contraseña y su confirmación no coinciden.");
            }
            if (_repo.BuscarPorNombre(nombreUsuario) != null)
            {
                throw new InvalidOperationException("Ese nombre de usuario ya está registrado.");
            }
            if (rol != Roles.Administrador && rol != Roles.Usuario)
            {
                throw new InvalidOperationException("Rol no válido.");
            }
            if (rol == Roles.Usuario && !Sesion.EsAdministrador)
            {
                throw new InvalidOperationException("Solo un administrador puede registrar usuarios.");
            }
            if (rol == Roles.Administrador && HayAdministrador)
            {
                throw new InvalidOperationException("Ya existe un administrador configurado.");
            }

            string sal = Seguridad.NuevaSal();
            Usuario usuario = new Usuario
            {
                Id = _repo.GetAll().Select(u => u.Id).DefaultIfEmpty(0).Max() + 1,
                NombreUsuario = nombreUsuario,
                NombreCompleto = nombreCompleto,
                Rol = rol,
                Sal = sal,
                Hash = Seguridad.Hash(contrasena, sal),
                FechaRegistro = DateTime.Now
            };
            _repo.Add(usuario);
            _repo.Commit();
            return usuario;
        }

        public Usuario? Autenticar(string nombreUsuario, string contrasena)
        {
            Usuario? u = _repo.BuscarPorNombre(Limpiar(nombreUsuario));
            if (u == null || contrasena.Length == 0)
            {
                return null;
            }
            return Seguridad.Verificar(contrasena, u.Sal, u.Hash) ? u : null;
        }

        private static string Limpiar(string texto)
        {
            return (texto ?? string.Empty).Replace(Configuration.Separator, ',').Trim();
        }
    }
}
