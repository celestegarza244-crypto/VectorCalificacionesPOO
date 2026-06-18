namespace VectorCalificaciones
{
    internal static class Program
    {
        /// <summary>
        ///  Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Configuración recomendada por .NET 8 para WinForms
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
