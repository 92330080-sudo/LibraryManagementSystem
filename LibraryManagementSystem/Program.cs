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

            // Check the database before opening the program
            if (!DbConfig.TestConnection())
            {
                MessageBox.Show("Cannot connect to the database." + Environment.NewLine +
                                "Make sure SQL Server is running and the LibraryDB database exists.",
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new frm_login());
        }
    }
}