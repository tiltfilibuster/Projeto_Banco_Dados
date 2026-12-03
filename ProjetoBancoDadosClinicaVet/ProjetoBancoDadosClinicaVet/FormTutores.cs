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
                // Ajuste os nomes das colunas conforme o SQL do seu colega quando o banco rodar
                string sql = @"SELECT id_tutor, nome, cpf, email, cep, logradouro, numero, tel_fixo, tel_celular
                             FROM tutor
                             ORDER BY id_tutor DESC;";

                dgvTutores.DataSource = Banco.Consultar(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar tutores: {ex.Message}",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos()
        {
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

            return true;
        }

        private Dictionary<string, object> ObterParametros(bool incluirId = false)
        {
            var p = new Dictionary<string, object>
            {
                { "@nome", txtNome.Text.Trim() },
                { "@cpf", txtCpf.Text.Trim() },
                { "@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim() },
                { "@cep", string.IsNullOrWhiteSpace(txtCep.Text) ? (object)DBNull.Value : txtCep.Text.Trim() },
                { "@logradouro", string.IsNullOrWhiteSpace(txtLogradouro.Text) ? (object)DBNull.Value : txtLogradouro.Text.Trim() },
                { "@numero", string.IsNullOrWhiteSpace(txtNumero.Text) ? (object)DBNull.Value : txtNumero.Text.Trim() },
                { "@tel_fixo", string.IsNullOrWhiteSpace(txtTelFixo.Text) ? (object)DBNull.Value : txtTelFixo.Text.Trim() },
                { "@tel_celular", string.IsNullOrWhiteSpace(txtTelCelular.Text) ? (object)DBNull.Value : txtTelCelular.Text.Trim() }
            };

            if (incluirId && int.TryParse(txtId.Text, out int id))
            {
                p.Add("@id_tutor", id);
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
            if (!ValidarCampos()) return;

            try
            {
                string sql = @"INSERT INTO tutor
                             (nome, cpf, email, cep, logradouro, numero, tel_fixo, tel_celular)
                             VALUES
                             (@nome, @cpf, @email, @cep, @logradouro, @numero, @tel_fixo, @tel_celular);";

                int novoId = Banco.ExecutarEObterId(sql, ObterParametros());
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

            if (!ValidarCampos()) return;

            try
            {
                string sql = @"UPDATE tutor SET
                                nome = @nome,
                                cpf = @cpf,
                                email = @email,
                                cep = @cep,
                                logradouro = @logradouro,
                                numero = @numero,
                                tel_fixo = @tel_fixo,
                                tel_celular = @tel_celular
                             WHERE id_tutor = @id_tutor;";

                Banco.ExecutarComando(sql, ObterParametros(incluirId: true));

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
                string sql = "DELETE FROM tutor WHERE id_tutor = @id_tutor;";
                Banco.ExecutarComando(sql, new Dictionary<string, object> { { "@id_tutor", id } });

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
            txtId.Text = linha.Cells["id_tutor"]?.Value?.ToString() ?? "";
            txtNome.Text = linha.Cells["nome"]?.Value?.ToString() ?? "";
            txtCpf.Text = linha.Cells["cpf"]?.Value?.ToString() ?? "";
            txtEmail.Text = linha.Cells["email"]?.Value?.ToString() ?? "";
            txtCep.Text = linha.Cells["cep"]?.Value?.ToString() ?? "";
            txtLogradouro.Text = linha.Cells["logradouro"]?.Value?.ToString() ?? "";
            txtNumero.Text = linha.Cells["numero"]?.Value?.ToString() ?? "";
            txtTelFixo.Text = linha.Cells["tel_fixo"]?.Value?.ToString() ?? "";
            txtTelCelular.Text = linha.Cells["tel_celular"]?.Value?.ToString() ?? "";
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
