using System;
using System.Windows.Forms;

namespace SolarManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                MessageBox.Show(
                    "Unable to connect to Microsoft SQL Server.\n\n" +
                    "Please verify:\n" +
                    "1. The SQL Server (MSSQLSERVER) Windows service is running.\n" +
                    "2. Local instance 'localhost' accepts Windows Authentication.\n" +
                    "3. Optionally create 'connection.txt' beside the .exe to override the connection string.\n\n" +
                    "Details: " + ex.Message,
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
