using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoBancoDadosClinicaVet
{
    public partial class FormFuncionarios : Form
    {
        public FormFuncionarios()
        {
            InitializeComponent();
            txtId.ReadOnly = true;

            Load += FormFuncionarios_Load;
            cmbCargo.SelectedIndexChanged += cmbCargo_SelectedIndexChanged;
            btnNovo.Click += (s, e) => { LimparCampos(); txtNome.Focus(); };
            btnSalvar.Click += btnSalvar_Click;
            btnAtualizar.Click += btnAtualizar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Click += (s, e) => LimparCampos();
            dgvFuncionarios.CellClick += dgvFuncionarios_CellClick;
        }

        private void FormFuncionarios_Load(object sender, EventArgs e)
        {
            cmbCargo.Items.Clear();
            cmbCargo.Items.AddRange(new object[] { "Veterinário", "Tosador", "Auxiliar" });
            cmbCargo.SelectedIndex = 0;

            CarregarGrid();
            LimparCampos();
        }

        private void cmbCargo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string cargo = cmbCargo.SelectedItem?.ToString() ?? "";
            txtDetalheCargo.Enabled = (cargo == "Veterinário" || cargo == "Tosador");
            if (!txtDetalheCargo.Enabled)
                txtDetalheCargo.Clear();
        }

        private void CarregarGrid()
        {
            try
            {
                string sql = @"SELECT id_funcionario, nome, cpf, email, salario, cep, logradouro, numero,
                                      tel_fixo, tel_celular, cargo, detalhe_cargo
                             FROM funcionario
                             ORDER BY id_funcionario DESC;";
                dgvFuncionarios.DataSource = Banco.Consultar(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar funcionários: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos(out decimal salario)
        {
            salario = 0;

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do funcionário.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return false;
            }

            if (!decimal.TryParse(txtSalario.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out salario) || salario <= 0)
            {
                MessageBox.Show("Informe um salário válido maior que zero.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalario.Focus();
                return false;
            }

            string cargo = cmbCargo.SelectedItem?.ToString() ?? "";
            if (cargo == "Veterinário" && string.IsNullOrWhiteSpace(txtDetalheCargo.Text))
            {
                MessageBox.Show("Informe o CRMV do veterinário.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDetalheCargo.Focus();
                return false;
            }

            return true;
        }

        private Dictionary<string, object> ObterParametros(decimal salario, bool incluirId = false)
        {
            string cargo = cmbCargo.SelectedItem?.ToString() ?? "Auxiliar";
            object detalhe = (cargo == "Veterinário" || cargo == "Tosador") && !string.IsNullOrWhiteSpace(txtDetalheCargo.Text)
                ? (object)txtDetalheCargo.Text.Trim()
                : DBNull.Value;

            var p = new Dictionary<string, object>
            {
                { "@nome", txtNome.Text.Trim() },
                { "@cpf", txtCpf.Text.Trim() },
                { "@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim() },
                { "@salario", salario },
                { "@cep", string.IsNullOrWhiteSpace(txtCep.Text) ? (object)DBNull.Value : txtCep.Text.Trim() },
                { "@logradouro", string.IsNullOrWhiteSpace(txtLogradouro.Text) ? (object)DBNull.Value : txtLogradouro.Text.Trim() },
                { "@numero", string.IsNullOrWhiteSpace(txtNumero.Text) ? (object)DBNull.Value : txtNumero.Text.Trim() },
                { "@tel_fixo", string.IsNullOrWhiteSpace(txtTelFixo.Text) ? (object)DBNull.Value : txtTelFixo.Text.Trim() },
                { "@tel_celular", string.IsNullOrWhiteSpace(txtTelCelular.Text) ? (object)DBNull.Value : txtTelCelular.Text.Trim() },
                { "@cargo", cargo },
                { "@detalhe_cargo", detalhe }
            };

            if (incluirId && int.TryParse(txtId.Text, out int id))
                p.Add("@id_funcionario", id);

            return p;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out decimal salario)) return;

            try
            {
                string sql = @"INSERT INTO funcionario
                             (nome, cpf, email, salario, cep, logradouro, numero, tel_fixo, tel_celular, cargo, detalhe_cargo)
                             VALUES
                             (@nome, @cpf, @email, @salario, @cep, @logradouro, @numero, @tel_fixo, @tel_celular, @cargo, @detalhe_cargo);";

                int novoId = Banco.ExecutarEObterId(sql, ObterParametros(salario));
                txtId.Text = novoId.ToString();

                MessageBox.Show("Funcionário cadastrado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar funcionário: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out _))
            {
                MessageBox.Show("Selecione um funcionário na grade para atualizar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos(out decimal salario)) return;

            try
            {
                string sql = @"UPDATE funcionario SET
                                nome = @nome,
                                cpf = @cpf,
                                email = @email,
                                salario = @salario,
                                cep = @cep,
                                logradouro = @logradouro,
                                numero = @numero,
                                tel_fixo = @tel_fixo,
                                tel_celular = @tel_celular,
                                cargo = @cargo,
                                detalhe_cargo = @detalhe_cargo
                             WHERE id_funcionario = @id_funcionario;";

                Banco.ExecutarComando(sql, ObterParametros(salario, incluirId: true));

                MessageBox.Show("Funcionário atualizado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar funcionário: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Selecione um funcionário na grade para excluir.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Deseja realmente excluir este funcionário?", "Confirmar Exclusão",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Banco.ExecutarComando("DELETE FROM funcionario WHERE id_funcionario = @id_funcionario;",
                    new Dictionary<string, object> { { "@id_funcionario", id } });

                MessageBox.Show("Funcionário excluído com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir funcionário: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvFuncionarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvFuncionarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvFuncionarios.Rows[e.RowIndex];
            txtId.Text = row.Cells["id_funcionario"]?.Value?.ToString() ?? "";
            txtNome.Text = row.Cells["nome"]?.Value?.ToString() ?? "";
            txtCpf.Text = row.Cells["cpf"]?.Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["email"]?.Value?.ToString() ?? "";
            txtSalario.Text = row.Cells["salario"]?.Value?.ToString() ?? "";
            txtCep.Text = row.Cells["cep"]?.Value?.ToString() ?? "";
            txtLogradouro.Text = row.Cells["logradouro"]?.Value?.ToString() ?? "";
            txtNumero.Text = row.Cells["numero"]?.Value?.ToString() ?? "";
            txtTelFixo.Text = row.Cells["tel_fixo"]?.Value?.ToString() ?? "";
            txtTelCelular.Text = row.Cells["tel_celular"]?.Value?.ToString() ?? "";

            string cargo = row.Cells["cargo"]?.Value?.ToString() ?? "Auxiliar";
            if (cmbCargo.Items.Contains(cargo))
                cmbCargo.SelectedItem = cargo;

            txtDetalheCargo.Text = row.Cells["detalhe_cargo"]?.Value?.ToString() ?? "";
        }

        private void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtCpf.Clear();
            txtEmail.Clear();
            txtSalario.Clear();
            txtCep.Clear();
            txtLogradouro.Clear();
            txtNumero.Clear();
            txtTelFixo.Clear();
            txtTelCelular.Clear();
            txtDetalheCargo.Clear();
            if (cmbCargo.Items.Count > 0) cmbCargo.SelectedIndex = 0;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtNome.Focus();
        }
    }
}
