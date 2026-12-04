namespace LibraryManagementSystem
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
            LibraryData.LoadSampleData();
            Application.Run(new frm_login());
        }
    }
}