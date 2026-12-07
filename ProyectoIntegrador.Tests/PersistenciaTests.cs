using ProyectoIntegrador.Clases;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Persistence;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador.Tests
{
    public class PersistenciaTests : IDisposable
    {
        private readonly string _dir;

        public PersistenciaTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "pi_tests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try { Directory.Delete(_dir, true); } catch { }
        }

        private string Ruta(string nombre) => Path.Combine(_dir, nombre);

        [Fact]
        public void DataStore_IgnoraLineasCorruptas()
        {
            string ruta = Ruta("zonas.txt");
            File.WriteAllText(ruta, "1;1;Lab;Computo\nbasura\nx;y;z;w\n\n2;1;Lab2;Computo\n");

            DataStore<Zona> store = new(ruta);
            List<Zona> zonas = store.LoadAll().ToList();

            Assert.Equal(2, zonas.Count);
            Assert.Equal(2, store.LineasInvalidas);
        }

        [Fact]
        public void Zona_ArchivoAntiguoConCuatroCampos_UsaValoresPorDefecto()
        {
            Zona z = Zona.Deserialize("5;2;Aula;Aula");

            Assert.Equal(30, z.Capacidad);
            Assert.False(z.TieneGeometria);
        }

        [Fact]
        public void Zona_SerializacionIdaYVueltaConGeometria()
        {
            Zona z = new(7, 1, "Lab", "Cómputo") { X = 4.5, Y = 2.25, Ancho = 12.5, Alto = 8, Capacidad = 40 };

            Zona copia = Zona.Deserialize(Zona.Serialize(z));

            Assert.Equal(4.5, copia.X);
            Assert.Equal(2.25, copia.Y);
            Assert.Equal(100.0, copia.AreaM2);
            Assert.Equal(40, copia.Capacidad);
        }

        [Fact]
        public void Repositorio_PersisteYNoDejaTemporales()
        {
            string ruta = Ruta("inst.txt");
            RepositoryInstalacion repo = new(ruta);

            repo.Guardar(new Instalacion(1, "Edificio", "Norte", "Académico"));

            Assert.Single(new RepositoryInstalacion(ruta).GetAll());
            Assert.False(File.Exists(ruta + ".tmp"));
        }

        [Fact]
        public void Zona_SinInstalacion_LanzaReglaDeNegocio()
        {
            RepositoryZona repo = new(Ruta("z.txt"), instalacionExiste: _ => false);

            Assert.Throws<ReglaNegocioException>(() => repo.Guardar(new Zona(1, 99, "Lab", "Cómputo")));
            Assert.Empty(repo.GetAll());
        }

        [Fact]
        public void Zona_ConDispositivos_NoSePuedeEliminar()
        {
            RepositoryZona repo = new(Ruta("z.txt"), tieneDispositivos: _ => true);
            repo.Add(new Zona(1, 1, "Lab", "Cómputo"));

            Assert.Throws<ReglaNegocioException>(() => repo.Eliminar(1));
            Assert.True(repo.Exist(1));
        }

        [Fact]
        public void Instalacion_ConZonas_NoSePuedeEliminar()
        {
            RepositoryInstalacion repo = new(Ruta("i.txt"), tieneZonas: _ => true);
            repo.Add(new Instalacion(1, "A", "", ""));

            Assert.Throws<ReglaNegocioException>(() => repo.Eliminar(1));
        }

        [Fact]
        public void Dispositivo_WattsNegativos_Rechazado()
        {
            RepositoryDispositivo repo = new(Ruta("d.txt"));

            Assert.Throws<ReglaNegocioException>(() => repo.Guardar(new Dispositivo(1, 1, "X", "T", "Encendido", -5)));
        }

        [Fact]
        public void Zona_EditarNombre_ConservaLaGeometria()
        {
            RepositoryZona repo = new(Ruta("z.txt"));
            repo.Guardar(new Zona(1, 1, "Lab", "Cómputo") { X = 10, Y = 5, Ancho = 12, Alto = 8, Capacidad = 45 });

            repo.Guardar(new Zona(1, 1, "Lab renombrado", "Cómputo"));   // como lo hace FrmRegistro

            Zona z = new RepositoryZona(Ruta("z.txt")).GetById(1);
            Assert.Equal("Lab renombrado", z.Nombre);
            Assert.Equal(10.0, z.X);
            Assert.Equal(96.0, z.AreaM2);
            Assert.Equal(45, z.Capacidad);
        }

        [Fact]
        public void Moneda_FormateaEnPesosColombianos()
        {
            Assert.Equal("$ 24.916.772", Moneda.Cop(24916772m));
            Assert.Equal("$ 850", Moneda.Cop(850m));
            Assert.Equal("$ 0", Moneda.Cop(0m));
        }

        [Fact]
        public void Preferencias_Persisten()
        {
            string ruta = Ruta("pref.txt");
            Preferencias p = new(ruta);
            p.SetDouble("meta", 12.5);

            Assert.Equal(12.5, new Preferencias(ruta).GetDouble("meta", 0));
            Assert.Equal(7.0, new Preferencias(ruta).GetDouble("otra", 7.0));
        }
    }
}
