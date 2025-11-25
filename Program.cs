using HojadeTrabajo.Services;

namespace HojadeTrabajo
{
    internal static class Program
    {
        public static InventarioService Inventario = new InventarioService();

        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmDashboard());
        }
    }
}