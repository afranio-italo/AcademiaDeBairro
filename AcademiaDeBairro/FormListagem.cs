using System.Windows.Forms;

namespace AcademiaDeBairro
{
    public partial class FormListagem : Form
    {
        public FormListagem()
        {
            InitializeComponent();

            // As colunas são criadas no Designer; aqui só ligamos os dados
            dgvAlunos.AutoGenerateColumns = false;

            // Evita que a primeira linha apareça selecionada ao carregar
            dgvAlunos.DataBindingComplete += delegate
            {
                dgvAlunos.CurrentCell = null;
                dgvAlunos.ClearSelection();
            };

            CarregarDados();
        }

        public void CarregarDados()
        {
            dgvAlunos.DataSource = null;
            dgvAlunos.DataSource = AlunoRepositorio.Carregar();
        }
    }
}
