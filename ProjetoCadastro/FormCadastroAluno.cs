using ReaLTaiizor.Child.Material;
using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;

namespace ProjetoCadastro
{
    public partial class FormCadastroAluno : MaterialForm
    {

        #region Variáveis
        string alunosFileName = "alunos.txt";
        bool isAlteracao = false;
        int indexSelecionado = 0;

        #endregion

        #region Construtor

        public FormCadastroAluno()
        {
            InitializeComponent();
        }

        #endregion

        #region Evento de Form
        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (ValidarFormulario()) // método de validação
            {
                Salvar();//método para salvar em arq. txt
                TabControlCadastro.SelectedIndex = 1; //muda pra segunda página
            }
        }

        private void livAlunos_Enter(object sender, EventArgs e)
        {
            CarregaListView();
        }

        private void livAlunos_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Editar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show("Atenção: Informações não salvas serão perdidas. \nDeseja Canselar?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
            if (resposta)
            {
                LimpaCampos();
                TabControlCadastro.SelectedIndex = 1;
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimpaCampos();
            TabControlCadastro.SelectedIndex = 0;

        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (livAlunos.SelectedIndices.Count > 0)
            {
                var resposta = MessageBox.Show("Deseja realmente excluir o aluno selecionado?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
                if (resposta)
                {
                    indexSelecionado = livAlunos.SelectedItems[0].Index;
                    Excluir();
                    CarregaListView();
                }
            }
            else
            {
                MessageBox.Show("Selecione algum aluno!", "Atenção!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                var alunos = File.ReadAllLines(alunosFileName);
                alunos[indexSelecionado] = recordLine;
                File.WriteAllLines(alunosFileName, alunos);
            }

        }

        private void CarregaListView()
        {
            Cursor.Current = Cursors.WaitCursor;
            livAlunos.View = View.Details;
            livAlunos.FullRowSelect = true;
            livAlunos.Items.Clear();
            livAlunos.Columns.Clear();
            livAlunos.Columns.Add("Prontúario");
            livAlunos.Columns.Add("Dt.Nasc.");
            livAlunos.Columns.Add("Nome");
            livAlunos.Columns.Add("Endereço");
            livAlunos.Columns.Add("Bairro");
            livAlunos.Columns.Add("Cidade");
            livAlunos.Columns.Add("Estado");

            var alunos = File.ReadAllLines(alunosFileName);
            foreach (var line in alunos)
            {
                var campos = line.Split(';');
                livAlunos.Items.Add(new ListViewItem(campos));

            }
            livAlunos.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            Cursor.Current = Cursors.Default;
        }

        private void Editar()
        {
            if (livAlunos.SelectedIndices.Count > 0)
            {
                indexSelecionado = livAlunos.SelectedItems[0].Index;
                isAlteracao = true;
                var item = livAlunos.SelectedItems[0];
                txtMatricula.Text = item.SubItems[0].Text;
                txtData.Text = item.SubItems[1].Text;
                txtNome.Text = item.SubItems[2].Text;
                txtEndereco.Text = item.SubItems[3].Text;
                txtBairro.Text = item.SubItems[4].Text;
                txtCidade.Text = item.SubItems[5].Text;
                cboEstado.Text = item.SubItems[6].Text;
                txtSenha.Text = item.SubItems[7].Text;
                TabControlCadastro.SelectedIndex = 0;
                txtMatricula.Focus();


            }
            else
            {
                MessageBox.Show("Selecione algum aluno!", "Atenção!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void LimpaCampos()
        {
            isAlteracao = false;
            foreach (var control in tabPageCadastro.Controls)
            {
                if (control is MaterialTextBoxEdit) ((MaterialTextBoxEdit)control).Clear();
                if (control is MaterialMaskedTextBox) ((MaterialMaskedTextBox)control).Clear();
            }
        }

        private void Excluir()
        {
            var alunos = File.ReadAllLines(alunosFileName).ToList();
            alunos.RemoveAt(indexSelecionado);
            File.WriteAllLines(alunosFileName, alunos);
        }
        #endregion
    }
}