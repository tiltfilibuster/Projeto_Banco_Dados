using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoBancoDadosClinicaVet
{
    public partial class FormTutores : Form
    {
        public FormTutores()
        {
            InitializeComponent();

            txtId.ReadOnly = true;

            Load += FormTutores_Load;
            btnNovo.Click += btnNovo_Click;
            btnSalvar.Click += btnSalvar_Click;
            btnAtualizar.Click += btnAtualizar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Click += (s, e) => LimparCampos();
            dgvTutores.CellClick += dgvTutores_CellClick;
        }

        private void FormTutores_Load(object sender, EventArgs e)
        {
            CarregarGrid();
            LimparCampos();
        }

        private void CarregarGrid()
        {
            try
            {
                string sql = @"SELECT idtutor, nome, cpf, email, end_logradouro, end_numero, end_cep, telefone
                             FROM Tutor
                             ORDER BY idtutor DESC;";

                dgvTutores.DataSource = Banco.Consultar(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar tutores: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos(out int? numeroEnd)
        {
            numeroEnd = null;

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do tutor.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCpf.Text))
            {
                MessageBox.Show("Informe o CPF do tutor.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCpf.Focus();
                return false;
            }

            string tel = ObterTelefoneTexto();
            if (string.IsNullOrWhiteSpace(tel))
            {
                MessageBox.Show("Informe o telefone do tutor.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtNumero.Text))
            {
                if (!int.TryParse(txtNumero.Text.Trim(), out int num))
                {
                    MessageBox.Show("O número do endereço deve ser um número inteiro.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNumero.Focus();
                    return false;
                }
                numeroEnd = num;
            }

            return true;
        }

        private string ObterTelefoneTexto()
        {
            if (!string.IsNullOrWhiteSpace(txtTelCelular.Text))
                return txtTelCelular.Text.Trim();

            return txtTelFixo.Text.Trim();
        }

        private Dictionary<string, object> ObterParametros(int? numeroEnd, bool incluirId = false)
        {
            var p = new Dictionary<string, object>
            {
                { "@nome", txtNome.Text.Trim() },
                { "@cpf", txtCpf.Text.Trim() },
                { "@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim() },
                { "@end_logradouro", string.IsNullOrWhiteSpace(txtLogradouro.Text) ? (object)DBNull.Value : txtLogradouro.Text.Trim() },
                { "@end_numero", numeroEnd.HasValue ? (object)numeroEnd.Value : DBNull.Value },
                { "@end_cep", string.IsNullOrWhiteSpace(txtCep.Text) ? (object)DBNull.Value : txtCep.Text.Trim() },
                { "@telefone", ObterTelefoneTexto() }
            };

            if (incluirId && int.TryParse(txtId.Text, out int id))
            {
                p.Add("@idtutor", id);
            }

            return p;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtNome.Focus();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out int? numeroEnd)) return;

            try
            {
                string sql = @"INSERT INTO Tutor
                             (nome, cpf, email, end_logradouro, end_numero, end_cep, telefone)
                             VALUES
                             (@nome, @cpf, @email, @end_logradouro, @end_numero, @end_cep, @telefone);";

                int novoId = Banco.ExecutarEObterId(sql, ObterParametros(numeroEnd));
                txtId.Text = novoId.ToString();

                MessageBox.Show("Tutor cadastrado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar tutor: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Selecione um tutor na grade para atualizar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos(out int? numeroEnd)) return;

            try
            {
                string sql = @"UPDATE Tutor SET
                                nome = @nome,
                                cpf = @cpf,
                                email = @email,
                                end_logradouro = @end_logradouro,
                                end_numero = @end_numero,
                                end_cep = @end_cep,
                                telefone = @telefone
                             WHERE idtutor = @idtutor;";

                Banco.ExecutarComando(sql, ObterParametros(numeroEnd, incluirId: true));

                MessageBox.Show("Tutor atualizado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar tutor: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Selecione um tutor na grade para excluir.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacao = MessageBox.Show("Deseja realmente excluir este tutor?",
                "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao != DialogResult.Yes) return;

            try
            {
                string sql = "DELETE FROM Tutor WHERE idtutor = @idtutor;";
                Banco.ExecutarComando(sql, new Dictionary<string, object> { { "@idtutor", id } });

                MessageBox.Show("Tutor excluído com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir tutor: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTutores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow linha = dgvTutores.Rows[e.RowIndex];
            txtId.Text = linha.Cells["idtutor"]?.Value?.ToString() ?? "";
            txtNome.Text = linha.Cells["nome"]?.Value?.ToString() ?? "";
            txtCpf.Text = linha.Cells["cpf"]?.Value?.ToString() ?? "";
            txtEmail.Text = linha.Cells["email"]?.Value?.ToString() ?? "";
            txtCep.Text = linha.Cells["end_cep"]?.Value?.ToString() ?? "";
            txtLogradouro.Text = linha.Cells["end_logradouro"]?.Value?.ToString() ?? "";
            txtNumero.Text = linha.Cells["end_numero"]?.Value?.ToString() ?? "";

            string tel = linha.Cells["telefone"]?.Value?.ToString() ?? "";
            txtTelCelular.Text = tel;
            txtTelFixo.Text = "";
        }

        private void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtCpf.Clear();
            txtEmail.Clear();
            txtCep.Clear();
            txtLogradouro.Clear();
            txtNumero.Clear();
            txtTelFixo.Clear();
            txtTelCelular.Clear();
        }
    }
}
