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
                string sql = @"SELECT
                                f.idFuncionario,
                                f.nome,
                                f.cpf,
                                f.email,
                                f.salario,
                                f.end_cep,
                                f.end_logradouro,
                                f.end_numero,
                                f.telefone,
                                CASE
                                    WHEN v.Funcionario_idFuncionario IS NOT NULL THEN 'Veterinário'
                                    WHEN t.Funcionario_idFuncionario IS NOT NULL THEN 'Tosador'
                                    WHEN a.Funcionario_idFuncionario IS NOT NULL THEN 'Auxiliar'
                                    ELSE 'Sem especialização'
                                END AS cargo,
                                COALESCE(v.crmv, t.especialidade, '') AS detalhe_cargo
                             FROM Funcionario f
                             LEFT JOIN Veterinario v ON v.Funcionario_idFuncionario = f.idFuncionario
                             LEFT JOIN Tosador t ON t.Funcionario_idFuncionario = f.idFuncionario
                             LEFT JOIN Auxiliar_veteninario a ON a.Funcionario_idFuncionario = f.idFuncionario
                             ORDER BY f.idFuncionario DESC;";

                dgvFuncionarios.DataSource = Banco.Consultar(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar funcionários: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos(out decimal salario, out int numeroEnd)
        {
            salario = 0;
            numeroEnd = 0;

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do funcionário.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCpf.Text))
            {
                MessageBox.Show("Informe o CPF do funcionário.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCpf.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Informe o e-mail do funcionário.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            string tel = ObterTelefoneTexto();
            if (string.IsNullOrWhiteSpace(tel))
            {
                MessageBox.Show("Informe o telefone do funcionário.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtSalario.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out salario) || salario <= 0)
            {
                MessageBox.Show("Informe um salário válido maior que zero.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalario.Focus();
                return false;
            }

            if (!int.TryParse(txtNumero.Text.Trim(), out numeroEnd))
            {
                MessageBox.Show("Informe um número de endereço inteiro válido.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumero.Focus();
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

            if (cargo == "Tosador" && string.IsNullOrWhiteSpace(txtDetalheCargo.Text))
            {
                MessageBox.Show("Informe a especialidade do tosador.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDetalheCargo.Focus();
                return false;
            }

            return true;
        }

        private string ObterTelefoneTexto()
        {
            if (!string.IsNullOrWhiteSpace(txtTelCelular.Text))
                return txtTelCelular.Text.Trim();

            return txtTelFixo.Text.Trim();
        }

        private Dictionary<string, object> ObterParametrosFuncionario(decimal salario, int numeroEnd, bool incluirId = false)
        {
            var p = new Dictionary<string, object>
            {
                { "@nome", txtNome.Text.Trim() },
                { "@cpf", txtCpf.Text.Trim() },
                { "@email", txtEmail.Text.Trim() },
                { "@telefone", ObterTelefoneTexto() },
                { "@salario", salario },
                { "@end_logradouro", txtLogradouro.Text.Trim() },
                { "@end_numero", numeroEnd },
                { "@end_cep", txtCep.Text.Trim() }
            };

            if (incluirId && int.TryParse(txtId.Text, out int id))
                p.Add("@idFuncionario", id);

            return p;
        }

        private void SincronizarEspecializacao(int idFuncionario)
        {
            string cargo = cmbCargo.SelectedItem?.ToString() ?? "Auxiliar";
            var pId = new Dictionary<string, object> { { "@idFunc", idFuncionario } };

            Banco.ExecutarComando("DELETE FROM Veterinario WHERE Funcionario_idFuncionario = @idFunc;", pId);
            Banco.ExecutarComando("DELETE FROM Tosador WHERE Funcionario_idFuncionario = @idFunc;", pId);
            Banco.ExecutarComando("DELETE FROM Auxiliar_veteninario WHERE Funcionario_idFuncionario = @idFunc;", pId);

            if (cargo == "Veterinário")
            {
                Banco.ExecutarComando(
                    "INSERT INTO Veterinario (crmv, Funcionario_idFuncionario) VALUES (@crmv, @idFunc);",
                    new Dictionary<string, object>
                    {
                        { "@crmv", txtDetalheCargo.Text.Trim() },
                        { "@idFunc", idFuncionario }
                    });
            }
            else if (cargo == "Tosador")
            {
                Banco.ExecutarComando(
                    "INSERT INTO Tosador (especialidade, Funcionario_idFuncionario) VALUES (@esp, @idFunc);",
                    new Dictionary<string, object>
                    {
                        { "@esp", txtDetalheCargo.Text.Trim() },
                        { "@idFunc", idFuncionario }
                    });
            }
            else
            {
                Banco.ExecutarComando(
                    "INSERT INTO Auxiliar_veteninario (Funcionario_idFuncionario) VALUES (@idFunc);",
                    pId);
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out decimal salario, out int numeroEnd)) return;

            try
            {
                string sql = @"INSERT INTO Funcionario
                             (nome, email, cpf, telefone, salario, end_logradouro, end_numero, end_cep)
                             VALUES
                             (@nome, @email, @cpf, @telefone, @salario, @end_logradouro, @end_numero, @end_cep);";

                int novoId = Banco.ExecutarEObterId(sql, ObterParametrosFuncionario(salario, numeroEnd));
                SincronizarEspecializacao(novoId);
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
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Selecione um funcionário na grade para atualizar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos(out decimal salario, out int numeroEnd)) return;

            try
            {
                string sql = @"UPDATE Funcionario SET
                                nome = @nome,
                                email = @email,
                                cpf = @cpf,
                                telefone = @telefone,
                                salario = @salario,
                                end_logradouro = @end_logradouro,
                                end_numero = @end_numero,
                                end_cep = @end_cep
                             WHERE idFuncionario = @idFuncionario;";

                Banco.ExecutarComando(sql, ObterParametrosFuncionario(salario, numeroEnd, incluirId: true));
                SincronizarEspecializacao(id);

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
                var p = new Dictionary<string, object> { { "@idFunc", id } };
                Banco.ExecutarComando("DELETE FROM Veterinario WHERE Funcionario_idFuncionario = @idFunc;", p);
                Banco.ExecutarComando("DELETE FROM Tosador WHERE Funcionario_idFuncionario = @idFunc;", p);
                Banco.ExecutarComando("DELETE FROM Auxiliar_veteninario WHERE Funcionario_idFuncionario = @idFunc;", p);
                Banco.ExecutarComando("DELETE FROM Funcionario WHERE idFuncionario = @idFunc;", p);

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
            txtId.Text = row.Cells["idFuncionario"]?.Value?.ToString() ?? "";
            txtNome.Text = row.Cells["nome"]?.Value?.ToString() ?? "";
            txtCpf.Text = row.Cells["cpf"]?.Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["email"]?.Value?.ToString() ?? "";
            txtSalario.Text = row.Cells["salario"]?.Value?.ToString() ?? "";
            txtCep.Text = row.Cells["end_cep"]?.Value?.ToString() ?? "";
            txtLogradouro.Text = row.Cells["end_logradouro"]?.Value?.ToString() ?? "";
            txtNumero.Text = row.Cells["end_numero"]?.Value?.ToString() ?? "";
            txtTelCelular.Text = row.Cells["telefone"]?.Value?.ToString() ?? "";
            txtTelFixo.Text = "";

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
