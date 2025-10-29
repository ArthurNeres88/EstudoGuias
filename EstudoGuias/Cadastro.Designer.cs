namespace EstudoGuias
{
    partial class Cadastro
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnl1 = new Panel();
            lblAviso = new Label();
            btnSalvar = new Button();
            txtNome = new TextBox();
            lblIdade = new Label();
            nudIdade = new NumericUpDown();
            lblNome = new Label();
            pnl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudIdade).BeginInit();
            SuspendLayout();
            // 
            // pnl1
            // 
            pnl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnl1.Controls.Add(lblAviso);
            pnl1.Controls.Add(btnSalvar);
            pnl1.Controls.Add(txtNome);
            pnl1.Controls.Add(lblIdade);
            pnl1.Controls.Add(nudIdade);
            pnl1.Controls.Add(lblNome);
            pnl1.Location = new Point(12, 12);
            pnl1.Name = "pnl1";
            pnl1.Size = new Size(449, 215);
            pnl1.TabIndex = 0;
            // 
            // lblAviso
            // 
            lblAviso.AutoSize = true;
            lblAviso.BackColor = Color.FromArgb(255, 255, 128);
            lblAviso.Font = new Font("Segoe UI", 14F);
            lblAviso.ForeColor = Color.Red;
            lblAviso.Location = new Point(23, 162);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(264, 25);
            lblAviso.TabIndex = 7;
            lblAviso.Text = "Seu nome precisa ser inserido";
            lblAviso.Visible = false;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.ButtonShadow;
            btnSalvar.Font = new Font("Segoe UI", 16F);
            btnSalvar.ForeColor = SystemColors.ControlText;
            btnSalvar.Location = new Point(308, 149);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(126, 48);
            btnSalvar.TabIndex = 6;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // txtNome
            // 
            txtNome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNome.Font = new Font("Segoe UI", 16F);
            txtNome.Location = new Point(108, 10);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(326, 36);
            txtNome.TabIndex = 4;
            txtNome.TextChanged += txtNome_TextChanged;
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.Font = new Font("Segoe UI", 16F);
            lblIdade.Location = new Point(23, 70);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(79, 30);
            lblIdade.TabIndex = 3;
            lblIdade.Text = "Idade :";
            // 
            // nudIdade
            // 
            nudIdade.Font = new Font("Segoe UI", 16F);
            nudIdade.Location = new Point(108, 70);
            nudIdade.Name = "nudIdade";
            nudIdade.Size = new Size(82, 36);
            nudIdade.TabIndex = 2;
            nudIdade.Tag = "";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 16F);
            lblNome.Location = new Point(18, 13);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(84, 30);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome :";
            // 
            // Cadastro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(473, 239);
            Controls.Add(pnl1);
            Name = "Cadastro";
            Text = "Cadastro";
            pnl1.ResumeLayout(false);
            pnl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudIdade).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnl1;
        private Label lblNome;
        private NumericUpDown nudIdade;
        private Label lblIdade;
        private TextBox txtNome;
        private Button btnSalvar;
        private Label lblAviso;
    }
}
