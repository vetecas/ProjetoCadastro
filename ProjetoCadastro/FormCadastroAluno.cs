using ReaLTaiizor.Forms;

namespace ProjetoCadastro
{
    public partial class FormCadastroAluno : MaterialForm
    {
        string alunosFileName = "alunos.txt";
        bool isAlteracao = false;

        #region Variáveis
        #endregion

        #region Construtor

        public FormCadastroAluno()
        {
            InitializeComponent();
        }

        #endregion

        #region Evento de Form

        private void tabPageCadastro_Click(object sender, EventArgs e)
        {

        }

        private void txtMatricula_Click(object sender, EventArgs e)
        {

        }

        private void materialTextBoxEdit1_Click(object sender, EventArgs e)
        {

        }

        private void txtEndereco_Click(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (ValidarFormulario()) // método de validação
            {
                Salvar();//método para salvar em arq. txt
                TabControlCadastro.SelectedIndex = 1; //muda pra segunda página
            }
        }
        #endregion

        #region Métodos

        private bool ValidarFormulario()
        {
            var erro = string.Empty;
            if (string.IsNullOrEmpty(txtMatricula.Text))
                erro += "Matrícula obrigatória!\n";
            if (!DateTime.TryParse(txtData.Text, out _))
                erro += "Data de Nascimento Inválida!\n";
            if (string.IsNullOrEmpty(txtEndereco.Text))
                erro += "Endereço obrigatória!\n";
            if (string.IsNullOrEmpty(txtBairro.Text))
                erro += "Bairro obrigatória!\n";
            if (string.IsNullOrEmpty(txtCidade.Text))
                erro += "Cidade obrigatória!\n";
            if (string.IsNullOrEmpty(txtSenha.Text))
                erro += "Senha obrigatória!\n";
            if (string.IsNullOrEmpty(erro))
                return true;
            else
            {
                MessageBox.Show(erro, "IFSP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void Salvar()
        {
            var recordLine = $"{txtMatricula.Text};{txtData.Text};" +
                             $"{txtNome.Text};{txtEndereco.Text};" +
                             $"{txtBairro.Text};{txtCidade.Text};" +
                             $"{cboEstado.Text};{txtSenha.Text}";
            if (!isAlteracao)
            {
                var file = new StreamWriter(alunosFileName, true);
                file.WriteLine(recordLine);
                file.Close();
            }
            else
            {

            }
                               
        }

        private void CarregaListView()
        {
            Cursor.Current = Cursors.WaitCursor;
            livAlunos.Columns.Clear();
            livAlunos.Columns.Add("Prontúario");
            livAlunos.Columns.Add("Dt.Nasc.");
            livAlunos.Columns.Add("Nome");
            livAlunos.Columns.Add("Endereço");
            livAlunos.Columns.Add("Bairro");
            livAlunos.Columns.Add("Cidade");
            
            var alunos = File.ReadAllLines(alunosFileName);
            foreach ( var line in alunos ) {
                var campos = line.Split(';');
                livAlunos.Items.Add(new ListViewItem(campos));

            };
            livAlunos.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            Cursor.Current = Cursors.Default;
        }
        #endregion
    }
}