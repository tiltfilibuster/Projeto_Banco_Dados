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
    public partial class FormOperacoes : Form
    {
        private readonly CultureInfo _cultura = new CultureInfo("pt-BR");
        public FormOperacoes()
        {
            InitializeComponent();
            Load += FormOperacoes_Load;
            RegistrarEventos();
        }

        private void FormOperacoes_Load(object sender, EventArgs e)
        {
            cmbAgStatus.Items.Clear();
            cmbAgStatus.Items.AddRange(new object[] { "Agendado", "Concluído", "Cancelado" });
            cmbAgStatus.SelectedIndex = 0;

            RecarregarTudo();
        }

        private void RecarregarTudo()
        {
            CarregarCombos();
            CarregarGrids();
        }

        private void CarregarCombos()
        {
            try
            {
                PreencherCombo(cmbRacaEspecie, "SELECT id_especie, nome_especie FROM especie ORDER BY nome_especie;", "nome_especie", "id_especie");
                PreencherCombo(cmbAplAnimal, "SELECT id_animal, nome FROM animal ORDER BY nome;", "nome", "id_animal");
                PreencherCombo(cmbAplVacina, "SELECT id_vacina, nome_vacina FROM vacina ORDER BY nome_vacina;", "nome_vacina", "id_vacina");
                PreencherCombo(cmbAgAnimal, "SELECT id_animal, nome FROM animal ORDER BY nome;", "nome", "id_animal");
                PreencherCombo(cmbConsAgendamento, "SELECT id_agendamento, CONCAT('#', id_agendamento, ' - ', status) AS desc_ag FROM agendamento ORDER BY id_agendamento DESC;", "desc_ag", "id_agendamento");
                PreencherCombo(cmbConsVeterinario, "SELECT id_funcionario, nome FROM funcionario WHERE cargo = 'Veterinário' ORDER BY nome;", "nome", "id_funcionario");
                PreencherCombo(cmbServAgendamento, "SELECT id_agendamento, CONCAT('#', id_agendamento, ' - ', status) AS desc_ag FROM agendamento ORDER BY id_agendamento DESC;", "desc_ag", "id_agendamento");
                PreencherCombo(cmbServTosador, "SELECT id_funcionario, nome FROM funcionario WHERE cargo = 'Tosador' ORDER BY nome;", "nome", "id_funcionario");
                PreencherCombo(cmbPrescConsulta, "SELECT id_consulta, CONCAT('Consulta #', id_consulta) AS desc_c FROM consulta ORDER BY id_consulta DESC;", "desc_c", "id_consulta");
                PreencherCombo(cmbProntAnimal, "SELECT id_animal, nome FROM animal ORDER BY nome;", "nome", "id_animal");
                PreencherCombo(cmbProntAgendamento, "SELECT id_agendamento, CONCAT('#', id_agendamento) AS desc_ag FROM agendamento ORDER BY id_agendamento DESC;", "desc_ag", "id_agendamento");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar listas de seleção: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PreencherCombo(ComboBox cmb, string sql, string display, string value)
        {
            if (cmb == null) return;
            DataTable dt = Banco.Consultar(sql);
            cmb.DisplayMember = display;
            cmb.ValueMember = value;
            cmb.DataSource = dt;
        }

        private void CarregarGrids()
        {
            try
            {
                dgvEspecies.DataSource = Banco.Consultar("SELECT id_especie, nome_especie FROM especie ORDER BY id_especie DESC;");
                dgvRacas.DataSource = Banco.Consultar("SELECT id_raca, nome_raca, id_especie FROM raca ORDER BY id_raca DESC;");
                dgvVacinas.DataSource = Banco.Consultar("SELECT id_vacina, nome_vacina, fabricante FROM vacina ORDER BY id_vacina DESC;");
                dgvAplicacoes.DataSource = Banco.Consultar("SELECT id_animal, id_vacina, data_aplicacao, validade, lote FROM aplicacao ORDER BY data_aplicacao DESC;");
                dgvAgendamentos.DataSource = Banco.Consultar("SELECT id_agendamento, id_animal, data_inicio, data_fim, valor, status FROM agendamento ORDER BY id_agendamento DESC;");
                dgvConsultas.DataSource = Banco.Consultar("SELECT id_consulta, id_agendamento, id_veterinario, sintomas, diagnostico FROM consulta ORDER BY id_consulta DESC;");
                dgvServicos.DataSource = Banco.Consultar("SELECT id_servico, id_agendamento, id_tosador, tipo_servico, observacoes FROM servico_estetico ORDER BY id_servico DESC;");
                dgvPrescricoes.DataSource = Banco.Consultar("SELECT id_prescricao, id_consulta, medicamentos, posologia FROM prescricao ORDER BY id_prescricao DESC;");
                dgvProntuarios.DataSource = Banco.Consultar("SELECT id_prontuario, id_animal, id_agendamento, data_abertura, observacoes_gerais FROM prontuario ORDER BY id_prontuario DESC;");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar tabelas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExecutarSeguro(Action acao, string msgSucesso)
        {
            try
            {
                acao();
                MessageBox.Show(msgSucesso, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RecarregarTudo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro na operação: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegistrarEventos()
        {
            btnEspSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO especie (nome_especie) VALUES (@nome);",
                    new Dictionary<string, object> { { "@nome", txtEspNome.Text.Trim() } });
                txtEspId.Clear(); txtEspNome.Clear();
            }, "Espécie cadastrada!");

            btnEspAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE especie SET nome_especie = @nome WHERE id_especie = @id;",
                    new Dictionary<string, object> { { "@nome", txtEspNome.Text.Trim() }, { "@id", int.Parse(txtEspId.Text) } });
            }, "Espécie atualizada!");

            btnEspExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM especie WHERE id_especie = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtEspId.Text) } });
                txtEspId.Clear(); txtEspNome.Clear();
            }, "Espécie excluída!");

            dgvEspecies.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvEspecies.Rows[e.RowIndex];
                txtEspId.Text = r.Cells["id_especie"].Value?.ToString();
                txtEspNome.Text = r.Cells["nome_especie"].Value?.ToString();
            };

            btnRacaSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO raca (nome_raca, id_especie) VALUES (@nome, @esp);",
                    new Dictionary<string, object> { { "@nome", txtRacaNome.Text.Trim() }, { "@esp", Convert.ToInt32(cmbRacaEspecie.SelectedValue) } });
                txtRacaId.Clear(); txtRacaNome.Clear();
            }, "Raça cadastrada!");

            btnRacaAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE raca SET nome_raca = @nome, id_especie = @esp WHERE id_raca = @id;",
                    new Dictionary<string, object> { { "@nome", txtRacaNome.Text.Trim() }, { "@esp", Convert.ToInt32(cmbRacaEspecie.SelectedValue) }, { "@id", int.Parse(txtRacaId.Text) } });
            }, "Raça atualizada!");

            btnRacaExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM raca WHERE id_raca = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtRacaId.Text) } });
                txtRacaId.Clear(); txtRacaNome.Clear();
            }, "Raça excluída!");

            dgvRacas.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvRacas.Rows[e.RowIndex];
                txtRacaId.Text = r.Cells["id_raca"].Value?.ToString();
                txtRacaNome.Text = r.Cells["nome_raca"].Value?.ToString();
                if (int.TryParse(r.Cells["id_especie"].Value?.ToString(), out int idEsp)) cmbRacaEspecie.SelectedValue = idEsp;
            };

            btnVacSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO vacina (nome_vacina, fabricante) VALUES (@nome, @fab);",
                    new Dictionary<string, object> { { "@nome", txtVacNome.Text.Trim() }, { "@fab", txtVacFabricante.Text.Trim() } });
                txtVacId.Clear(); txtVacNome.Clear(); txtVacFabricante.Clear();
            }, "Vacina cadastrada!");

            btnVacAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE vacina SET nome_vacina = @nome, fabricante = @fab WHERE id_vacina = @id;",
                    new Dictionary<string, object> { { "@nome", txtVacNome.Text.Trim() }, { "@fab", txtVacFabricante.Text.Trim() }, { "@id", int.Parse(txtVacId.Text) } });
            }, "Vacina atualizada!");

            btnVacExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM vacina WHERE id_vacina = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtVacId.Text) } });
                txtVacId.Clear(); txtVacNome.Clear(); txtVacFabricante.Clear();
            }, "Vacina excluída!");

            dgvVacinas.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvVacinas.Rows[e.RowIndex];
                txtVacId.Text = r.Cells["id_vacina"].Value?.ToString();
                txtVacNome.Text = r.Cells["nome_vacina"].Value?.ToString();
                txtVacFabricante.Text = r.Cells["fabricante"].Value?.ToString();
            };

            btnAplSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO aplicacao (id_animal, id_vacina, data_aplicacao, validade, lote) VALUES (@ani, @vac, @dt, @val, @lote);",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbAplAnimal.SelectedValue) },
                        { "@vac", Convert.ToInt32(cmbAplVacina.SelectedValue) },
                        { "@dt", DateTime.Parse(txtAplData.Text, _cultura).Date },
                        { "@val", DateTime.Parse(txtAplValidade.Text, _cultura).Date },
                        { "@lote", txtAplLote.Text.Trim() }
                    });
            }, "Aplicação registrada!");

            btnAplAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE aplicacao SET validade = @val, lote = @lote WHERE id_animal = @ani AND id_vacina = @vac AND data_aplicacao = @dt;",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbAplAnimal.SelectedValue) },
                        { "@vac", Convert.ToInt32(cmbAplVacina.SelectedValue) },
                        { "@dt", DateTime.Parse(txtAplData.Text, _cultura).Date },
                        { "@val", DateTime.Parse(txtAplValidade.Text, _cultura).Date },
                        { "@lote", txtAplLote.Text.Trim() }
                    });
            }, "Aplicação atualizada!");

            btnAplExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM aplicacao WHERE id_animal = @ani AND id_vacina = @vac AND data_aplicacao = @dt;",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbAplAnimal.SelectedValue) },
                        { "@vac", Convert.ToInt32(cmbAplVacina.SelectedValue) },
                        { "@dt", DateTime.Parse(txtAplData.Text, _cultura).Date }
                    });
            }, "Aplicação excluída!");

            dgvAplicacoes.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvAplicacoes.Rows[e.RowIndex];
                if (int.TryParse(r.Cells["id_animal"].Value?.ToString(), out int idA)) cmbAplAnimal.SelectedValue = idA;
                if (int.TryParse(r.Cells["id_vacina"].Value?.ToString(), out int idV)) cmbAplVacina.SelectedValue = idV;
                if (DateTime.TryParse(r.Cells["data_aplicacao"].Value?.ToString(), out DateTime dtA)) txtAplData.Text = dtA.ToString("dd/MM/yyyy", _cultura);
                if (DateTime.TryParse(r.Cells["validade"].Value?.ToString(), out DateTime dtV)) txtAplValidade.Text = dtV.ToString("dd/MM/yyyy", _cultura);
                txtAplLote.Text = r.Cells["lote"].Value?.ToString();
            };

            btnAgSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO agendamento (id_animal, data_inicio, data_fim, valor, status) VALUES (@ani, @ini, @fim, @val, @st);",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbAgAnimal.SelectedValue) },
                        { "@ini", DateTime.Parse(txtAgInicio.Text, _cultura) },
                        { "@fim", DateTime.Parse(txtAgFim.Text, _cultura) },
                        { "@val", decimal.Parse(txtAgValor.Text.Replace(',', '.'), CultureInfo.InvariantCulture) },
                        { "@st", cmbAgStatus.SelectedItem?.ToString() ?? "Agendado" }
                    });
            }, "Agendamento cadastrado!");

            btnAgAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE agendamento SET id_animal = @ani, data_inicio = @ini, data_fim = @fim, valor = @val, status = @st WHERE id_agendamento = @id;",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbAgAnimal.SelectedValue) },
                        { "@ini", DateTime.Parse(txtAgInicio.Text, _cultura) },
                        { "@fim", DateTime.Parse(txtAgFim.Text, _cultura) },
                        { "@val", decimal.Parse(txtAgValor.Text.Replace(',', '.'), CultureInfo.InvariantCulture) },
                        { "@st", cmbAgStatus.SelectedItem?.ToString() ?? "Agendado" },
                        { "@id", int.Parse(txtAgId.Text) }
                    });
            }, "Agendamento atualizado!");

            btnAgExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM agendamento WHERE id_agendamento = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtAgId.Text) } });
                txtAgId.Clear();
            }, "Agendamento excluído!");

            dgvAgendamentos.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvAgendamentos.Rows[e.RowIndex];
                txtAgId.Text = r.Cells["id_agendamento"].Value?.ToString();
                if (int.TryParse(r.Cells["id_animal"].Value?.ToString(), out int idA)) cmbAgAnimal.SelectedValue = idA;
                if (DateTime.TryParse(r.Cells["data_inicio"].Value?.ToString(), out DateTime d1)) txtAgInicio.Text = d1.ToString("dd/MM/yyyy HH:mm", _cultura);
                if (DateTime.TryParse(r.Cells["data_fim"].Value?.ToString(), out DateTime d2)) txtAgFim.Text = d2.ToString("dd/MM/yyyy HH:mm", _cultura);
                txtAgValor.Text = r.Cells["valor"].Value?.ToString();
                cmbAgStatus.SelectedItem = r.Cells["status"].Value?.ToString();
            };

            btnConsSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO consulta (id_agendamento, id_veterinario, sintomas, diagnostico) VALUES (@ag, @vet, @sint, @diag);",
                    new Dictionary<string, object>
                    {
                        { "@ag", Convert.ToInt32(cmbConsAgendamento.SelectedValue) },
                        { "@vet", Convert.ToInt32(cmbConsVeterinario.SelectedValue) },
                        { "@sint", txtConsSintomas.Text.Trim() },
                        { "@diag", txtConsDiagnostico.Text.Trim() }
                    });
            }, "Consulta registrada!");

            btnConsAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE consulta SET id_agendamento = @ag, id_veterinario = @vet, sintomas = @sint, diagnostico = @diag WHERE id_consulta = @id;",
                    new Dictionary<string, object>
                    {
                        { "@ag", Convert.ToInt32(cmbConsAgendamento.SelectedValue) },
                        { "@vet", Convert.ToInt32(cmbConsVeterinario.SelectedValue) },
                        { "@sint", txtConsSintomas.Text.Trim() },
                        { "@diag", txtConsDiagnostico.Text.Trim() },
                        { "@id", int.Parse(txtConsId.Text) }
                    });
            }, "Consulta atualizada!");

            btnConsExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM consulta WHERE id_consulta = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtConsId.Text) } });
                txtConsId.Clear();
            }, "Consulta excluída!");

            dgvConsultas.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvConsultas.Rows[e.RowIndex];
                txtConsId.Text = r.Cells["id_consulta"].Value?.ToString();
                if (int.TryParse(r.Cells["id_agendamento"].Value?.ToString(), out int idAg)) cmbConsAgendamento.SelectedValue = idAg;
                if (int.TryParse(r.Cells["id_veterinario"].Value?.ToString(), out int idVet)) cmbConsVeterinario.SelectedValue = idVet;
                txtConsSintomas.Text = r.Cells["sintomas"].Value?.ToString();
                txtConsDiagnostico.Text = r.Cells["diagnostico"].Value?.ToString();
            };

            btnServSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO servico_estetico (id_agendamento, id_tosador, tipo_servico, observacoes) VALUES (@ag, @tos, @tipo, @obs);",
                    new Dictionary<string, object>
                    {
                        { "@ag", Convert.ToInt32(cmbServAgendamento.SelectedValue) },
                        { "@tos", Convert.ToInt32(cmbServTosador.SelectedValue) },
                        { "@tipo", txtServTipo.Text.Trim() },
                        { "@obs", txtServObs.Text.Trim() }
                    });
            }, "Serviço estético registrado!");

            btnServAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE servico_estetico SET id_agendamento = @ag, id_tosador = @tos, tipo_servico = @tipo, observacoes = @obs WHERE id_servico = @id;",
                    new Dictionary<string, object>
                    {
                        { "@ag", Convert.ToInt32(cmbServAgendamento.SelectedValue) },
                        { "@tos", Convert.ToInt32(cmbServTosador.SelectedValue) },
                        { "@tipo", txtServTipo.Text.Trim() },
                        { "@obs", txtServObs.Text.Trim() },
                        { "@id", int.Parse(txtServId.Text) }
                    });
            }, "Serviço estético atualizado!");

            btnServExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM servico_estetico WHERE id_servico = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtServId.Text) } });
                txtServId.Clear();
            }, "Serviço estético excluído!");

            dgvServicos.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvServicos.Rows[e.RowIndex];
                txtServId.Text = r.Cells["id_servico"].Value?.ToString();
                if (int.TryParse(r.Cells["id_agendamento"].Value?.ToString(), out int idAg)) cmbServAgendamento.SelectedValue = idAg;
                if (int.TryParse(r.Cells["id_tosador"].Value?.ToString(), out int idTos)) cmbServTosador.SelectedValue = idTos;
                txtServTipo.Text = r.Cells["tipo_servico"].Value?.ToString();
                txtServObs.Text = r.Cells["observacoes"].Value?.ToString();
            };

            btnPrescSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO prescricao (id_consulta, medicamentos, posologia) VALUES (@cons, @med, @pos);",
                    new Dictionary<string, object>
                    {
                        { "@cons", Convert.ToInt32(cmbPrescConsulta.SelectedValue) },
                        { "@med", txtPrescMedicamentos.Text.Trim() },
                        { "@pos", txtPrescPosologia.Text.Trim() }
                    });
            }, "Prescrição cadastrada!");

            btnPrescAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE prescricao SET id_consulta = @cons, medicamentos = @med, posologia = @pos WHERE id_prescricao = @id;",
                    new Dictionary<string, object>
                    {
                        { "@cons", Convert.ToInt32(cmbPrescConsulta.SelectedValue) },
                        { "@med", txtPrescMedicamentos.Text.Trim() },
                        { "@pos", txtPrescPosologia.Text.Trim() },
                        { "@id", int.Parse(txtPrescId.Text) }
                    });
            }, "Prescrição atualizada!");

            btnPrescExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM prescricao WHERE id_prescricao = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtPrescId.Text) } });
                txtPrescId.Clear();
            }, "Prescrição excluída!");

            dgvPrescricoes.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvPrescricoes.Rows[e.RowIndex];
                txtPrescId.Text = r.Cells["id_prescricao"].Value?.ToString();
                if (int.TryParse(r.Cells["id_consulta"].Value?.ToString(), out int idC)) cmbPrescConsulta.SelectedValue = idC;
                txtPrescMedicamentos.Text = r.Cells["medicamentos"].Value?.ToString();
                txtPrescPosologia.Text = r.Cells["posologia"].Value?.ToString();
            };

            btnProntSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO prontuario (id_animal, id_agendamento, data_abertura, observacoes_gerais) VALUES (@ani, @ag, @dt, @obs);",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbProntAnimal.SelectedValue) },
                        { "@ag", Convert.ToInt32(cmbProntAgendamento.SelectedValue) },
                        { "@dt", DateTime.Parse(txtProntAbertura.Text, _cultura).Date },
                        { "@obs", txtProntObs.Text.Trim() }
                    });
            }, "Prontuário cadastrado!");

            btnProntAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE prontuario SET id_animal = @ani, id_agendamento = @ag, data_abertura = @dt, observacoes_gerais = @obs WHERE id_prontuario = @id;",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbProntAnimal.SelectedValue) },
                        { "@ag", Convert.ToInt32(cmbProntAgendamento.SelectedValue) },
                        { "@dt", DateTime.Parse(txtProntAbertura.Text, _cultura).Date },
                        { "@obs", txtProntObs.Text.Trim() },
                        { "@id", int.Parse(txtProntId.Text) }
                    });
            }, "Prontuário atualizado!");

            btnProntExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM prontuario WHERE id_prontuario = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtProntId.Text) } });
                txtProntId.Clear();
            }, "Prontuário excluído!");

            dgvProntuarios.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvProntuarios.Rows[e.RowIndex];
                txtProntId.Text = r.Cells["id_prontuario"].Value?.ToString();
                if (int.TryParse(r.Cells["id_animal"].Value?.ToString(), out int idA)) cmbProntAnimal.SelectedValue = idA;
                if (int.TryParse(r.Cells["id_agendamento"].Value?.ToString(), out int idAg)) cmbProntAgendamento.SelectedValue = idAg;
                if (DateTime.TryParse(r.Cells["data_abertura"].Value?.ToString(), out DateTime dt)) txtProntAbertura.Text = dt.ToString("dd/MM/yyyy", _cultura);
                txtProntObs.Text = r.Cells["observacoes_gerais"].Value?.ToString();
            };
        }

        private void tabAgendamentos_Click(object sender, EventArgs e)
        {

        }
    }
}
