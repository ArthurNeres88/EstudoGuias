namespace EstudoGuias
{
    public partial class Cadastro : Form
    {
        public Cadastro()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text.Trim() == "")
            {
                lblAviso.Visible = true;
                txtNome.Focus();
                txtNome.SelectAll();
                return;
            }
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            lblAviso.Visible = false;

            if (txtNome.Text.Trim() == "")
            {
                lblAviso.Visible = true;
            }
        }
    }
}
