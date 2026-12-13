using System;
using System.Windows.Forms;

namespace AcademiaDeBairro
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Tela de abertura (fecha sozinha) e depois a janela principal
            using (var splash = new FormSplash())
            {
                splash.ShowDialog();
            }

            Application.Run(new FormPrincipal());
        }
    }
}
