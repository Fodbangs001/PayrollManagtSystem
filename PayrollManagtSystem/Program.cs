namespace PayrollManagtSystem
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseInitializer.Initialize();
            using var splash = new SplashScreen();
            splash.ShowDialog();
            Application.Run(new Form1());
        }
    }
}