namespace AcademiaDeBairro
{
    partial class FormSplash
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSplash));
            this.pbFundo = new System.Windows.Forms.PictureBox();
            this.pnlTrilho = new System.Windows.Forms.Panel();
            this.pnlProgresso = new System.Windows.Forms.Panel();
            this.tmrSplash = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbFundo)).BeginInit();
            this.pnlTrilho.SuspendLayout();
            this.SuspendLayout();
            // 
            // pbFundo
            // 
            this.pbFundo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbFundo.Image = ((System.Drawing.Image)(resources.GetObject("pbFundo.Image")));
            this.pbFundo.Location = new System.Drawing.Point(0, 0);
            this.pbFundo.Name = "pbFundo";
            this.pbFundo.Size = new System.Drawing.Size(960, 532);
            this.pbFundo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFundo.TabIndex = 0;
            this.pbFundo.TabStop = false;
            // 
            // pnlTrilho
            // 
            this.pnlTrilho.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlTrilho.Controls.Add(this.pnlProgresso);
            this.pnlTrilho.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTrilho.Location = new System.Drawing.Point(0, 532);
            this.pnlTrilho.Name = "pnlTrilho";
            this.pnlTrilho.Size = new System.Drawing.Size(960, 8);
            this.pnlTrilho.TabIndex = 1;
            // 
            // pnlProgresso
            // 
            this.pnlProgresso.BackColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.pnlProgresso.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlProgresso.Location = new System.Drawing.Point(0, 0);
            this.pnlProgresso.Name = "pnlProgresso";
            this.pnlProgresso.Size = new System.Drawing.Size(0, 8);
            this.pnlProgresso.TabIndex = 0;
            // 
            // tmrSplash
            // 
            this.tmrSplash.Interval = 30;
            this.tmrSplash.Tick += new System.EventHandler(this.tmrSplash_Tick);
            // 
            // FormSplash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(11, 18, 32);
            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Controls.Add(this.pbFundo);
            this.Controls.Add(this.pnlTrilho);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormSplash";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Iron Nation";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.pbFundo)).EndInit();
            this.pnlTrilho.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pbFundo;
        private System.Windows.Forms.Panel pnlTrilho;
        private System.Windows.Forms.Panel pnlProgresso;
        private System.Windows.Forms.Timer tmrSplash;
    }
}
