using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace ProjetoBancoDadosClinicaVet
{
    public partial class FormConsultas : Form
    {
        private readonly List<ItemConsulta> _consultas = new List<ItemConsulta>();
        public FormConsultas()
        {
            InitializeComponent();

            Load += FormConsultas_Load;
            cmbConsultas.SelectedIndexChanged += cmbConsultas_SelectedIndexChanged;
            btnExecutarConsulta.Click += (s, e) => ExecutarSelecionada();
            btnExportarExcel.Click += btnExportarExcel_Click;
        }

        private void FormConsultas_Load(object sender, EventArgs e)
        {
            CarregarListaConsultas();
            cmbConsultas.DataSource = _consultas;
            cmbConsultas.DisplayMember = "Titulo";
        }

        private void CarregarListaConsultas()
        {
            _consultas.Clear();

            _consultas.Add(new ItemConsulta
            {
                Titulo = "01. Animais cadastrados com seus tutores, espécies e raças",
                Sql = @"-- Pergunta 1: Quais animais estão cadastrados e quem são seus respectivos tutores, espécies e raças?
SELECT a.idAnimal, a.nome AS animal, a.sexo, a.peso,
       e.nome_especie AS especie, r.nome_raca AS raca,
       t.nome AS tutor, t.telefone
FROM Animal a
LEFT JOIN Tutor t ON a.Tutor_idtutor = t.idtutor
INNER JOIN Raca r ON a.Raca_idRaca = r.idRaca
INNER JOIN Especie e ON r.Especie_idEspecie = e.idEspecie
ORDER BY t.nome, a.nome;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "02. Histórico de agendamentos e faturamento por status",
                Sql = @"-- Pergunta 2: Qual o total de agendamentos e o valor acumulado por status de atendimento?
SELECT status, COUNT(*) AS qtd_agendamentos, SUM(valor) AS faturamento_total, AVG(valor) AS ticket_medio
FROM Agendamento
GROUP BY status
ORDER BY faturamento_total DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "03. Consultas veterinárias realizadas com diagnóstico e profissional",
                Sql = @"-- Pergunta 3: Quais consultas foram realizadas, qual o diagnóstico e qual veterinário atendeu?
SELECT c.Agendamento_idAgendamento, ag.data_inicio, a.nome AS animal, f.nome AS veterinario,
       c.sintomas, c.diagnostico
FROM Consulta c
INNER JOIN Agendamento ag ON c.Agendamento_idAgendamento = ag.idAgendamento
INNER JOIN Animal a ON ag.Animal_idAnimal = a.idAnimal
INNER JOIN Funcionario f ON c.Veterinario_Funcionario_idFuncionario = f.idFuncionario
ORDER BY ag.data_inicio DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "04. Serviços estéticos realizados por tosador",
                Sql = @"-- Pergunta 4: Quantos e quais serviços estéticos cada tosador realizou?
SELECT f.nome AS tosador, s.tipo_servico, COUNT(*) AS total_servicos, SUM(ag.valor) AS receita_gerada
FROM Servico_estetico s
INNER JOIN Funcionario f ON s.Tosador_Funcionario_idFuncionario = f.idFuncionario
INNER JOIN Agendamento ag ON s.Agendamento_idAgendamento = ag.idAgendamento
GROUP BY f.nome, s.tipo_servico
ORDER BY total_servicos DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "05. Histórico de vacinação dos animais e lotes aplicados",
                Sql = @"-- Pergunta 5: Quais vacinas cada animal recebeu, em qual data, próximo retorno e lote?
SELECT a.nome AS animal, t.nome AS tutor, v.nome_vacina, v.fabricante,
       ap.data_aplicacao, ap.data_proximo_retorno, ap.lote
FROM Aplicacao_vacina ap
INNER JOIN Animal a ON ap.Animal_idAnimal = a.idAnimal
LEFT JOIN Tutor t ON a.Tutor_idtutor = t.idtutor
INNER JOIN Vacina v ON ap.Vacina_idvacina = v.idvacina
ORDER BY ap.data_aplicacao DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "06. Tutores sem nenhum agendamento registrado (caso de borda)",
                Sql = @"-- Pergunta 6: Quais tutores cadastrados ainda não possuem agendamentos para seus animais?
SELECT t.idtutor, t.nome AS tutor, t.email, t.telefone
FROM Tutor t
LEFT JOIN Animal a ON a.Tutor_idtutor = t.idtutor
LEFT JOIN Agendamento ag ON ag.Animal_idAnimal = a.idAnimal
WHERE ag.idAgendamento IS NULL;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "07. Vacinas cadastradas que nunca foram aplicadas",
                Sql = @"-- Pergunta 7: Existem vacinas cadastradas que ainda não tiveram nenhuma aplicação?
SELECT v.idvacina, v.nome_vacina, v.fabricante
FROM Vacina v
LEFT JOIN Aplicacao_vacina ap ON v.idvacina = ap.Vacina_idvacina
WHERE ap.idAplicacao IS NULL;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "08. Prescrições médicas emitidas por consulta",
                Sql = @"-- Pergunta 8: Quais medicamentos e posologias foram prescritos em cada consulta?
SELECT p.idPrescricao, a.nome AS animal, f.nome AS veterinario,
       c.diagnostico, p.medicamentos, p.posologia
FROM Prescricao p
INNER JOIN Consulta c ON p.id_Consulta_Agendamento = c.Agendamento_idAgendamento
INNER JOIN Agendamento ag ON c.Agendamento_idAgendamento = ag.idAgendamento
INNER JOIN Animal a ON ag.Animal_idAnimal = a.idAnimal
INNER JOIN Funcionario f ON c.Veterinario_Funcionario_idFuncionario = f.idFuncionario;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "09. Prontuários abertos com observações gerais",
                Sql = @"-- Pergunta 9: Qual o histórico de prontuários abertos por animal?
SELECT pr.idProntuario, pr.data_abertura, a.nome AS animal, t.nome AS tutor,
       pr.observacoes_gerais
FROM Prontuario pr
INNER JOIN Animal a ON pr.Animal_idAnimal = a.idAnimal
LEFT JOIN Tutor t ON a.Tutor_idtutor = t.idtutor
ORDER BY pr.data_abertura DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "10. Ranking de tutores que mais gastaram na clínica",
                Sql = @"-- Pergunta 10: Quais tutores geraram maior receita total em agendamentos concluídos?
SELECT t.idtutor, t.nome AS tutor, COUNT(ag.idAgendamento) AS atendimentos, SUM(ag.valor) AS total_gasto
FROM Tutor t
INNER JOIN Animal a ON a.Tutor_idtutor = t.idtutor
INNER JOIN Agendamento ag ON ag.Animal_idAnimal = a.idAnimal
WHERE ag.status = 'concluído'
GROUP BY t.idtutor, t.nome
ORDER BY total_gasto DESC;"
            });
        }

        private void cmbConsultas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbConsultas.SelectedItem is ItemConsulta item)
            {
                txtSqlExibido.Text = item.Sql;
            }
        }

        private void ExecutarSelecionada()
        {
            if (!(cmbConsultas.SelectedItem is ItemConsulta item)) return;

            try
            {
                dgvResultado.DataSource = Banco.Consultar(item.Sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao executar consulta: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (!(dgvResultado.DataSource is DataTable dt) || dt.Rows.Count == 0)
            {
                MessageBox.Show("Execute uma consulta com resultados antes de exportar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Exportar Relatório para Excel (CSV)";
                sfd.Filter = "Planilha CSV (*.csv)|*.csv";
                sfd.FileName = $"Relatorio_ClinicaVet_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();

                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        sb.Append(EscaparCsv(dt.Columns[i].ColumnName));
                        if (i < dt.Columns.Count - 1) sb.Append(";");
                    }
                    sb.AppendLine();

                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            sb.Append(EscaparCsv(row[i]?.ToString() ?? ""));
                            if (i < dt.Columns.Count - 1) sb.Append(";");
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = sfd.FileName,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao exportar relatório: {ex.Message}", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

            private string EscaparCsv(string valor)
        {
            if (valor.Contains(";") || valor.Contains("\"") || valor.Contains("\n"))
                return $"\"{valor.Replace("\"", "\"\"")}\"";
            return valor;
        }

        private class ItemConsulta
        {
            public string Titulo { get; set; }
            public string Sql { get; set; }
        }
    
    }
}
