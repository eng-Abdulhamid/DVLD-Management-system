using DVLD.PL;

namespace Presentation_Layer_new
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
            ApplicationConfiguration.Initialize();
            FrmLogin Login = new();
            Application.Run(Login);
            if (Login.DialogResult == DialogResult.OK)
            {
                FrmMain Main = new();
                Application.Run(Main);
            }
        }
    }
}