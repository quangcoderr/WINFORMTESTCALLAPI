using System;
using System.Windows.Forms;
using EidVerify.WinForms.Forms;
using EidVerify.WinForms.Services;

namespace EidVerify.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using var apiClient = new EidApiClient();
            Application.Run(new MainForm(apiClient));
        }
    }
}
