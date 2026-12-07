using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Tests
{
    public class AccesoMedidoresTests : IDisposable
    {
        private readonly string _dir;

        public AccesoMedidoresTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "pi_acc_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try { Directory.Delete(_dir, true); } catch { }
        }

        private string Ruta(string n) => Path.Combine(_dir, n);

        private AuthService NuevoAuth() => new AuthService(new RepositoryUsuario(Ruta("u.txt")));

        // ---------------- Acceso ----------------
        [Fact]
        public void Auth_PrimerUsuarioEsAdministrador_YSoloHayUno()
        {
            AuthService auth = NuevoAuth();
            Assert.False(auth.HayAdministrador);

            Usuario admin = auth.Registrar("admin", "Administrador General", "clave123", "clave123", Roles.Administrador);

            Assert.True(auth.HayAdministrador);
            Assert.Equal(Roles.Administrador, admin.Rol);
            Assert.Throws<ReglaNegocioException>(() => auth.Registrar("otro", "Otro", "clave123", "clave123", Roles.Administrador));
        }

        [Fact]
        public void Auth_RegistroDeUsuario_YLogin()
        {
            AuthService auth = NuevoAuth();
            auth.Registrar("admin", "Admin", "clave123", "clave123", Roles.Administrador);
            auth.Registrar("maria", "María Pérez", "secreto1", "secreto1", Roles.Usuario);

            Usuario? ok = auth.Autenticar("MARIA", "secreto1");   // el usuario no distingue mayúsculas

            Assert.NotNull(ok);
            Assert.Equal(Roles.Usuario, ok!.Rol);
            Assert.Null(auth.Autenticar("maria", "incorrecta"));
            Assert.Null(auth.Autenticar("noexiste", "secreto1"));
            Assert.Null(auth.Autenticar("maria", ""));
        }

        [Fact]
        public void Auth_ValidaUsuarioDuplicadoClaveCortaYConfirmacion()
        {
            AuthService auth = NuevoAuth();
            auth.Registrar("admin", "Admin", "clave123", "clave123", Roles.Administrador);

            Assert.Throws<ReglaNegocioException>(() => auth.Registrar("ADMIN", "Copia", "clave123", "clave123", Roles.Usuario));
            Assert.Throws<ReglaNegocioException>(() => auth.Registrar("pedro", "Pedro", "123", "123", Roles.Usuario));
            Assert.Throws<ReglaNegocioException>(() => auth.Registrar("pedro", "Pedro", "clave123", "otra123", Roles.Usuario));
            Assert.Throws<ReglaNegocioException>(() => auth.Registrar("a b", "Pedro", "clave123", "clave123", Roles.Usuario));
            Assert.Throws<ReglaNegocioException>(() => auth.Registrar("pedro", "", "clave123", "clave123", Roles.Usuario));
        }

        [Fact]
        public void Auth_NoGuardaLaContrasenaEnTextoPlano()
        {
            AuthService auth = NuevoAuth();
            auth.Registrar("admin", "Admin", "claveSecreta99", "claveSecreta99", Roles.Administrador);

            string archivo = File.ReadAllText(Ruta("u.txt"));

            Assert.DoesNotContain("claveSecreta99", archivo);
            Assert.True(new AuthService(new RepositoryUsuario(Ruta("u.txt"))).Autenticar("admin", "claveSecreta99") != null);
        }

        [Fact]
        public void Seguridad_MismaContrasenaConDistintaSal_DaDistintoHash()
        {
            string sal1 = Seguridad.NuevaSal();
            string sal2 = Seguridad.NuevaSal();

            Assert.NotEqual(sal1, sal2);
            Assert.NotEqual(Seguridad.Hash("abc12345", sal1), Seguridad.Hash("abc12345", sal2));
            Assert.True(Seguridad.Verificar("abc12345", sal1, Seguridad.Hash("abc12345", sal1)));
            Assert.False(Seguridad.Verificar("abc12346", sal1, Seguridad.Hash("abc12345", sal1)));
        }

        [Fact]
        public void Usuario_SerializacionIdaYVuelta()
        {
            Usuario u = new() { Id = 3, NombreUsuario = "ana", NombreCompleto = "Ana", Rol = Roles.Usuario, Sal = "c2Fs", Hash = "aGFzaA==", FechaRegistro = new DateTime(2026, 5, 1, 8, 30, 0) };

            Usuario copia = Usuario.Deserialize(Usuario.Serialize(u));

            Assert.Equal("ana", copia.NombreUsuario);
            Assert.Equal(new DateTime(2026, 5, 1, 8, 30, 0), copia.FechaRegistro);
        }

        // ---------------- Medidores ----------------
        [Fact]
        public void Medidor_SerializacionIdaYVuelta()
        {
            Medidor m = new() { Id = 2, ZonaId = 5, Codigo = "MED-005", Activo = false, FechaInstalacion = new DateTime(2026, 1, 2, 3, 4, 5) };

            Medidor copia = Medidor.Deserialize(Medidor.Serialize(m));

            Assert.Equal("MED-005", copia.Codigo);
            Assert.False(copia.Activo);
            Assert.Equal(m.FechaInstalacion, copia.FechaInstalacion);
        }

        [Fact]
        public void Medidor_SoloUnoPorZona()
        {
            RepositoryMedidor repo = new(Ruta("m.txt"));
            repo.Guardar(new Medidor { Id = 1, ZonaId = 10, Codigo = "MED-010" });

            Assert.Throws<ReglaNegocioException>(() => repo.Guardar(new Medidor { Id = 2, ZonaId = 10, Codigo = "MED-010B" }));
            repo.Guardar(new Medidor { Id = 1, ZonaId = 10, Codigo = "MED-010X", Activo = false });   // editar el mismo sí se puede
            Assert.Single(repo.GetAll());
            Assert.False(repo.PorZona(10)!.Activo);
        }

        [Fact]
        public void Medidor_ZonaInexistente_Rechazado()
        {
            RepositoryMedidor repo = new(Ruta("m.txt"), zonaExiste: _ => false);

            Assert.Throws<ReglaNegocioException>(() => repo.Guardar(new Medidor { Id = 1, ZonaId = 99, Codigo = "MED-099" }));
        }

        [Fact]
        public void Medidor_AsegurarCreaFaltantesYBorraHuerfanos()
        {
            RepositoryMedidor repo = new(Ruta("m.txt"));
            repo.Add(new Medidor { Id = 1, ZonaId = 99, Codigo = "MED-099" });   // zona que ya no existe
            repo.Commit();
            Zona[] zonas = { new Zona(1, 1, "A", ""), new Zona(2, 1, "B", "") };

            int creados = MedidorService.AsegurarMedidores(zonas, repo);

            Assert.Equal(2, creados);
            Assert.Equal(2, repo.GetAll().Count());
            Assert.Null(repo.PorZona(99));
            Assert.Equal("MED-002", repo.PorZona(2)!.Codigo);
            Assert.Equal(0, MedidorService.AsegurarMedidores(zonas, repo));   // idempotente
        }

        [Fact]
        public void Medidor_DetectaConsumoSegunLaVentana()
        {
            DateTime ahora = new(2026, 6, 1, 12, 0, 0);
            Medidor[] medidores =
            {
                new Medidor { Id = 1, ZonaId = 1, Codigo = "MED-001" },                    // consumo reciente
                new Medidor { Id = 2, ZonaId = 2, Codigo = "MED-002" },                    // consumo viejo
                new Medidor { Id = 3, ZonaId = 3, Codigo = "MED-003", Activo = false },    // inactivo
                new Medidor { Id = 4, ZonaId = 4, Codigo = "MED-004" }                     // reciente + alerta
            };
            Dispositivo[] disp =
            {
                new Dispositivo(11, 1, "a", "", "Encendido", 100), new Dispositivo(12, 2, "b", "", "Encendido", 100),
                new Dispositivo(13, 3, "c", "", "Encendido", 100), new Dispositivo(14, 4, "d", "", "Encendido", 100)
            };
            Lectura[] lect =
            {
                new Lectura(1, 11, ahora.AddMinutes(-2), 1.5, 0), new Lectura(2, 11, ahora.AddMinutes(-30), 2.0, 0),
                new Lectura(3, 12, ahora.AddMinutes(-20), 4.0, 0),
                new Lectura(4, 13, ahora.AddMinutes(-1), 1.0, 0),
                new Lectura(5, 14, ahora.AddMinutes(-1), 1.0, 0),
                new Lectura(6, 11, ahora.AddHours(3), 9.0, 0)   // fecha futura: no cuenta como consumo actual
            };

            var r = MedidorService.Evaluar(medidores, disp, lect, ahora, TimeSpan.FromMinutes(5), new HashSet<int> { 4 });

            Assert.Equal(EstadoMedidor.ConConsumo, r[1].Estado);
            Assert.Equal(1.5, r[1].KwhVentana, 6);
            Assert.Equal(12.5, r[1].KwhAcumulado, 6);
            Assert.Equal(ahora.AddMinutes(-2), r[1].UltimaLectura);
            Assert.Equal(EstadoMedidor.SinConsumo, r[2].Estado);
            Assert.Equal(EstadoMedidor.Inactivo, r[3].Estado);
            Assert.Equal(EstadoMedidor.Alerta, r[4].Estado);
        }

        [Fact]
        public void DatosDemo_CreaUnMedidorPorZona()
        {
            RepositoryInstalacion ri = new(Ruta("i.txt"));
            RepositoryZona rz = new(Ruta("z.txt"));
            RepositoryDispositivo rd = new(Ruta("d.txt"));
            RepositoryMedidor rm = new(Ruta("m.txt"));

            DatosDemo.Sembrar(ri, rz, rd, rm);

            Assert.Equal(7, rm.GetAll().Count());
            Assert.True(rz.GetAll().All(z => rm.PorZona(z.Id) != null));
        }
    }
}
