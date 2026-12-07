using ProyectoIntegrador.Formularios;
using ProyectoIntegrador.Infraestructure;
using ProyectoIntegrador.Services;
using ProyectoIntegrador.Tools;

namespace ProyectoIntegrador
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Manejo global de excepciones: ninguna falla debe cerrar la aplicación sin explicación
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => MostrarError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    Logger.Error(ex, "UnhandledException");
                }
            };
            TaskScheduler.UnobservedTaskException += (s, e) =>
            {
                Logger.Error(e.Exception, "UnobservedTaskException");
                e.SetObserved();
            };

            // 1) La primera vez se configura el administrador
            AuthService auth = new AuthService(new RepositoryUsuario());
            if (!auth.HayAdministrador)
            {
                using FrmRegistroUsuario configuracionInicial = new FrmRegistroUsuario(true);
                if (configuracionInicial.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            // 2) Después, el login es obligatorio al iniciar (y al cerrar sesión)
            while (true)
            {
                using (FrmLogin login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                FrmShell shell = new FrmShell();
                Application.Run(shell);

                if (!shell.CerrarSesionSolicitada)
                {
                    return;
                }
                Sesion.Cerrar();
            }
        }

        private static void MostrarError(Exception ex)
        {
            if (ex is ReglaNegocioException)
            {
                MessageBox.Show(ex.Message, "No se pudo completar la operación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Logger.Error(ex, "ThreadException");
            string detalle = ex is IOException || ex is UnauthorizedAccessException
                ? "No se pudo leer o escribir un archivo de datos. Verifique que no esté abierto en otro programa y que tenga permisos."
                : "Ocurrió un error inesperado.";
            MessageBox.Show($"{detalle}\n\n{ex.Message}\n\nEl detalle quedó registrado en la carpeta Data (log.txt).",
                "EcoFacility", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
