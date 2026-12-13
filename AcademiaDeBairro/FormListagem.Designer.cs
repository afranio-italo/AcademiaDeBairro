namespace AcademiaDeBairro
{
    partial class FormListagem
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormListagem));
            System.Windows.Forms.DataGridViewCellStyle estiloCabecalho = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloAlternado = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloPadrao = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle estiloData = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvAlunos = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlano = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDataMatricula = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAlunos
            // 
            this.dgvAlunos.AllowUserToAddRows = false;
            this.dgvAlunos.AllowUserToDeleteRows = false;
            estiloAlternado.BackColor = System.Drawing.Color.FromArgb(191, 219, 254);
            estiloAlternado.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            estiloAlternado.SelectionBackColor = System.Drawing.Color.FromArgb(191, 219, 254);
            estiloAlternado.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.dgvAlunos.AlternatingRowsDefaultCellStyle = estiloAlternado;
            this.dgvAlunos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlunos.BackgroundColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.dgvAlunos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            estiloCabecalho.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            estiloCabecalho.ForeColor = System.Drawing.Color.White;
            estiloCabecalho.SelectionBackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            estiloCabecalho.SelectionForeColor = System.Drawing.Color.White;
            this.dgvAlunos.ColumnHeadersDefaultCellStyle = estiloCabecalho;
            this.dgvAlunos.ColumnHeadersHeight = 32;
            this.dgvAlunos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAlunos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colNome,
            this.colTelefone,
            this.colPlano,
            this.colDataMatricula});
            estiloPadrao.BackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            estiloPadrao.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            estiloPadrao.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            estiloPadrao.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.dgvAlunos.DefaultCellStyle = estiloPadrao;
            this.dgvAlunos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAlunos.EnableHeadersVisualStyles = false;
            this.dgvAlunos.GridColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.dgvAlunos.Location = new System.Drawing.Point(0, 0);
            this.dgvAlunos.MultiSelect = false;
            this.dgvAlunos.Name = "dgvAlunos";
            this.dgvAlunos.ReadOnly = true;
            this.dgvAlunos.RowHeadersVisible = false;
            this.dgvAlunos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlunos.Size = new System.Drawing.Size(700, 320);
            this.dgvAlunos.TabIndex = 0;
            // 
            // colCodigo
            // 
            this.colCodigo.DataPropertyName = "Codigo";
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.FillWeight = 60F;
            // 
            // colNome
            // 
            this.colNome.DataPropertyName = "Nome";
            this.colNome.HeaderText = "Nome";
            this.colNome.Name = "colNome";
            this.colNome.ReadOnly = true;
            this.colNome.FillWeight = 140F;
            // 
            // colTelefone
            // 
            this.colTelefone.DataPropertyName = "Telefone";
            this.colTelefone.HeaderText = "Telefone";
            this.colTelefone.Name = "colTelefone";
            this.colTelefone.ReadOnly = true;
            // 
            // colPlano
            // 
            this.colPlano.DataPropertyName = "Plano";
            this.colPlano.HeaderText = "Plano";
            this.colPlano.Name = "colPlano";
            this.colPlano.ReadOnly = true;
            // 
            // colDataMatricula
            // 
            this.colDataMatricula.DataPropertyName = "DataMatricula";
            estiloData.Format = "dd/MM/yyyy";
            this.colDataMatricula.DefaultCellStyle = estiloData;
            this.colDataMatricula.HeaderText = "Data de matrícula";
            this.colDataMatricula.Name = "colDataMatricula";
            this.colDataMatricula.ReadOnly = true;
            // 
            // FormListagem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 320);
            this.Controls.Add(this.dgvAlunos);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormListagem";
            this.Text = "Iron Nation - Listagem de Alunos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlunos)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAlunos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlano;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDataMatricula;
    }
}
