using System;
using System.Windows.Forms;

namespace AcademiaDeBairro
{
    public partial class FormCadastro : Form
    {
        public FormCadastro()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int codigo;
            if (!int.TryParse(txtCodigo.Text, out codigo))
            {
                MessageBox.Show("Informe um código numérico.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Aluno aluno = AlunoRepositorio.Carregar().Find(a => a.Codigo == codigo);
            if (aluno == null)
            {
                MessageBox.Show("Aluno não encontrado.", "Busca",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            txtNome.Text = aluno.Nome;
            txtTelefone.Text = aluno.Telefone;
            cmbPlano.SelectedItem = aluno.Plano;
            dtpMatricula.Value = aluno.DataMatricula;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            int codigo;
            if (!int.TryParse(txtCodigo.Text, out codigo) ||
                string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtTelefone.Text) ||
                cmbPlano.SelectedIndex < 0)
            {
                MessageBox.Show("Preencha todos os campos.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var alunos = AlunoRepositorio.Carregar();
            Aluno aluno = alunos.Find(a => a.Codigo == codigo);

            if (aluno == null)
            {
                aluno = new Aluno();
                aluno.Codigo = codigo;
                alunos.Add(aluno);
            }

            aluno.Nome = txtNome.Text.Trim();
            aluno.Telefone = txtTelefone.Text.Trim();
            aluno.Plano = cmbPlano.SelectedItem.ToString();
            aluno.DataMatricula = dtpMatricula.Value;

            AlunoRepositorio.Salvar(alunos);
            MessageBox.Show("Aluno salvo com sucesso!");

            LimparCampos();
            AtualizarListagemNoPrincipal();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            int codigo;
            if (!int.TryParse(txtCodigo.Text, out codigo))
            {
                MessageBox.Show("Informe o código do aluno a excluir.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var alunos = AlunoRepositorio.Carregar();
            if (alunos.Find(a => a.Codigo == codigo) == null)
            {
                MessageBox.Show("Aluno não encontrado.", "Exclusão",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult resposta = MessageBox.Show("Deseja realmente excluir?",
                "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta != DialogResult.Yes)
                return;

            alunos.RemoveAll(a => a.Codigo == codigo);
            AlunoRepositorio.Salvar(alunos);

            LimparCampos();
            AtualizarListagemNoPrincipal();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtNome.Clear();
            txtTelefone.Clear();
            cmbPlano.SelectedIndex = -1;
            dtpMatricula.Value = DateTime.Today;
            txtCodigo.Focus();
        }

        private void AtualizarListagemNoPrincipal()
        {
            FormPrincipal principal = MdiParent as FormPrincipal;
            if (principal != null)
                principal.AtualizarListagem();
        }
    }
}
