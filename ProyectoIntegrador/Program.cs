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

            AuthService auth = new AuthService(new RepositoryUsuario());
            if (!auth.HayAdministrador)
            {
                using FrmRegistroUsuario configuracionInicial = new FrmRegistroUsuario(true);
                if (configuracionInicial.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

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
    }
}
