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
SELECT a.id_animal, a.nome AS animal, a.sexo, a.peso,
       e.nome_especie AS especie, r.nome_raca AS raca,
       t.nome AS tutor, t.tel_celular
FROM animal a
INNER JOIN tutor t ON a.id_tutor = t.id_tutor
INNER JOIN raca r ON a.id_raca = r.id_raca
INNER JOIN especie e ON r.id_especie = e.id_especie
ORDER BY t.nome, a.nome;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "02. Histórico de agendamentos e faturamento por status",
                Sql = @"-- Pergunta 2: Qual o total de agendamentos e o valor acumulado por status de atendimento?
SELECT status, COUNT(*) AS qtd_agendamentos, SUM(valor) AS faturamento_total, AVG(valor) AS ticket_medio
FROM agendamento
GROUP BY status
ORDER BY faturamento_total DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "03. Consultas veterinárias realizadas com diagnóstico e profissional",
                Sql = @"-- Pergunta 3: Quais consultas foram realizadas, qual o diagnóstico e qual veterinário atendeu?
SELECT c.id_consulta, ag.data_inicio, a.nome AS animal, f.nome AS veterinario,
       c.sintomas, c.diagnostico
FROM consulta c
INNER JOIN agendamento ag ON c.id_agendamento = ag.id_agendamento
INNER JOIN animal a ON ag.id_animal = a.id_animal
INNER JOIN funcionario f ON c.id_veterinario = f.id_funcionario
ORDER BY ag.data_inicio DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "04. Serviços estéticos realizados por tosador",
                Sql = @"-- Pergunta 4: Quantos e quais serviços estéticos cada tosador realizou?
SELECT f.nome AS tosador, s.tipo_servico, COUNT(*) AS total_servicos, SUM(ag.valor) AS receita_gerada
FROM servico_estetico s
INNER JOIN funcionario f ON s.id_tosador = f.id_funcionario
INNER JOIN agendamento ag ON s.id_agendamento = ag.id_agendamento
GROUP BY f.nome, s.tipo_servico
ORDER BY total_servicos DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "05. Histórico de vacinação dos animais e lotes aplicados",
                Sql = @"-- Pergunta 5: Quais vacinas cada animal recebeu, em qual data, lote e validade?
SELECT a.nome AS animal, t.nome AS tutor, v.nome_vacina, v.fabricante,
       ap.data_aplicacao, ap.validade, ap.lote
FROM aplicacao ap
INNER JOIN animal a ON ap.id_animal = a.id_animal
INNER JOIN tutor t ON a.id_tutor = t.id_tutor
INNER JOIN vacina v ON ap.id_vacina = v.id_vacina
ORDER BY ap.data_aplicacao DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "06. Tutores sem nenhum agendamento registrado (caso de borda)",
                Sql = @"-- Pergunta 6: Quais tutores cadastrados ainda não possuem agendamentos para seus animais?
SELECT t.id_tutor, t.nome AS tutor, t.email, t.tel_celular
FROM tutor t
LEFT JOIN animal a ON a.id_tutor = t.id_tutor
LEFT JOIN agendamento ag ON ag.id_animal = a.id_animal
WHERE ag.id_agendamento IS NULL;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "07. Vacinas cadastradas que nunca foram aplicadas",
                Sql = @"-- Pergunta 7: Existem vacinas em estoque/cadastro que ainda não tiveram nenhuma aplicação?
SELECT v.id_vacina, v.nome_vacina, v.fabricante
FROM vacina v
LEFT JOIN aplicacao ap ON v.id_vacina = ap.id_vacina
WHERE ap.id_vacina IS NULL;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "08. Prescrições médicas emitidas por consulta",
                Sql = @"-- Pergunta 8: Quais medicamentos e posologias foram prescritos em cada consulta?
SELECT p.id_prescricao, a.nome AS animal, f.nome AS veterinario,
       c.diagnostico, p.medicamentos, p.posologia
FROM prescricao p
INNER JOIN consulta c ON p.id_consulta = c.id_consulta
INNER JOIN agendamento ag ON c.id_agendamento = ag.id_agendamento
INNER JOIN animal a ON ag.id_animal = a.id_animal
INNER JOIN funcionario f ON c.id_veterinario = f.id_funcionario;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "09. Prontuários abertos com observações gerais",
                Sql = @"-- Pergunta 9: Qual o histórico de prontuários abertos por animal e agendamento?
SELECT pr.id_prontuario, pr.data_abertura, a.nome AS animal, t.nome AS tutor,
       ag.status AS status_agendamento, pr.observacoes_gerais
FROM prontuario pr
INNER JOIN animal a ON pr.id_animal = a.id_animal
INNER JOIN tutor t ON a.id_tutor = t.id_tutor
INNER JOIN agendamento ag ON pr.id_agendamento = ag.id_agendamento
ORDER BY pr.data_abertura DESC;"
            });

            _consultas.Add(new ItemConsulta
            {
                Titulo = "10. Ranking de tutores que mais gastaram na clínica",
                Sql = @"-- Pergunta 10: Quais tutores geraram maior receita total em agendamentos concluídos?
SELECT t.id_tutor, t.nome AS tutor, COUNT(ag.id_agendamento) AS atendimentos, SUM(ag.valor) AS total_gasto
FROM tutor t
INNER JOIN animal a ON a.id_tutor = t.id_tutor
INNER JOIN agendamento ag ON ag.id_animal = a.id_animal
WHERE ag.status = 'Concluído'
GROUP BY t.id_tutor, t.nome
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

                    // Cabeçalhos
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        sb.Append(EscaparCsv(dt.Columns[i].ColumnName));
                        if (i < dt.Columns.Count - 1) sb.Append(";");
                    }
                    sb.AppendLine();

                    // Linhas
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
