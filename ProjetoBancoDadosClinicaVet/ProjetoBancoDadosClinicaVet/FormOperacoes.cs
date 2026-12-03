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
                PreencherCombo(cmbRacaEspecie, "SELECT idEspecie, nome_especie FROM Especie ORDER BY nome_especie;", "nome_especie", "idEspecie");
                PreencherCombo(cmbAplAnimal, "SELECT idAnimal, nome FROM Animal ORDER BY nome;", "nome", "idAnimal");
                PreencherCombo(cmbAplVacina, "SELECT idvacina, nome_vacina FROM Vacina ORDER BY nome_vacina;", "nome_vacina", "idvacina");
                PreencherCombo(cmbAgAnimal, "SELECT idAnimal, nome FROM Animal ORDER BY nome;", "nome", "idAnimal");

                PreencherCombo(cmbConsAgendamento,
                    "SELECT idAgendamento, CONCAT('#', idAgendamento, ' - ', status) AS desc_ag FROM Agendamento ORDER BY idAgendamento DESC;",
                    "desc_ag", "idAgendamento");

                PreencherCombo(cmbConsVeterinario,
                    @"SELECT f.idFuncionario, f.nome
                      FROM Funcionario f
                      INNER JOIN Veterinario v ON v.Funcionario_idFuncionario = f.idFuncionario
                      ORDER BY f.nome;",
                    "nome", "idFuncionario");

                PreencherCombo(cmbServAgendamento,
                    "SELECT idAgendamento, CONCAT('#', idAgendamento, ' - ', status) AS desc_ag FROM Agendamento ORDER BY idAgendamento DESC;",
                    "desc_ag", "idAgendamento");

                PreencherCombo(cmbServTosador,
                    @"SELECT f.idFuncionario, f.nome
                      FROM Funcionario f
                      INNER JOIN Tosador t ON t.Funcionario_idFuncionario = f.idFuncionario
                      ORDER BY f.nome;",
                    "nome", "idFuncionario");

                PreencherCombo(cmbPrescConsulta,
                    "SELECT Agendamento_idAgendamento, CONCAT('Consulta (Agend. #', Agendamento_idAgendamento, ')') AS desc_c FROM Consulta ORDER BY Agendamento_idAgendamento DESC;",
                    "desc_c", "Agendamento_idAgendamento");

                PreencherCombo(cmbProntAnimal, "SELECT idAnimal, nome FROM Animal ORDER BY nome;", "nome", "idAnimal");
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
                dgvEspecies.DataSource = Banco.Consultar("SELECT idEspecie, nome_especie FROM Especie ORDER BY idEspecie DESC;");
                dgvRacas.DataSource = Banco.Consultar("SELECT idRaca, nome_raca, Especie_idEspecie FROM Raca ORDER BY idRaca DESC;");
                dgvVacinas.DataSource = Banco.Consultar("SELECT idvacina, nome_vacina, fabricante FROM Vacina ORDER BY idvacina DESC;");
                dgvAplicacoes.DataSource = Banco.Consultar("SELECT idAplicacao, Animal_idAnimal, Vacina_idvacina, data_aplicacao, data_proximo_retorno, validade, lote FROM Aplicacao_vacina ORDER BY idAplicacao DESC;");
                dgvAgendamentos.DataSource = Banco.Consultar("SELECT idAgendamento, Animal_idAnimal, data_inicio, data_fim, valor, status FROM Agendamento ORDER BY idAgendamento DESC;");
                dgvConsultas.DataSource = Banco.Consultar("SELECT Agendamento_idAgendamento, Veterinario_Funcionario_idFuncionario, sintomas, diagnostico FROM Consulta ORDER BY Agendamento_idAgendamento DESC;");
                dgvServicos.DataSource = Banco.Consultar("SELECT Agendamento_idAgendamento, Tosador_Funcionario_idFuncionario, tipo_servico, observacoes FROM Servico_estetico ORDER BY Agendamento_idAgendamento DESC;");
                dgvPrescricoes.DataSource = Banco.Consultar("SELECT idPrescricao, id_Consulta_Agendamento, medicamentos, posologia FROM Prescricao ORDER BY idPrescricao DESC;");
                dgvProntuarios.DataSource = Banco.Consultar("SELECT idProntuario, Animal_idAnimal, data_abertura, observacoes_gerais FROM Prontuario ORDER BY idProntuario DESC;");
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
            // 1. ESPÉCIE
            btnEspSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO Especie (nome_especie) VALUES (@nome);",
                    new Dictionary<string, object> { { "@nome", txtEspNome.Text.Trim() } });
                txtEspId.Clear(); txtEspNome.Clear();
            }, "Espécie cadastrada!");

            btnEspAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE Especie SET nome_especie = @nome WHERE idEspecie = @id;",
                    new Dictionary<string, object> { { "@nome", txtEspNome.Text.Trim() }, { "@id", int.Parse(txtEspId.Text) } });
            }, "Espécie atualizada!");

            btnEspExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM Especie WHERE idEspecie = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtEspId.Text) } });
                txtEspId.Clear(); txtEspNome.Clear();
            }, "Espécie excluída!");

            dgvEspecies.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvEspecies.Rows[e.RowIndex];
                txtEspId.Text = r.Cells["idEspecie"].Value?.ToString();
                txtEspNome.Text = r.Cells["nome_especie"].Value?.ToString();
            };

            // 2. RAÇA
            btnRacaSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO Raca (nome_raca, Especie_idEspecie) VALUES (@nome, @esp);",
                    new Dictionary<string, object> { { "@nome", txtRacaNome.Text.Trim() }, { "@esp", Convert.ToInt32(cmbRacaEspecie.SelectedValue) } });
                txtRacaId.Clear(); txtRacaNome.Clear();
            }, "Raça cadastrada!");

            btnRacaAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE Raca SET nome_raca = @nome, Especie_idEspecie = @esp WHERE idRaca = @id;",
                    new Dictionary<string, object> { { "@nome", txtRacaNome.Text.Trim() }, { "@esp", Convert.ToInt32(cmbRacaEspecie.SelectedValue) }, { "@id", int.Parse(txtRacaId.Text) } });
            }, "Raça atualizada!");

            btnRacaExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM Raca WHERE idRaca = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtRacaId.Text) } });
                txtRacaId.Clear(); txtRacaNome.Clear();
            }, "Raça excluída!");

            dgvRacas.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvRacas.Rows[e.RowIndex];
                txtRacaId.Text = r.Cells["idRaca"].Value?.ToString();
                txtRacaNome.Text = r.Cells["nome_raca"].Value?.ToString();
                if (int.TryParse(r.Cells["Especie_idEspecie"].Value?.ToString(), out int idEsp)) cmbRacaEspecie.SelectedValue = idEsp;
            };

            // 3. VACINA
            btnVacSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("INSERT INTO Vacina (nome_vacina, fabricante) VALUES (@nome, @fab);",
                    new Dictionary<string, object> { { "@nome", txtVacNome.Text.Trim() }, { "@fab", txtVacFabricante.Text.Trim() } });
                txtVacId.Clear(); txtVacNome.Clear(); txtVacFabricante.Clear();
            }, "Vacina cadastrada!");

            btnVacAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("UPDATE Vacina SET nome_vacina = @nome, fabricante = @fab WHERE idvacina = @id;",
                    new Dictionary<string, object> { { "@nome", txtVacNome.Text.Trim() }, { "@fab", txtVacFabricante.Text.Trim() }, { "@id", int.Parse(txtVacId.Text) } });
            }, "Vacina atualizada!");

            btnVacExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM Vacina WHERE idvacina = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtVacId.Text) } });
                txtVacId.Clear(); txtVacNome.Clear(); txtVacFabricante.Clear();
            }, "Vacina excluída!");

            dgvVacinas.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvVacinas.Rows[e.RowIndex];
                txtVacId.Text = r.Cells["idvacina"].Value?.ToString();
                txtVacNome.Text = r.Cells["nome_vacina"].Value?.ToString();
                txtVacFabricante.Text = r.Cells["fabricante"].Value?.ToString();
            };

            // 4. APLICAÇÃO DE VACINA
            btnAplSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                DateTime dtApl = DateTime.Parse(txtAplData.Text, _cultura).Date;
                DateTime dtRet = DateTime.TryParse(txtAplValidade.Text, _cultura, DateTimeStyles.None, out DateTime dVal)
                    ? dVal.Date
                    : dtApl.AddYears(1);

                Banco.ExecutarComando(
                    @"INSERT INTO Aplicacao_vacina
                      (data_aplicacao, data_proximo_retorno, validade, lote, Animal_idAnimal, Vacina_idvacina)
                      VALUES (@dt, @ret, @val, @lote, @ani, @vac);",
                    new Dictionary<string, object>
                    {
                        { "@dt", dtApl },
                        { "@ret", dtRet },
                        { "@val", 12 },
                        { "@lote", int.Parse(txtAplLote.Text.Trim()) },
                        { "@ani", Convert.ToInt32(cmbAplAnimal.SelectedValue) },
                        { "@vac", Convert.ToInt32(cmbAplVacina.SelectedValue) }
                    });
            }, "Aplicação registrada!");

            btnAplAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                int idApl = int.Parse(dgvAplicacoes.CurrentRow.Cells["idAplicacao"].Value.ToString());
                DateTime dtApl = DateTime.Parse(txtAplData.Text, _cultura).Date;
                DateTime dtRet = DateTime.TryParse(txtAplValidade.Text, _cultura, DateTimeStyles.None, out DateTime dVal)
                    ? dVal.Date
                    : dtApl.AddYears(1);

                Banco.ExecutarComando(
                    @"UPDATE Aplicacao_vacina SET
                        data_aplicacao = @dt,
                        data_proximo_retorno = @ret,
                        lote = @lote,
                        Animal_idAnimal = @ani,
                        Vacina_idvacina = @vac
                      WHERE idAplicacao = @id;",
                    new Dictionary<string, object>
                    {
                        { "@dt", dtApl },
                        { "@ret", dtRet },
                        { "@lote", int.Parse(txtAplLote.Text.Trim()) },
                        { "@ani", Convert.ToInt32(cmbAplAnimal.SelectedValue) },
                        { "@vac", Convert.ToInt32(cmbAplVacina.SelectedValue) },
                        { "@id", idApl }
                    });
            }, "Aplicação atualizada!");

            btnAplExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                int idApl = int.Parse(dgvAplicacoes.CurrentRow.Cells["idAplicacao"].Value.ToString());
                Banco.ExecutarComando("DELETE FROM Aplicacao_vacina WHERE idAplicacao = @id;",
                    new Dictionary<string, object> { { "@id", idApl } });
            }, "Aplicação excluída!");

            dgvAplicacoes.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvAplicacoes.Rows[e.RowIndex];
                if (int.TryParse(r.Cells["Animal_idAnimal"].Value?.ToString(), out int idA)) cmbAplAnimal.SelectedValue = idA;
                if (int.TryParse(r.Cells["Vacina_idvacina"].Value?.ToString(), out int idV)) cmbAplVacina.SelectedValue = idV;
                if (DateTime.TryParse(r.Cells["data_aplicacao"].Value?.ToString(), out DateTime dtA)) txtAplData.Text = dtA.ToString("dd/MM/yyyy", _cultura);
                if (DateTime.TryParse(r.Cells["data_proximo_retorno"].Value?.ToString(), out DateTime dtR)) txtAplValidade.Text = dtR.ToString("dd/MM/yyyy", _cultura);
                txtAplLote.Text = r.Cells["lote"].Value?.ToString();
            };

            // 5. AGENDAMENTO
            btnAgSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando(
                    @"INSERT INTO Agendamento (Animal_idAnimal, data_inicio, data_fim, valor, status)
                      VALUES (@ani, @ini, @fim, @val, @st);",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbAgAnimal.SelectedValue) },
                        { "@ini", DateTime.Parse(txtAgInicio.Text, _cultura) },
                        { "@fim", DateTime.Parse(txtAgFim.Text, _cultura) },
                        { "@val", decimal.Parse(txtAgValor.Text.Replace(',', '.'), CultureInfo.InvariantCulture) },
                        { "@st", (cmbAgStatus.SelectedItem?.ToString() ?? "agendado").ToLower() }
                    });
            }, "Agendamento cadastrado!");

            btnAgAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando(
                    @"UPDATE Agendamento SET
                        Animal_idAnimal = @ani,
                        data_inicio = @ini,
                        data_fim = @fim,
                        valor = @val,
                        status = @st
                      WHERE idAgendamento = @id;",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbAgAnimal.SelectedValue) },
                        { "@ini", DateTime.Parse(txtAgInicio.Text, _cultura) },
                        { "@fim", DateTime.Parse(txtAgFim.Text, _cultura) },
                        { "@val", decimal.Parse(txtAgValor.Text.Replace(',', '.'), CultureInfo.InvariantCulture) },
                        { "@st", (cmbAgStatus.SelectedItem?.ToString() ?? "agendado").ToLower() },
                        { "@id", int.Parse(txtAgId.Text) }
                    });
            }, "Agendamento atualizado!");

            btnAgExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM Agendamento WHERE idAgendamento = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtAgId.Text) } });
                txtAgId.Clear();
            }, "Agendamento excluído!");

            dgvAgendamentos.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvAgendamentos.Rows[e.RowIndex];
                txtAgId.Text = r.Cells["idAgendamento"].Value?.ToString();
                if (int.TryParse(r.Cells["Animal_idAnimal"].Value?.ToString(), out int idA)) cmbAgAnimal.SelectedValue = idA;
                if (DateTime.TryParse(r.Cells["data_inicio"].Value?.ToString(), out DateTime d1)) txtAgInicio.Text = d1.ToString("dd/MM/yyyy HH:mm", _cultura);
                if (DateTime.TryParse(r.Cells["data_fim"].Value?.ToString(), out DateTime d2)) txtAgFim.Text = d2.ToString("dd/MM/yyyy HH:mm", _cultura);
                txtAgValor.Text = r.Cells["valor"].Value?.ToString();
                string st = r.Cells["status"].Value?.ToString();
                if (cmbAgStatus.Items.Contains(st)) cmbAgStatus.SelectedItem = st;
            };

            // 6. CONSULTA
            btnConsSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando(
                    @"INSERT INTO Consulta (Agendamento_idAgendamento, Veterinario_Funcionario_idFuncionario, sintomas, diagnostico)
                      VALUES (@ag, @vet, @sint, @diag);",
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
                int idAg = int.TryParse(txtConsId.Text, out int parsed) ? parsed : Convert.ToInt32(cmbConsAgendamento.SelectedValue);
                Banco.ExecutarComando(
                    @"UPDATE Consulta SET
                        Veterinario_Funcionario_idFuncionario = @vet,
                        sintomas = @sint,
                        diagnostico = @diag
                      WHERE Agendamento_idAgendamento = @ag;",
                    new Dictionary<string, object>
                    {
                        { "@ag", idAg },
                        { "@vet", Convert.ToInt32(cmbConsVeterinario.SelectedValue) },
                        { "@sint", txtConsSintomas.Text.Trim() },
                        { "@diag", txtConsDiagnostico.Text.Trim() }
                    });
            }, "Consulta atualizada!");

            btnConsExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                int idAg = int.TryParse(txtConsId.Text, out int parsed) ? parsed : Convert.ToInt32(cmbConsAgendamento.SelectedValue);
                Banco.ExecutarComando("DELETE FROM Consulta WHERE Agendamento_idAgendamento = @ag;",
                    new Dictionary<string, object> { { "@ag", idAg } });
                txtConsId.Clear();
            }, "Consulta excluída!");

            dgvConsultas.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvConsultas.Rows[e.RowIndex];
                txtConsId.Text = r.Cells["Agendamento_idAgendamento"].Value?.ToString();
                if (int.TryParse(r.Cells["Agendamento_idAgendamento"].Value?.ToString(), out int idAg)) cmbConsAgendamento.SelectedValue = idAg;
                if (int.TryParse(r.Cells["Veterinario_Funcionario_idFuncionario"].Value?.ToString(), out int idVet)) cmbConsVeterinario.SelectedValue = idVet;
                txtConsSintomas.Text = r.Cells["sintomas"].Value?.ToString();
                txtConsDiagnostico.Text = r.Cells["diagnostico"].Value?.ToString();
            };

            // 7. SERVIÇO ESTÉTICO
            btnServSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando(
                    @"INSERT INTO Servico_estetico (Agendamento_idAgendamento, Tosador_Funcionario_idFuncionario, tipo_servico, observacoes)
                      VALUES (@ag, @tos, @tipo, @obs);",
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
                int idAg = int.TryParse(txtServId.Text, out int parsed) ? parsed : Convert.ToInt32(cmbServAgendamento.SelectedValue);
                Banco.ExecutarComando(
                    @"UPDATE Servico_estetico SET
                        Tosador_Funcionario_idFuncionario = @tos,
                        tipo_servico = @tipo,
                        observacoes = @obs
                      WHERE Agendamento_idAgendamento = @ag;",
                    new Dictionary<string, object>
                    {
                        { "@ag", idAg },
                        { "@tos", Convert.ToInt32(cmbServTosador.SelectedValue) },
                        { "@tipo", txtServTipo.Text.Trim() },
                        { "@obs", txtServObs.Text.Trim() }
                    });
            }, "Serviço estético atualizado!");

            btnServExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                int idAg = int.TryParse(txtServId.Text, out int parsed) ? parsed : Convert.ToInt32(cmbServAgendamento.SelectedValue);
                Banco.ExecutarComando("DELETE FROM Servico_estetico WHERE Agendamento_idAgendamento = @ag;",
                    new Dictionary<string, object> { { "@ag", idAg } });
                txtServId.Clear();
            }, "Serviço estético excluído!");

            dgvServicos.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvServicos.Rows[e.RowIndex];
                txtServId.Text = r.Cells["Agendamento_idAgendamento"].Value?.ToString();
                if (int.TryParse(r.Cells["Agendamento_idAgendamento"].Value?.ToString(), out int idAg)) cmbServAgendamento.SelectedValue = idAg;
                if (int.TryParse(r.Cells["Tosador_Funcionario_idFuncionario"].Value?.ToString(), out int idTos)) cmbServTosador.SelectedValue = idTos;
                txtServTipo.Text = r.Cells["tipo_servico"].Value?.ToString();
                txtServObs.Text = r.Cells["observacoes"].Value?.ToString();
            };

            // 8. PRESCRIÇÃO
            btnPrescSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando(
                    @"INSERT INTO Prescricao (id_Consulta_Agendamento, medicamentos, posologia)
                      VALUES (@cons, @med, @pos);",
                    new Dictionary<string, object>
                    {
                        { "@cons", Convert.ToInt32(cmbPrescConsulta.SelectedValue) },
                        { "@med", txtPrescMedicamentos.Text.Trim() },
                        { "@pos", txtPrescPosologia.Text.Trim() }
                    });
            }, "Prescrição cadastrada!");

            btnPrescAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando(
                    @"UPDATE Prescricao SET
                        id_Consulta_Agendamento = @cons,
                        medicamentos = @med,
                        posologia = @pos
                      WHERE idPrescricao = @id;",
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
                Banco.ExecutarComando("DELETE FROM Prescricao WHERE idPrescricao = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtPrescId.Text) } });
                txtPrescId.Clear();
            }, "Prescrição excluída!");

            dgvPrescricoes.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvPrescricoes.Rows[e.RowIndex];
                txtPrescId.Text = r.Cells["idPrescricao"].Value?.ToString();
                if (int.TryParse(r.Cells["id_Consulta_Agendamento"].Value?.ToString(), out int idC)) cmbPrescConsulta.SelectedValue = idC;
                txtPrescMedicamentos.Text = r.Cells["medicamentos"].Value?.ToString();
                txtPrescPosologia.Text = r.Cells["posologia"].Value?.ToString();
            };

            // 9. PRONTUÁRIO
            btnProntSalvar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando(
                    @"INSERT INTO Prontuario (Animal_idAnimal, data_abertura, observacoes_gerais)
                      VALUES (@ani, @dt, @obs);",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbProntAnimal.SelectedValue) },
                        { "@dt", DateTime.Parse(txtProntAbertura.Text, _cultura).Date },
                        { "@obs", txtProntObs.Text.Trim() }
                    });
            }, "Prontuário cadastrado!");

            btnProntAtualizar.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando(
                    @"UPDATE Prontuario SET
                        Animal_idAnimal = @ani,
                        data_abertura = @dt,
                        observacoes_gerais = @obs
                      WHERE idProntuario = @id;",
                    new Dictionary<string, object>
                    {
                        { "@ani", Convert.ToInt32(cmbProntAnimal.SelectedValue) },
                        { "@dt", DateTime.Parse(txtProntAbertura.Text, _cultura).Date },
                        { "@obs", txtProntObs.Text.Trim() },
                        { "@id", int.Parse(txtProntId.Text) }
                    });
            }, "Prontuário atualizado!");

            btnProntExcluir.Click += (s, e) => ExecutarSeguro(() =>
            {
                Banco.ExecutarComando("DELETE FROM Prontuario WHERE idProntuario = @id;",
                    new Dictionary<string, object> { { "@id", int.Parse(txtProntId.Text) } });
                txtProntId.Clear();
            }, "Prontuário excluído!");

            dgvProntuarios.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvProntuarios.Rows[e.RowIndex];
                txtProntId.Text = r.Cells["idProntuario"].Value?.ToString();
                if (int.TryParse(r.Cells["Animal_idAnimal"].Value?.ToString(), out int idA)) cmbProntAnimal.SelectedValue = idA;
                if (DateTime.TryParse(r.Cells["data_abertura"].Value?.ToString(), out DateTime dt)) txtProntAbertura.Text = dt.ToString("dd/MM/yyyy", _cultura);
                txtProntObs.Text = r.Cells["observacoes_gerais"].Value?.ToString();
            };
        }

        private void tabAgendamentos_Click(object sender, EventArgs e)
        {

        }
    }
}
