namespace WinFormsApp1
{
    /// <summary>
    /// Entry point class for the BOOSE graphics application.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// Initializes the application configuration and starts the main form.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new WinFormsApp1.Form1());
        }
    }
}