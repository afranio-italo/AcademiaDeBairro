using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace AcademiaDeBairro
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();

            // No Designer, o formulário é comum e mostra o painel de boas-vindas
            // (pnlInicio), para o visual aparecer sem precisar executar o projeto.
            // Ao executar, ele vira um contêiner MDI e o painel dá lugar à área MDI,
            // que recebe o mesmo desenho (veja ConfigurarAreaMdi).
            Controls.Remove(pnlInicio);
            pnlInicio.Dispose();

            IsMdiContainer = true;
            WindowState = FormWindowState.Maximized;
            ConfigurarAreaMdi();
        }

        // A área cinza onde as janelas-filhas abrem é um controle MdiClient.
        // Aqui pintamos o título da academia centralizado nessa área.
        private void ConfigurarAreaMdi()
        {
            foreach (Control controle in Controls)
            {
                MdiClient areaMdi = controle as MdiClient;
                if (areaMdi != null)
                {
                    areaMdi.BackColor = Color.FromArgb(31, 41, 55);
                    areaMdi.Resize += delegate { DesenharTitulo(areaMdi); };
                    DesenharTitulo(areaMdi);
                    break;
                }
            }
        }

        private void DesenharTitulo(MdiClient area)
        {
            if (area.ClientSize.Width < 1 || area.ClientSize.Height < 1)
                return;

            var imagem = new Bitmap(area.ClientSize.Width, area.ClientSize.Height);
            using (Graphics g = Graphics.FromImage(imagem))
            {
                g.Clear(Color.FromArgb(31, 41, 55));
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                float meioX = imagem.Width / 2f;
                float meioY = imagem.Height / 2f;

                var formato = new StringFormat();
                formato.Alignment = StringAlignment.Center;
                formato.LineAlignment = StringAlignment.Center;

                using (var barra = new SolidBrush(Color.FromArgb(37, 99, 235)))
                    g.FillRectangle(barra, meioX - 32, meioY - 80, 64, 6);

                using (var fonteTitulo = new Font("Segoe UI", 44F, FontStyle.Bold))
                    g.DrawString("IRON NATION", fonteTitulo, Brushes.White,
                        new PointF(meioX, meioY - 20), formato);

                using (var fonteSub = new Font("Segoe UI", 14F))
                using (var corSub = new SolidBrush(Color.FromArgb(203, 213, 225)))
                    g.DrawString("Cadastro e listagem de alunos", fonteSub, corSub,
                        new PointF(meioX, meioY + 45), formato);
            }

            Image antiga = area.BackgroundImage;
            area.BackgroundImageLayout = ImageLayout.None;
            area.BackgroundImage = imagem;
            if (antiga != null)
                antiga.Dispose();
        }

        // Abre o formulário filho ou apenas o ativa, se já estiver aberto
        private void AbrirFilho<T>() where T : Form, new()
        {
            foreach (Form filho in MdiChildren)
            {
                if (filho is T)
                {
                    filho.Activate();
                    return;
                }
            }

            var form = new T();
            form.MdiParent = this;
            form.Show();
        }

        // Chamado pelo FormCadastro depois de salvar ou excluir
        public void AtualizarListagem()
        {
            foreach (Form filho in MdiChildren)
            {
                FormListagem listagem = filho as FormListagem;
                if (listagem != null)
                    listagem.CarregarDados();
            }
        }

        private void mnuCadastro_Click(object sender, EventArgs e)
        {
            AbrirFilho<FormCadastro>();
        }

        private void mnuListagem_Click(object sender, EventArgs e)
        {
            AbrirFilho<FormListagem>();
        }

        private void mnuSair_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
