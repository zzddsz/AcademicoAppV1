using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;
using System.Diagnostics.Eventing.Reader;

namespace AcademicoAppV1
{
    public partial class FormAluno : MaterialForm
    {
        string alunosFileName = "alunos.txt";
        bool isEditMode = false;
        int indexSelecionado = 0;
        public FormAluno()
        {
            InitializeComponent();
        }

        private void LimpaCampos()
        {
            isEditMode = false;
            foreach (var control in tabPageCadastro.Controls)
            {
                if (control is MaterialTextBoxEdit textBox)
                    textBox.Clear();
                if (control is MaterialMaskedTextBox maskedTextBox)
                    maskedTextBox.Clear();
            }
        }

        private void Salvar()
        {
            var line = $"{txtMatricula.Text};" +
                $"{txtDataNascimento.Text};" +
                $"{txtNome.Text};" +
                $"{txtEndereco.Text};" +
                $"{txtBairro.Text};" +
                $"{txtCidade.Text};" +
                $"{cboEstado.Text};" +
                $"{txtSenha.Text};";


            if (!isEditMode)
            {
                using (StreamWriter sw = new StreamWriter(alunosFileName, true))
                {
                    sw.WriteLine(line);
                }
            }
            else
            {
                var fileLines = File.ReadAllLines(alunosFileName).ToList();
                fileLines[indexSelecionado] = line;
                File.WriteAllLines(alunosFileName, fileLines);
            }
        }

        private bool ValidarFormulario()
        {
            var erro = "";
            if (string.IsNullOrEmpty(txtMatricula.Text))
            {
                erro += "Matricula deve ser informada!\n";
            }

            if (string.IsNullOrEmpty(txtNome.Text))
            {
                erro += "Nome deve ser informado!\n";
            }

            if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                erro += "Data de deve ser informada!\n";
            }

            if (!DateTime.TryParse(txtDataNascimento.Text, out _))
            {
                erro += "Data de Nascimento Inválida!\n";
            }

            if (string.IsNullOrEmpty(txtEndereco.Text))
            {
                erro += "Data de deve ser informado!\n";
            }

            if (string.IsNullOrEmpty(txtBairro.Text))
            {
                erro += "Bairro de deve ser informado!\n";
            }

            if (string.IsNullOrEmpty(txtCidade.Text))
            {
                erro += "Cidade de deve ser informada!\n";
            }

            if (string.IsNullOrEmpty(cboEstado.Text))
            {
                erro += "Estado deve ser informado!\n";
            }

            if (string.IsNullOrEmpty(txtSenha.Text))
            {
                erro += "Senha de deve ser informada!\n";
            }
            if (!string.IsNullOrEmpty(erro))
            {
                MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                return true;
            }
        }



        private void CarregalistView()
        {
            Cursor.Current = Cursors.WaitCursor;
            listViewConsulta.Columns.Clear();
            listViewConsulta.Items.Clear();
            listViewConsulta.Columns.Add("Matricula");
            listViewConsulta.Columns.Add("Data Nasc.");
            listViewConsulta.Columns.Add("Nome");
            listViewConsulta.Columns.Add("Endereço");
            listViewConsulta.Columns.Add("Bairro");
            listViewConsulta.Columns.Add("Cidade");
            listViewConsulta.Columns.Add("Estado");
            listViewConsulta.Columns.Add("Senha");
            var fileLines = File.ReadAllLines(alunosFileName);
            foreach (var line in fileLines)
            {
                var campos = line.Split(";");
                listViewConsulta.Items.Add(new ListViewItem(campos));
            }
            listViewConsulta.View = View.Details;
            Cursor.Current = Cursors.Default;
        }

        private void FormAluno_Load(object sender, EventArgs e)
        {

        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimpaCampos();

            tabControlConsulta.SelectedIndex = 0;
            txtMatricula.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Informações não salvas serão perdidas!\n" + "Deseja realmente cancelar?",
                "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpaCampos();
                tabControlConsulta.SelectedIndex = 1;

            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (ValidarFormulario())
            {
                Salvar();
                tabControlConsulta.SelectedIndex = 1;
            }
        }

        private void tabPageConsulta_Enter(object sender, EventArgs e)
        {
            CarregalistView();
        }

        private void Editar()
        {
            isEditMode = true;
            if (listViewConsulta.SelectedItems.Count > 0)
            {
                indexSelecionado = listViewConsulta.SelectedItems[0].Index;
                var item = listViewConsulta.SelectedItems[0];
                txtMatricula.Text = item.SubItems[0].Text;
                txtNome.Text = item.SubItems[1].Text;
                txtDataNascimento.Text = item.SubItems[2].Text;
                txtEndereco.Text = item.SubItems[3].Text;
                txtBairro.Text = item.SubItems[4].Text;
                txtCidade.Text = item.SubItems[5].Text;
                cboEstado.Text = item.SubItems[6].Text;
                txtSenha.Text = item.SubItems[7].Text;
                tabControlConsulta.SelectedIndex = 0;
                txtMatricula.Focus();
            }
            else
            {
                MessageBox.Show("Selecione algum registro!", "Atenção",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void listViewConsulta_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Editar();
        }

        private void Deletar()
        {
            if (MessageBox.Show(" Deseja realmente deletar?", "Pergunta",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var fileLines = File.ReadAllLines(alunosFileName).ToList();
                fileLines.RemoveAt(indexSelecionado);
                File.WriteAllLines(alunosFileName, fileLines);
            }
            else
            {
                MessageBox.Show("Selecione algum registro!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Deletar();
            CarregalistView();
        }
    }
}

