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
                DataTable dt = Banco.Consultar("SELECT id_tutor, nome FROM tutor ORDER BY nome;");
                cmbTutor.DisplayMember = "nome";
                cmbTutor.ValueMember = "id_tutor";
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
                DataTable dt = Banco.Consultar("SELECT id_especie, nome_especie FROM especie ORDER BY nome_especie;");
                cmbEspecie.DisplayMember = "nome_especie";
                cmbEspecie.ValueMember = "id_especie";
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
                var p = new Dictionary<string, object> { { "@id_especie", idEspecie } };
                DataTable dt = Banco.Consultar(
                    "SELECT id_raca, nome_raca FROM raca WHERE id_especie = @id_especie ORDER BY nome_raca;", p);

                cmbRaca.DisplayMember = "nome_raca";
                cmbRaca.ValueMember = "id_raca";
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
                string sql = @"SELECT id_animal, nome, sexo, peso, data_nascimento, id_tutor, id_raca
                             FROM animal
                             ORDER BY id_animal DESC;";
                dgvAnimais.DataSource = Banco.Consultar(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar animais: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarCampos(out decimal peso, out DateTime dataNasc)
        {
            peso = 0;
            dataNasc = DateTime.Today;

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do animal.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPeso.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out peso) || peso <= 0)
            {
                MessageBox.Show("Informe um peso válido maior que zero.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPeso.Focus();
                return false;
            }

            if (!DateTime.TryParse(txtDataNascimento.Text, _cultura, DateTimeStyles.None, out dataNasc))
            {
                MessageBox.Show("Informe uma data de nascimento válida (ex: 10/05/2022).", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDataNascimento.Focus();
                return false;
            }

            if (cmbTutor.SelectedValue == null || cmbRaca.SelectedValue == null)
            {
                MessageBox.Show("Selecione o tutor e a raça.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private Dictionary<string, object> ObterParametros(decimal peso, DateTime dataNasc, bool incluirId = false)
        {
            var p = new Dictionary<string, object>
            {
                { "@nome", txtNome.Text.Trim() },
                { "@sexo", txtSexo.Text.Trim() },
                { "@peso", peso },
                { "@data_nascimento", dataNasc.Date },
                { "@id_tutor", Convert.ToInt32(cmbTutor.SelectedValue) },
                { "@id_raca", Convert.ToInt32(cmbRaca.SelectedValue) }
            };

            if (incluirId && int.TryParse(txtId.Text, out int id))
                p.Add("@id_animal", id);

            return p;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out decimal peso, out DateTime dataNasc)) return;

            try
            {
                string sql = @"INSERT INTO animal (nome, sexo, peso, data_nascimento, id_tutor, id_raca)
                             VALUES (@nome, @sexo, @peso, @data_nascimento, @id_tutor, @id_raca);";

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

            if (!ValidarCampos(out decimal peso, out DateTime dataNasc)) return;

            try
            {
                string sql = @"UPDATE animal SET
                                nome = @nome,
                                sexo = @sexo,
                                peso = @peso,
                                data_nascimento = @data_nascimento,
                                id_tutor = @id_tutor,
                                id_raca = @id_raca
                             WHERE id_animal = @id_animal;";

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
                Banco.ExecutarComando("DELETE FROM animal WHERE id_animal = @id_animal;",
                    new Dictionary<string, object> { { "@id_animal", id } });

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
            txtId.Text = row.Cells["id_animal"]?.Value?.ToString() ?? "";
            txtNome.Text = row.Cells["nome"]?.Value?.ToString() ?? "";
            txtSexo.Text = row.Cells["sexo"]?.Value?.ToString() ?? "";
            txtPeso.Text = row.Cells["peso"]?.Value?.ToString() ?? "";

            if (DateTime.TryParse(row.Cells["data_nascimento"]?.Value?.ToString(), out DateTime dt))
                txtDataNascimento.Text = dt.ToString("dd/MM/yyyy", _cultura);
            else
                txtDataNascimento.Text = "";

            if (row.Cells["id_tutor"]?.Value != null && int.TryParse(row.Cells["id_tutor"].Value.ToString(), out int idTutor))
                cmbTutor.SelectedValue = idTutor;

            if (row.Cells["id_raca"]?.Value != null && int.TryParse(row.Cells["id_raca"].Value.ToString(), out int idRaca))
                cmbRaca.SelectedValue = idRaca;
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
