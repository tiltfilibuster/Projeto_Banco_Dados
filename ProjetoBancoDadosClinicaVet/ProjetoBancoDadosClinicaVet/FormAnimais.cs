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
    public partial class FormAnimais : Form
    {
        private readonly CultureInfo _cultura = new CultureInfo("pt-BR");
        public FormAnimais()
        {
            InitializeComponent();
            txtId.ReadOnly = true;

            Load += FormAnimais_Load;
            cmbEspecie.SelectedIndexChanged += cmbEspecie_SelectedIndexChanged;
            btnNovo.Click += (s, e) => { LimparCampos(); txtNome.Focus(); };
            btnSalvar.Click += btnSalvar_Click;
            btnAtualizar.Click += btnAtualizar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Click += (s, e) => LimparCampos();
            dgvAnimais.CellClick += dgvAnimais_CellClick;
        }

        private void FormAnimais_Load(object sender, EventArgs e)
        {
            CarregarTutores();
            CarregarEspecies();
            CarregarGrid();
            LimparCampos();
        }

        private void CarregarTutores()
        {
            try
            {
                DataTable dt = Banco.Consultar("SELECT idtutor, nome FROM Tutor ORDER BY nome;");

                DataRow linhaVazia = dt.NewRow();
                linhaVazia["idtutor"] = DBNull.Value;
                linhaVazia["nome"] = "(Sem tutor)";
                dt.Rows.InsertAt(linhaVazia, 0);

                cmbTutor.DisplayMember = "nome";
                cmbTutor.ValueMember = "idtutor";
                cmbTutor.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar tutores: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarEspecies()
        {
            try
            {
                DataTable dt = Banco.Consultar("SELECT idEspecie, nome_especie FROM Especie ORDER BY nome_especie;");
                cmbEspecie.DisplayMember = "nome_especie";
                cmbEspecie.ValueMember = "idEspecie";
                cmbEspecie.DataSource = dt;

                if (cmbEspecie.SelectedValue != null && int.TryParse(cmbEspecie.SelectedValue.ToString(), out int idEsp))
                    CarregarRacas(idEsp);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar espécies: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarRacas(int idEspecie)
        {
            try
            {
                var p = new Dictionary<string, object> { { "@idEspecie", idEspecie } };
                DataTable dt = Banco.Consultar(
                    "SELECT idRaca, nome_raca FROM Raca WHERE Especie_idEspecie = @idEspecie ORDER BY nome_raca;", p);

                cmbRaca.DisplayMember = "nome_raca";
                cmbRaca.ValueMember = "idRaca";
                cmbRaca.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar raças: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarGrid()
        {
            try
            {
                string sql = @"SELECT idAnimal, nome, sexo, peso, data_nascimento, Raca_idRaca, Tutor_idtutor
                             FROM Animal
                             ORDER BY idAnimal DESC;";
                dgvAnimais.DataSource = Banco.Consultar(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar animais: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos(out double peso, out DateTime? dataNasc)
        {
            peso = 0;
            dataNasc = null;

            if (string.IsNullOrWhiteSpace(txtSexo.Text))
            {
                MessageBox.Show("Informe o sexo do animal (ex: M ou F).", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSexo.Focus();
                return false;
            }

            if (!double.TryParse(txtPeso.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out peso) || peso <= 0)
            {
                MessageBox.Show("Informe um peso válido maior que zero.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPeso.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtDataNascimento.Text))
            {
                if (!DateTime.TryParse(txtDataNascimento.Text, _cultura, DateTimeStyles.None, out DateTime dtParsed))
                {
                    MessageBox.Show("Informe uma data de nascimento válida (ex: 10/05/2022).", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDataNascimento.Focus();
                    return false;
                }
                dataNasc = dtParsed.Date;
            }

            if (cmbRaca.SelectedValue == null)
            {
                MessageBox.Show("Selecione a raça do animal.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private Dictionary<string, object> ObterParametros(double peso, DateTime? dataNasc, bool incluirId = false)
        {
            object idTutorParam = DBNull.Value;
            if (cmbTutor.SelectedValue != null && cmbTutor.SelectedValue != DBNull.Value &&
                int.TryParse(cmbTutor.SelectedValue.ToString(), out int idTutor))
            {
                idTutorParam = idTutor;
            }

            var p = new Dictionary<string, object>
            {
                { "@nome", string.IsNullOrWhiteSpace(txtNome.Text) ? (object)DBNull.Value : txtNome.Text.Trim() },
                { "@sexo", txtSexo.Text.Trim() },
                { "@peso", peso },
                { "@data_nascimento", dataNasc.HasValue ? (object)dataNasc.Value : DBNull.Value },
                { "@Raca_idRaca", Convert.ToInt32(cmbRaca.SelectedValue) },
                { "@Tutor_idtutor", idTutorParam }
            };

            if (incluirId && int.TryParse(txtId.Text, out int id))
                p.Add("@idAnimal", id);

            return p;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out double peso, out DateTime? dataNasc)) return;

            try
            {
                string sql = @"INSERT INTO Animal (nome, sexo, peso, data_nascimento, Raca_idRaca, Tutor_idtutor)
                             VALUES (@nome, @sexo, @peso, @data_nascimento, @Raca_idRaca, @Tutor_idtutor);";

                int novoId = Banco.ExecutarEObterId(sql, ObterParametros(peso, dataNasc));
                txtId.Text = novoId.ToString();

                MessageBox.Show("Animal cadastrado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar animal: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbEspecie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEspecie.SelectedValue is int idEspecie)
                CarregarRacas(idEspecie);
            else if (cmbEspecie.SelectedValue != null && int.TryParse(cmbEspecie.SelectedValue.ToString(), out int idParsed))
                CarregarRacas(idParsed);
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out _))
            {
                MessageBox.Show("Selecione um animal na grade para atualizar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos(out double peso, out DateTime? dataNasc)) return;

            try
            {
                string sql = @"UPDATE Animal SET
                                nome = @nome,
                                sexo = @sexo,
                                peso = @peso,
                                data_nascimento = @data_nascimento,
                                Raca_idRaca = @Raca_idRaca,
                                Tutor_idtutor = @Tutor_idtutor
                             WHERE idAnimal = @idAnimal;";

                Banco.ExecutarComando(sql, ObterParametros(peso, dataNasc, incluirId: true));

                MessageBox.Show("Animal atualizado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar animal: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Selecione um animal na grade para excluir.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Deseja realmente excluir este animal?", "Confirmar Exclusão",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Banco.ExecutarComando("DELETE FROM Animal WHERE idAnimal = @idAnimal;",
                    new Dictionary<string, object> { { "@idAnimal", id } });

                MessageBox.Show("Animal excluído com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir animal: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAnimais_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvAnimais.Rows[e.RowIndex];
            txtId.Text = row.Cells["idAnimal"]?.Value?.ToString() ?? "";
            txtNome.Text = row.Cells["nome"]?.Value?.ToString() ?? "";
            txtSexo.Text = row.Cells["sexo"]?.Value?.ToString() ?? "";
            txtPeso.Text = row.Cells["peso"]?.Value?.ToString() ?? "";

            if (DateTime.TryParse(row.Cells["data_nascimento"]?.Value?.ToString(), out DateTime dt))
                txtDataNascimento.Text = dt.ToString("dd/MM/yyyy", _cultura);
            else
                txtDataNascimento.Text = "";

            if (row.Cells["Tutor_idtutor"]?.Value != null &&
                row.Cells["Tutor_idtutor"].Value != DBNull.Value &&
                int.TryParse(row.Cells["Tutor_idtutor"].Value.ToString(), out int idTutor))
            {
                cmbTutor.SelectedValue = idTutor;
            }
            else if (cmbTutor.Items.Count > 0)
            {
                cmbTutor.SelectedIndex = 0;
            }

            if (row.Cells["Raca_idRaca"]?.Value != null &&
                int.TryParse(row.Cells["Raca_idRaca"].Value.ToString(), out int idRaca))
            {
                cmbRaca.SelectedValue = idRaca;
            }
        }

        private void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtSexo.Clear();
            txtPeso.Clear();
            txtDataNascimento.Clear();
            if (cmbTutor.Items.Count > 0) cmbTutor.SelectedIndex = 0;
            if (cmbRaca.Items.Count > 0) cmbRaca.SelectedIndex = 0;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtNome.Focus();
        }
    }
}
