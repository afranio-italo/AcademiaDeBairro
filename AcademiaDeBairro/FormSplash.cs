using System;
using System.Windows.Forms;

namespace AcademiaDeBairro
{
    // Tela de abertura: mostra a marca por alguns segundos com uma barra de carregamento
    public partial class FormSplash : Form
    {
        public FormSplash()
        {
            InitializeComponent();

            // Clicar na imagem pula a tela de abertura
            pbFundo.Click += delegate { Close(); };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            tmrSplash.Start();
        }

        private void tmrSplash_Tick(object sender, EventArgs e)
        {
            // 80 passos de 30 ms = cerca de 2,4 segundos
            pnlProgresso.Width += pnlTrilho.Width / 80;

            if (pnlProgresso.Width >= pnlTrilho.Width)
            {
                tmrSplash.Stop();
                Close();
            }
        }
    }
}
