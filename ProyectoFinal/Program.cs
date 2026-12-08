namespace ProyectoFinal
{
    using ProyectoFinal.Repositories;
    using ProyectoFinal.Services;
    using ProyectoFinal.UI;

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
            ApplicationConfiguration.Initialize();
            try
            {
                ConfiguracionAplicacion configuracion = ConfiguracionService.Cargar(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
                SqlConnectionFactory connectionFactory = new(configuracion);
                IdiomaService idioma = new(Path.Combine(AppContext.BaseDirectory, "languages"));
                Application.Run(new MainForm(configuracion, new CitaRepository(connectionFactory),
                    new CatalogoRepository(connectionFactory), new ServicioRepository(connectionFactory), idioma));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de inicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}