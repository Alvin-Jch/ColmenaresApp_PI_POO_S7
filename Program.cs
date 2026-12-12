using ColmenaresApp_PI.Datos;

namespace ColmenaresApp_PI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            // Inicializa la configuracion de Windows Forms.
            ApplicationConfiguration.Initialize();

            // Inicia la aplicacion mostrando el formulario de login.
            Application.Run(new FrmLogin());
        }
    }
}