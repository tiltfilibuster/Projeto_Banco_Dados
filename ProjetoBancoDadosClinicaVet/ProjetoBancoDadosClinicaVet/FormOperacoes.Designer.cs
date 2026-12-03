namespace ProjetoBancoDadosClinicaVet
{
    partial class FormOperacoes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabOperacoes = new System.Windows.Forms.TabControl();
            this.tabEspecies = new System.Windows.Forms.TabPage();
            this.dgvEspecies = new System.Windows.Forms.DataGridView();
            this.btnEspExcluir = new System.Windows.Forms.Button();
            this.btnEspAtualizar = new System.Windows.Forms.Button();
            this.btnEspSalvar = new System.Windows.Forms.Button();
            this.txtEspNome = new System.Windows.Forms.TextBox();
            this.txtEspId = new System.Windows.Forms.TextBox();
            this.lblEspNome = new System.Windows.Forms.Label();
            this.lblEspId = new System.Windows.Forms.Label();
            this.tabRacas = new System.Windows.Forms.TabPage();
            this.dgvRacas = new System.Windows.Forms.DataGridView();
            this.lblRacaEspecie = new System.Windows.Forms.Label();
            this.cmbRacaEspecie = new System.Windows.Forms.ComboBox();
            this.btnRacaExcluir = new System.Windows.Forms.Button();
            this.btnRacaAtualizar = new System.Windows.Forms.Button();
            this.btnRacaSalvar = new System.Windows.Forms.Button();
            this.txtRacaNome = new System.Windows.Forms.TextBox();
            this.txtRacaId = new System.Windows.Forms.TextBox();
            this.lblRacNome = new System.Windows.Forms.Label();
            this.lblRacId = new System.Windows.Forms.Label();
            this.tabVacinas = new System.Windows.Forms.TabPage();
            this.txtVacFabricante = new System.Windows.Forms.TextBox();
            this.lblVacFabricante = new System.Windows.Forms.Label();
            this.dgvVacinas = new System.Windows.Forms.DataGridView();
            this.btnVacExcluir = new System.Windows.Forms.Button();
            this.btnVacAtualizar = new System.Windows.Forms.Button();
            this.btnVacSalvar = new System.Windows.Forms.Button();
            this.txtVacNome = new System.Windows.Forms.TextBox();
            this.txtVacId = new System.Windows.Forms.TextBox();
            this.lblVacNome = new System.Windows.Forms.Label();
            this.lblVacId = new System.Windows.Forms.Label();
            this.tabAplicacoes = new System.Windows.Forms.TabPage();
            this.dgvAplicacoes = new System.Windows.Forms.DataGridView();
            this.btnAplExcluir = new System.Windows.Forms.Button();
            this.btnAplAtualizar = new System.Windows.Forms.Button();
            this.btnAplSalvar = new System.Windows.Forms.Button();
            this.lblAplLote = new System.Windows.Forms.Label();
            this.lblAplValidade = new System.Windows.Forms.Label();
            this.lblAplData = new System.Windows.Forms.Label();
            this.lblAplVacina = new System.Windows.Forms.Label();
            this.lblAplAnimal = new System.Windows.Forms.Label();
            this.txtAplLote = new System.Windows.Forms.TextBox();
            this.txtAplValidade = new System.Windows.Forms.TextBox();
            this.txtAplData = new System.Windows.Forms.TextBox();
            this.cmbAplVacina = new System.Windows.Forms.ComboBox();
            this.cmbAplAnimal = new System.Windows.Forms.ComboBox();
            this.tabAgendamentos = new System.Windows.Forms.TabPage();
            this.dgvAgendamentos = new System.Windows.Forms.DataGridView();
            this.cmbAgStatus = new System.Windows.Forms.ComboBox();
            this.lblAgStatus = new System.Windows.Forms.Label();
            this.txtAgValor = new System.Windows.Forms.TextBox();
            this.lblAgValor = new System.Windows.Forms.Label();
            this.txtAgFim = new System.Windows.Forms.TextBox();
            this.lblAgFim = new System.Windows.Forms.Label();
            this.cmbAgAnimal = new System.Windows.Forms.ComboBox();
            this.lblAgAnimal = new System.Windows.Forms.Label();
            this.btnAgExcluir = new System.Windows.Forms.Button();
            this.btnAgAtualizar = new System.Windows.Forms.Button();
            this.btnAgSalvar = new System.Windows.Forms.Button();
            this.txtAgInicio = new System.Windows.Forms.TextBox();
            this.txtAgId = new System.Windows.Forms.TextBox();
            this.lblAgInicio = new System.Windows.Forms.Label();
            this.lblAgId = new System.Windows.Forms.Label();
            this.tabConsultas = new System.Windows.Forms.TabPage();
            this.dgvConsultas = new System.Windows.Forms.DataGridView();
            this.cmbConsVeterinario = new System.Windows.Forms.ComboBox();
            this.lblConsVeterinario = new System.Windows.Forms.Label();
            this.txtConsDiagnostico = new System.Windows.Forms.TextBox();
            this.lblConsDiagnostico = new System.Windows.Forms.Label();
            this.cmbConsAgendamento = new System.Windows.Forms.ComboBox();
            this.lblConsAgendamento = new System.Windows.Forms.Label();
            this.btnConsExcluir = new System.Windows.Forms.Button();
            this.btnConsAtualizar = new System.Windows.Forms.Button();
            this.btnConsSalvar = new System.Windows.Forms.Button();
            this.txtConsSintomas = new System.Windows.Forms.TextBox();
            this.txtConsId = new System.Windows.Forms.TextBox();
            this.lblConsSintomas = new System.Windows.Forms.Label();
            this.lblConsId = new System.Windows.Forms.Label();
            this.tabServEsteticos = new System.Windows.Forms.TabPage();
            this.dgvServicos = new System.Windows.Forms.DataGridView();
            this.cmbServTosador = new System.Windows.Forms.ComboBox();
            this.lblServTosador = new System.Windows.Forms.Label();
            this.txtServObs = new System.Windows.Forms.TextBox();
            this.lblServObs = new System.Windows.Forms.Label();
            this.cmbServAgendamento = new System.Windows.Forms.ComboBox();
            this.lblServAgendamento = new System.Windows.Forms.Label();
            this.btnServExcluir = new System.Windows.Forms.Button();
            this.btnServAtualizar = new System.Windows.Forms.Button();
            this.btnServSalvar = new System.Windows.Forms.Button();
            this.txtServTipo = new System.Windows.Forms.TextBox();
            this.txtServId = new System.Windows.Forms.TextBox();
            this.lblServTipo = new System.Windows.Forms.Label();
            this.lblServId = new System.Windows.Forms.Label();
            this.tabPrescricoes = new System.Windows.Forms.TabPage();
            this.dgvPrescricoes = new System.Windows.Forms.DataGridView();
            this.btnPrescExcluir = new System.Windows.Forms.Button();
            this.btnPrescAtualizar = new System.Windows.Forms.Button();
            this.btnPrescSalvar = new System.Windows.Forms.Button();
            this.txtPrescPosologia = new System.Windows.Forms.TextBox();
            this.lblPrescPosologia = new System.Windows.Forms.Label();
            this.txtPrescMedicamentos = new System.Windows.Forms.TextBox();
            this.lblPrescMedicamentos = new System.Windows.Forms.Label();
            this.cmbPrescConsulta = new System.Windows.Forms.ComboBox();
            this.lblPrescConsulta = new System.Windows.Forms.Label();
            this.txtPrescId = new System.Windows.Forms.TextBox();
            this.lblPrescId = new System.Windows.Forms.Label();
            this.tabProntuario = new System.Windows.Forms.TabPage();
            this.dgvProntuarios = new System.Windows.Forms.DataGridView();
            this.btnProntExcluir = new System.Windows.Forms.Button();
            this.btnProntAtualizar = new System.Windows.Forms.Button();
            this.btnProntSalvar = new System.Windows.Forms.Button();
            this.txtProntObs = new System.Windows.Forms.TextBox();
            this.lblProntObs = new System.Windows.Forms.Label();
            this.txtProntAbertura = new System.Windows.Forms.TextBox();
            this.lblProntAbertura = new System.Windows.Forms.Label();
            this.cmbProntAgendamento = new System.Windows.Forms.ComboBox();
            this.lblProntAgendamento = new System.Windows.Forms.Label();
            this.cmbProntAnimal = new System.Windows.Forms.ComboBox();
            this.lblProntAnimal = new System.Windows.Forms.Label();
            this.txtProntId = new System.Windows.Forms.TextBox();
            this.lblProntId = new System.Windows.Forms.Label();
            this.tabOperacoes.SuspendLayout();
            this.tabEspecies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEspecies)).BeginInit();
            this.tabRacas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRacas)).BeginInit();
            this.tabVacinas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVacinas)).BeginInit();
            this.tabAplicacoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAplicacoes)).BeginInit();
            this.tabAgendamentos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgendamentos)).BeginInit();
            this.tabConsultas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).BeginInit();
            this.tabServEsteticos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicos)).BeginInit();
            this.tabPrescricoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescricoes)).BeginInit();
            this.tabProntuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProntuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // tabOperacoes
            // 
            this.tabOperacoes.Controls.Add(this.tabEspecies);
            this.tabOperacoes.Controls.Add(this.tabRacas);
            this.tabOperacoes.Controls.Add(this.tabVacinas);
            this.tabOperacoes.Controls.Add(this.tabAplicacoes);
            this.tabOperacoes.Controls.Add(this.tabAgendamentos);
            this.tabOperacoes.Controls.Add(this.tabConsultas);
            this.tabOperacoes.Controls.Add(this.tabServEsteticos);
            this.tabOperacoes.Controls.Add(this.tabPrescricoes);
            this.tabOperacoes.Controls.Add(this.tabProntuario);
            this.tabOperacoes.Location = new System.Drawing.Point(12, 12);
            this.tabOperacoes.Name = "tabOperacoes";
            this.tabOperacoes.SelectedIndex = 0;
            this.tabOperacoes.Size = new System.Drawing.Size(838, 441);
            this.tabOperacoes.TabIndex = 0;
            // 
            // tabEspecies
            // 
            this.tabEspecies.Controls.Add(this.dgvEspecies);
            this.tabEspecies.Controls.Add(this.btnEspExcluir);
            this.tabEspecies.Controls.Add(this.btnEspAtualizar);
            this.tabEspecies.Controls.Add(this.btnEspSalvar);
            this.tabEspecies.Controls.Add(this.txtEspNome);
            this.tabEspecies.Controls.Add(this.txtEspId);
            this.tabEspecies.Controls.Add(this.lblEspNome);
            this.tabEspecies.Controls.Add(this.lblEspId);
            this.tabEspecies.Location = new System.Drawing.Point(4, 25);
            this.tabEspecies.Name = "tabEspecies";
            this.tabEspecies.Padding = new System.Windows.Forms.Padding(3);
            this.tabEspecies.Size = new System.Drawing.Size(830, 412);
            this.tabEspecies.TabIndex = 0;
            this.tabEspecies.Text = "Espécies";
            this.tabEspecies.UseVisualStyleBackColor = true;
            // 
            // dgvEspecies
            // 
            this.dgvEspecies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEspecies.Location = new System.Drawing.Point(289, 13);
            this.dgvEspecies.Name = "dgvEspecies";
            this.dgvEspecies.RowHeadersWidth = 51;
            this.dgvEspecies.RowTemplate.Height = 24;
            this.dgvEspecies.Size = new System.Drawing.Size(518, 384);
            this.dgvEspecies.TabIndex = 7;
            // 
            // btnEspExcluir
            // 
            this.btnEspExcluir.Location = new System.Drawing.Point(76, 166);
            this.btnEspExcluir.Name = "btnEspExcluir";
            this.btnEspExcluir.Size = new System.Drawing.Size(86, 42);
            this.btnEspExcluir.TabIndex = 6;
            this.btnEspExcluir.Text = "Excluir";
            this.btnEspExcluir.UseVisualStyleBackColor = true;
            // 
            // btnEspAtualizar
            // 
            this.btnEspAtualizar.Location = new System.Drawing.Point(126, 118);
            this.btnEspAtualizar.Name = "btnEspAtualizar";
            this.btnEspAtualizar.Size = new System.Drawing.Size(86, 42);
            this.btnEspAtualizar.TabIndex = 5;
            this.btnEspAtualizar.Text = "Atualizar";
            this.btnEspAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnEspSalvar
            // 
            this.btnEspSalvar.Location = new System.Drawing.Point(36, 118);
            this.btnEspSalvar.Name = "btnEspSalvar";
            this.btnEspSalvar.Size = new System.Drawing.Size(86, 42);
            this.btnEspSalvar.TabIndex = 4;
            this.btnEspSalvar.Text = "Salvar";
            this.btnEspSalvar.UseVisualStyleBackColor = true;
            // 
            // txtEspNome
            // 
            this.txtEspNome.Location = new System.Drawing.Point(86, 69);
            this.txtEspNome.Name = "txtEspNome";
            this.txtEspNome.Size = new System.Drawing.Size(126, 22);
            this.txtEspNome.TabIndex = 3;
            // 
            // txtEspId
            // 
            this.txtEspId.Location = new System.Drawing.Point(62, 23);
            this.txtEspId.Name = "txtEspId";
            this.txtEspId.ReadOnly = true;
            this.txtEspId.Size = new System.Drawing.Size(126, 22);
            this.txtEspId.TabIndex = 2;
            // 
            // lblEspNome
            // 
            this.lblEspNome.AutoSize = true;
            this.lblEspNome.Location = new System.Drawing.Point(33, 75);
            this.lblEspNome.Name = "lblEspNome";
            this.lblEspNome.Size = new System.Drawing.Size(47, 16);
            this.lblEspNome.TabIndex = 1;
            this.lblEspNome.Text = "Nome:";
            // 
            // lblEspId
            // 
            this.lblEspId.AutoSize = true;
            this.lblEspId.Location = new System.Drawing.Point(33, 26);
            this.lblEspId.Name = "lblEspId";
            this.lblEspId.Size = new System.Drawing.Size(23, 16);
            this.lblEspId.TabIndex = 0;
            this.lblEspId.Text = "ID:";
            // 
            // tabRacas
            // 
            this.tabRacas.Controls.Add(this.dgvRacas);
            this.tabRacas.Controls.Add(this.lblRacaEspecie);
            this.tabRacas.Controls.Add(this.cmbRacaEspecie);
            this.tabRacas.Controls.Add(this.btnRacaExcluir);
            this.tabRacas.Controls.Add(this.btnRacaAtualizar);
            this.tabRacas.Controls.Add(this.btnRacaSalvar);
            this.tabRacas.Controls.Add(this.txtRacaNome);
            this.tabRacas.Controls.Add(this.txtRacaId);
            this.tabRacas.Controls.Add(this.lblRacNome);
            this.tabRacas.Controls.Add(this.lblRacId);
            this.tabRacas.Location = new System.Drawing.Point(4, 25);
            this.tabRacas.Name = "tabRacas";
            this.tabRacas.Padding = new System.Windows.Forms.Padding(3);
            this.tabRacas.Size = new System.Drawing.Size(830, 412);
            this.tabRacas.TabIndex = 1;
            this.tabRacas.Text = "Raças";
            this.tabRacas.UseVisualStyleBackColor = true;
            // 
            // dgvRacas
            // 
            this.dgvRacas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRacas.Location = new System.Drawing.Point(253, 17);
            this.dgvRacas.Name = "dgvRacas";
            this.dgvRacas.RowHeadersWidth = 51;
            this.dgvRacas.RowTemplate.Height = 24;
            this.dgvRacas.Size = new System.Drawing.Size(565, 385);
            this.dgvRacas.TabIndex = 16;
            // 
            // lblRacaEspecie
            // 
            this.lblRacaEspecie.AutoSize = true;
            this.lblRacaEspecie.Location = new System.Drawing.Point(20, 118);
            this.lblRacaEspecie.Name = "lblRacaEspecie";
            this.lblRacaEspecie.Size = new System.Drawing.Size(60, 16);
            this.lblRacaEspecie.TabIndex = 15;
            this.lblRacaEspecie.Text = "Espécie:";
            // 
            // cmbRacaEspecie
            // 
            this.cmbRacaEspecie.FormattingEnabled = true;
            this.cmbRacaEspecie.Location = new System.Drawing.Point(86, 115);
            this.cmbRacaEspecie.Name = "cmbRacaEspecie";
            this.cmbRacaEspecie.Size = new System.Drawing.Size(136, 24);
            this.cmbRacaEspecie.TabIndex = 14;
            // 
            // btnRacaExcluir
            // 
            this.btnRacaExcluir.Location = new System.Drawing.Point(70, 198);
            this.btnRacaExcluir.Name = "btnRacaExcluir";
            this.btnRacaExcluir.Size = new System.Drawing.Size(86, 42);
            this.btnRacaExcluir.TabIndex = 13;
            this.btnRacaExcluir.Text = "Excluir";
            this.btnRacaExcluir.UseVisualStyleBackColor = true;
            // 
            // btnRacaAtualizar
            // 
            this.btnRacaAtualizar.Location = new System.Drawing.Point(120, 150);
            this.btnRacaAtualizar.Name = "btnRacaAtualizar";
            this.btnRacaAtualizar.Size = new System.Drawing.Size(86, 42);
            this.btnRacaAtualizar.TabIndex = 12;
            this.btnRacaAtualizar.Text = "Atualizar";
            this.btnRacaAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnRacaSalvar
            // 
            this.btnRacaSalvar.Location = new System.Drawing.Point(30, 150);
            this.btnRacaSalvar.Name = "btnRacaSalvar";
            this.btnRacaSalvar.Size = new System.Drawing.Size(86, 42);
            this.btnRacaSalvar.TabIndex = 11;
            this.btnRacaSalvar.Text = "Salvar";
            this.btnRacaSalvar.UseVisualStyleBackColor = true;
            // 
            // txtRacaNome
            // 
            this.txtRacaNome.Location = new System.Drawing.Point(80, 71);
            this.txtRacaNome.Name = "txtRacaNome";
            this.txtRacaNome.Size = new System.Drawing.Size(126, 22);
            this.txtRacaNome.TabIndex = 10;
            // 
            // txtRacaId
            // 
            this.txtRacaId.Location = new System.Drawing.Point(56, 25);
            this.txtRacaId.Name = "txtRacaId";
            this.txtRacaId.ReadOnly = true;
            this.txtRacaId.Size = new System.Drawing.Size(126, 22);
            this.txtRacaId.TabIndex = 9;
            // 
            // lblRacNome
            // 
            this.lblRacNome.AutoSize = true;
            this.lblRacNome.Location = new System.Drawing.Point(27, 77);
            this.lblRacNome.Name = "lblRacNome";
            this.lblRacNome.Size = new System.Drawing.Size(47, 16);
            this.lblRacNome.TabIndex = 8;
            this.lblRacNome.Text = "Nome:";
            // 
            // lblRacId
            // 
            this.lblRacId.AutoSize = true;
            this.lblRacId.Location = new System.Drawing.Point(27, 28);
            this.lblRacId.Name = "lblRacId";
            this.lblRacId.Size = new System.Drawing.Size(23, 16);
            this.lblRacId.TabIndex = 7;
            this.lblRacId.Text = "ID:";
            // 
            // tabVacinas
            // 
            this.tabVacinas.Controls.Add(this.txtVacFabricante);
            this.tabVacinas.Controls.Add(this.lblVacFabricante);
            this.tabVacinas.Controls.Add(this.dgvVacinas);
            this.tabVacinas.Controls.Add(this.btnVacExcluir);
            this.tabVacinas.Controls.Add(this.btnVacAtualizar);
            this.tabVacinas.Controls.Add(this.btnVacSalvar);
            this.tabVacinas.Controls.Add(this.txtVacNome);
            this.tabVacinas.Controls.Add(this.txtVacId);
            this.tabVacinas.Controls.Add(this.lblVacNome);
            this.tabVacinas.Controls.Add(this.lblVacId);
            this.tabVacinas.Location = new System.Drawing.Point(4, 25);
            this.tabVacinas.Name = "tabVacinas";
            this.tabVacinas.Size = new System.Drawing.Size(830, 412);
            this.tabVacinas.TabIndex = 2;
            this.tabVacinas.Text = "Vacinas";
            this.tabVacinas.UseVisualStyleBackColor = true;
            // 
            // txtVacFabricante
            // 
            this.txtVacFabricante.Location = new System.Drawing.Point(112, 109);
            this.txtVacFabricante.Name = "txtVacFabricante";
            this.txtVacFabricante.Size = new System.Drawing.Size(118, 22);
            this.txtVacFabricante.TabIndex = 17;
            // 
            // lblVacFabricante
            // 
            this.lblVacFabricante.AutoSize = true;
            this.lblVacFabricante.Location = new System.Drawing.Point(31, 112);
            this.lblVacFabricante.Name = "lblVacFabricante";
            this.lblVacFabricante.Size = new System.Drawing.Size(74, 16);
            this.lblVacFabricante.TabIndex = 16;
            this.lblVacFabricante.Text = "Fabricante:";
            // 
            // dgvVacinas
            // 
            this.dgvVacinas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVacinas.Location = new System.Drawing.Point(284, 14);
            this.dgvVacinas.Name = "dgvVacinas";
            this.dgvVacinas.RowHeadersWidth = 51;
            this.dgvVacinas.RowTemplate.Height = 24;
            this.dgvVacinas.Size = new System.Drawing.Size(518, 384);
            this.dgvVacinas.TabIndex = 15;
            // 
            // btnVacExcluir
            // 
            this.btnVacExcluir.Location = new System.Drawing.Point(71, 189);
            this.btnVacExcluir.Name = "btnVacExcluir";
            this.btnVacExcluir.Size = new System.Drawing.Size(86, 42);
            this.btnVacExcluir.TabIndex = 14;
            this.btnVacExcluir.Text = "Excluir";
            this.btnVacExcluir.UseVisualStyleBackColor = true;
            // 
            // btnVacAtualizar
            // 
            this.btnVacAtualizar.Location = new System.Drawing.Point(121, 141);
            this.btnVacAtualizar.Name = "btnVacAtualizar";
            this.btnVacAtualizar.Size = new System.Drawing.Size(86, 42);
            this.btnVacAtualizar.TabIndex = 13;
            this.btnVacAtualizar.Text = "Atualizar";
            this.btnVacAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnVacSalvar
            // 
            this.btnVacSalvar.Location = new System.Drawing.Point(31, 141);
            this.btnVacSalvar.Name = "btnVacSalvar";
            this.btnVacSalvar.Size = new System.Drawing.Size(86, 42);
            this.btnVacSalvar.TabIndex = 12;
            this.btnVacSalvar.Text = "Salvar";
            this.btnVacSalvar.UseVisualStyleBackColor = true;
            // 
            // txtVacNome
            // 
            this.txtVacNome.Location = new System.Drawing.Point(81, 70);
            this.txtVacNome.Name = "txtVacNome";
            this.txtVacNome.Size = new System.Drawing.Size(126, 22);
            this.txtVacNome.TabIndex = 11;
            // 
            // txtVacId
            // 
            this.txtVacId.Location = new System.Drawing.Point(57, 24);
            this.txtVacId.Name = "txtVacId";
            this.txtVacId.ReadOnly = true;
            this.txtVacId.Size = new System.Drawing.Size(126, 22);
            this.txtVacId.TabIndex = 10;
            // 
            // lblVacNome
            // 
            this.lblVacNome.AutoSize = true;
            this.lblVacNome.Location = new System.Drawing.Point(28, 76);
            this.lblVacNome.Name = "lblVacNome";
            this.lblVacNome.Size = new System.Drawing.Size(47, 16);
            this.lblVacNome.TabIndex = 9;
            this.lblVacNome.Text = "Nome:";
            // 
            // lblVacId
            // 
            this.lblVacId.AutoSize = true;
            this.lblVacId.Location = new System.Drawing.Point(28, 27);
            this.lblVacId.Name = "lblVacId";
            this.lblVacId.Size = new System.Drawing.Size(23, 16);
            this.lblVacId.TabIndex = 8;
            this.lblVacId.Text = "ID:";
            // 
            // tabAplicacoes
            // 
            this.tabAplicacoes.Controls.Add(this.dgvAplicacoes);
            this.tabAplicacoes.Controls.Add(this.btnAplExcluir);
            this.tabAplicacoes.Controls.Add(this.btnAplAtualizar);
            this.tabAplicacoes.Controls.Add(this.btnAplSalvar);
            this.tabAplicacoes.Controls.Add(this.lblAplLote);
            this.tabAplicacoes.Controls.Add(this.lblAplValidade);
            this.tabAplicacoes.Controls.Add(this.lblAplData);
            this.tabAplicacoes.Controls.Add(this.lblAplVacina);
            this.tabAplicacoes.Controls.Add(this.lblAplAnimal);
            this.tabAplicacoes.Controls.Add(this.txtAplLote);
            this.tabAplicacoes.Controls.Add(this.txtAplValidade);
            this.tabAplicacoes.Controls.Add(this.txtAplData);
            this.tabAplicacoes.Controls.Add(this.cmbAplVacina);
            this.tabAplicacoes.Controls.Add(this.cmbAplAnimal);
            this.tabAplicacoes.Location = new System.Drawing.Point(4, 25);
            this.tabAplicacoes.Name = "tabAplicacoes";
            this.tabAplicacoes.Size = new System.Drawing.Size(830, 412);
            this.tabAplicacoes.TabIndex = 3;
            this.tabAplicacoes.Text = "Aplicações";
            this.tabAplicacoes.UseVisualStyleBackColor = true;
            // 
            // dgvAplicacoes
            // 
            this.dgvAplicacoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAplicacoes.Location = new System.Drawing.Point(271, 23);
            this.dgvAplicacoes.Name = "dgvAplicacoes";
            this.dgvAplicacoes.RowHeadersWidth = 51;
            this.dgvAplicacoes.RowTemplate.Height = 24;
            this.dgvAplicacoes.Size = new System.Drawing.Size(548, 374);
            this.dgvAplicacoes.TabIndex = 13;
            // 
            // btnAplExcluir
            // 
            this.btnAplExcluir.Location = new System.Drawing.Point(78, 320);
            this.btnAplExcluir.Name = "btnAplExcluir";
            this.btnAplExcluir.Size = new System.Drawing.Size(82, 47);
            this.btnAplExcluir.TabIndex = 12;
            this.btnAplExcluir.Text = "Excluir";
            this.btnAplExcluir.UseVisualStyleBackColor = true;
            // 
            // btnAplAtualizar
            // 
            this.btnAplAtualizar.Location = new System.Drawing.Point(132, 267);
            this.btnAplAtualizar.Name = "btnAplAtualizar";
            this.btnAplAtualizar.Size = new System.Drawing.Size(82, 47);
            this.btnAplAtualizar.TabIndex = 11;
            this.btnAplAtualizar.Text = "Atualizar";
            this.btnAplAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnAplSalvar
            // 
            this.btnAplSalvar.Location = new System.Drawing.Point(29, 267);
            this.btnAplSalvar.Name = "btnAplSalvar";
            this.btnAplSalvar.Size = new System.Drawing.Size(82, 47);
            this.btnAplSalvar.TabIndex = 10;
            this.btnAplSalvar.Text = "Salvar";
            this.btnAplSalvar.UseVisualStyleBackColor = true;
            // 
            // lblAplLote
            // 
            this.lblAplLote.AutoSize = true;
            this.lblAplLote.Location = new System.Drawing.Point(26, 224);
            this.lblAplLote.Name = "lblAplLote";
            this.lblAplLote.Size = new System.Drawing.Size(36, 16);
            this.lblAplLote.TabIndex = 9;
            this.lblAplLote.Text = "Lote:";
            // 
            // lblAplValidade
            // 
            this.lblAplValidade.AutoSize = true;
            this.lblAplValidade.Location = new System.Drawing.Point(26, 185);
            this.lblAplValidade.Name = "lblAplValidade";
            this.lblAplValidade.Size = new System.Drawing.Size(65, 16);
            this.lblAplValidade.TabIndex = 8;
            this.lblAplValidade.Text = "Validade:";
            // 
            // lblAplData
            // 
            this.lblAplData.AutoSize = true;
            this.lblAplData.Location = new System.Drawing.Point(26, 139);
            this.lblAplData.Name = "lblAplData";
            this.lblAplData.Size = new System.Drawing.Size(39, 16);
            this.lblAplData.TabIndex = 7;
            this.lblAplData.Text = "Data:";
            // 
            // lblAplVacina
            // 
            this.lblAplVacina.AutoSize = true;
            this.lblAplVacina.Location = new System.Drawing.Point(26, 92);
            this.lblAplVacina.Name = "lblAplVacina";
            this.lblAplVacina.Size = new System.Drawing.Size(52, 16);
            this.lblAplVacina.TabIndex = 6;
            this.lblAplVacina.Text = "Vacina:";
            // 
            // lblAplAnimal
            // 
            this.lblAplAnimal.AutoSize = true;
            this.lblAplAnimal.Location = new System.Drawing.Point(26, 48);
            this.lblAplAnimal.Name = "lblAplAnimal";
            this.lblAplAnimal.Size = new System.Drawing.Size(51, 16);
            this.lblAplAnimal.TabIndex = 5;
            this.lblAplAnimal.Text = "Animal:";
            // 
            // txtAplLote
            // 
            this.txtAplLote.Location = new System.Drawing.Point(93, 218);
            this.txtAplLote.Name = "txtAplLote";
            this.txtAplLote.Size = new System.Drawing.Size(100, 22);
            this.txtAplLote.TabIndex = 4;
            // 
            // txtAplValidade
            // 
            this.txtAplValidade.Location = new System.Drawing.Point(97, 179);
            this.txtAplValidade.Name = "txtAplValidade";
            this.txtAplValidade.Size = new System.Drawing.Size(100, 22);
            this.txtAplValidade.TabIndex = 3;
            // 
            // txtAplData
            // 
            this.txtAplData.Location = new System.Drawing.Point(93, 136);
            this.txtAplData.Name = "txtAplData";
            this.txtAplData.Size = new System.Drawing.Size(100, 22);
            this.txtAplData.TabIndex = 2;
            // 
            // cmbAplVacina
            // 
            this.cmbAplVacina.FormattingEnabled = true;
            this.cmbAplVacina.Location = new System.Drawing.Point(93, 89);
            this.cmbAplVacina.Name = "cmbAplVacina";
            this.cmbAplVacina.Size = new System.Drawing.Size(121, 24);
            this.cmbAplVacina.TabIndex = 1;
            // 
            // cmbAplAnimal
            // 
            this.cmbAplAnimal.FormattingEnabled = true;
            this.cmbAplAnimal.Location = new System.Drawing.Point(93, 45);
            this.cmbAplAnimal.Name = "cmbAplAnimal";
            this.cmbAplAnimal.Size = new System.Drawing.Size(121, 24);
            this.cmbAplAnimal.TabIndex = 0;
            // 
            // tabAgendamentos
            // 
            this.tabAgendamentos.Controls.Add(this.dgvAgendamentos);
            this.tabAgendamentos.Controls.Add(this.cmbAgStatus);
            this.tabAgendamentos.Controls.Add(this.lblAgStatus);
            this.tabAgendamentos.Controls.Add(this.txtAgValor);
            this.tabAgendamentos.Controls.Add(this.lblAgValor);
            this.tabAgendamentos.Controls.Add(this.txtAgFim);
            this.tabAgendamentos.Controls.Add(this.lblAgFim);
            this.tabAgendamentos.Controls.Add(this.cmbAgAnimal);
            this.tabAgendamentos.Controls.Add(this.lblAgAnimal);
            this.tabAgendamentos.Controls.Add(this.btnAgExcluir);
            this.tabAgendamentos.Controls.Add(this.btnAgAtualizar);
            this.tabAgendamentos.Controls.Add(this.btnAgSalvar);
            this.tabAgendamentos.Controls.Add(this.txtAgInicio);
            this.tabAgendamentos.Controls.Add(this.txtAgId);
            this.tabAgendamentos.Controls.Add(this.lblAgInicio);
            this.tabAgendamentos.Controls.Add(this.lblAgId);
            this.tabAgendamentos.Location = new System.Drawing.Point(4, 25);
            this.tabAgendamentos.Name = "tabAgendamentos";
            this.tabAgendamentos.Size = new System.Drawing.Size(830, 412);
            this.tabAgendamentos.TabIndex = 4;
            this.tabAgendamentos.Text = "Agendamentos";
            this.tabAgendamentos.UseVisualStyleBackColor = true;
            this.tabAgendamentos.Click += new System.EventHandler(this.tabAgendamentos_Click);
            // 
            // dgvAgendamentos
            // 
            this.dgvAgendamentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAgendamentos.Location = new System.Drawing.Point(250, 10);
            this.dgvAgendamentos.Name = "dgvAgendamentos";
            this.dgvAgendamentos.RowHeadersWidth = 51;
            this.dgvAgendamentos.RowTemplate.Height = 24;
            this.dgvAgendamentos.Size = new System.Drawing.Size(567, 392);
            this.dgvAgendamentos.TabIndex = 22;
            // 
            // cmbAgStatus
            // 
            this.cmbAgStatus.FormattingEnabled = true;
            this.cmbAgStatus.Items.AddRange(new object[] {
            "Agendado",
            "Concluído",
            "Cancelado"});
            this.cmbAgStatus.Location = new System.Drawing.Point(76, 234);
            this.cmbAgStatus.Name = "cmbAgStatus";
            this.cmbAgStatus.Size = new System.Drawing.Size(121, 24);
            this.cmbAgStatus.TabIndex = 21;
            // 
            // lblAgStatus
            // 
            this.lblAgStatus.AutoSize = true;
            this.lblAgStatus.Location = new System.Drawing.Point(23, 237);
            this.lblAgStatus.Name = "lblAgStatus";
            this.lblAgStatus.Size = new System.Drawing.Size(47, 16);
            this.lblAgStatus.TabIndex = 20;
            this.lblAgStatus.Text = "Status:";
            // 
            // txtAgValor
            // 
            this.txtAgValor.Location = new System.Drawing.Point(71, 203);
            this.txtAgValor.Name = "txtAgValor";
            this.txtAgValor.Size = new System.Drawing.Size(126, 22);
            this.txtAgValor.TabIndex = 19;
            // 
            // lblAgValor
            // 
            this.lblAgValor.AutoSize = true;
            this.lblAgValor.Location = new System.Drawing.Point(23, 206);
            this.lblAgValor.Name = "lblAgValor";
            this.lblAgValor.Size = new System.Drawing.Size(42, 16);
            this.lblAgValor.TabIndex = 18;
            this.lblAgValor.Text = "Valor:";
            // 
            // txtAgFim
            // 
            this.txtAgFim.Location = new System.Drawing.Point(76, 170);
            this.txtAgFim.Name = "txtAgFim";
            this.txtAgFim.Size = new System.Drawing.Size(126, 22);
            this.txtAgFim.TabIndex = 17;
            // 
            // lblAgFim
            // 
            this.lblAgFim.AutoSize = true;
            this.lblAgFim.Location = new System.Drawing.Point(23, 170);
            this.lblAgFim.Name = "lblAgFim";
            this.lblAgFim.Size = new System.Drawing.Size(32, 16);
            this.lblAgFim.TabIndex = 16;
            this.lblAgFim.Text = "Fim:";
            // 
            // cmbAgAnimal
            // 
            this.cmbAgAnimal.FormattingEnabled = true;
            this.cmbAgAnimal.Location = new System.Drawing.Point(80, 76);
            this.cmbAgAnimal.Name = "cmbAgAnimal";
            this.cmbAgAnimal.Size = new System.Drawing.Size(121, 24);
            this.cmbAgAnimal.TabIndex = 15;
            // 
            // lblAgAnimal
            // 
            this.lblAgAnimal.AutoSize = true;
            this.lblAgAnimal.Location = new System.Drawing.Point(23, 79);
            this.lblAgAnimal.Name = "lblAgAnimal";
            this.lblAgAnimal.Size = new System.Drawing.Size(51, 16);
            this.lblAgAnimal.TabIndex = 14;
            this.lblAgAnimal.Text = "Animal:";
            // 
            // btnAgExcluir
            // 
            this.btnAgExcluir.Location = new System.Drawing.Point(66, 343);
            this.btnAgExcluir.Name = "btnAgExcluir";
            this.btnAgExcluir.Size = new System.Drawing.Size(86, 42);
            this.btnAgExcluir.TabIndex = 13;
            this.btnAgExcluir.Text = "Excluir";
            this.btnAgExcluir.UseVisualStyleBackColor = true;
            // 
            // btnAgAtualizar
            // 
            this.btnAgAtualizar.Location = new System.Drawing.Point(116, 295);
            this.btnAgAtualizar.Name = "btnAgAtualizar";
            this.btnAgAtualizar.Size = new System.Drawing.Size(86, 42);
            this.btnAgAtualizar.TabIndex = 12;
            this.btnAgAtualizar.Text = "Atualizar";
            this.btnAgAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnAgSalvar
            // 
            this.btnAgSalvar.Location = new System.Drawing.Point(26, 295);
            this.btnAgSalvar.Name = "btnAgSalvar";
            this.btnAgSalvar.Size = new System.Drawing.Size(86, 42);
            this.btnAgSalvar.TabIndex = 11;
            this.btnAgSalvar.Text = "Salvar";
            this.btnAgSalvar.UseVisualStyleBackColor = true;
            // 
            // txtAgInicio
            // 
            this.txtAgInicio.Location = new System.Drawing.Point(76, 128);
            this.txtAgInicio.Name = "txtAgInicio";
            this.txtAgInicio.Size = new System.Drawing.Size(126, 22);
            this.txtAgInicio.TabIndex = 10;
            // 
            // txtAgId
            // 
            this.txtAgId.Location = new System.Drawing.Point(52, 26);
            this.txtAgId.Name = "txtAgId";
            this.txtAgId.ReadOnly = true;
            this.txtAgId.Size = new System.Drawing.Size(126, 22);
            this.txtAgId.TabIndex = 9;
            // 
            // lblAgInicio
            // 
            this.lblAgInicio.AutoSize = true;
            this.lblAgInicio.Location = new System.Drawing.Point(23, 134);
            this.lblAgInicio.Name = "lblAgInicio";
            this.lblAgInicio.Size = new System.Drawing.Size(41, 16);
            this.lblAgInicio.TabIndex = 8;
            this.lblAgInicio.Text = "Início:";
            // 
            // lblAgId
            // 
            this.lblAgId.AutoSize = true;
            this.lblAgId.Location = new System.Drawing.Point(23, 29);
            this.lblAgId.Name = "lblAgId";
            this.lblAgId.Size = new System.Drawing.Size(23, 16);
            this.lblAgId.TabIndex = 7;
            this.lblAgId.Text = "ID:";
            // 
            // tabConsultas
            // 
            this.tabConsultas.Controls.Add(this.dgvConsultas);
            this.tabConsultas.Controls.Add(this.cmbConsVeterinario);
            this.tabConsultas.Controls.Add(this.lblConsVeterinario);
            this.tabConsultas.Controls.Add(this.txtConsDiagnostico);
            this.tabConsultas.Controls.Add(this.lblConsDiagnostico);
            this.tabConsultas.Controls.Add(this.cmbConsAgendamento);
            this.tabConsultas.Controls.Add(this.lblConsAgendamento);
            this.tabConsultas.Controls.Add(this.btnConsExcluir);
            this.tabConsultas.Controls.Add(this.btnConsAtualizar);
            this.tabConsultas.Controls.Add(this.btnConsSalvar);
            this.tabConsultas.Controls.Add(this.txtConsSintomas);
            this.tabConsultas.Controls.Add(this.txtConsId);
            this.tabConsultas.Controls.Add(this.lblConsSintomas);
            this.tabConsultas.Controls.Add(this.lblConsId);
            this.tabConsultas.Location = new System.Drawing.Point(4, 25);
            this.tabConsultas.Name = "tabConsultas";
            this.tabConsultas.Size = new System.Drawing.Size(830, 412);
            this.tabConsultas.TabIndex = 5;
            this.tabConsultas.Text = "Consultas";
            this.tabConsultas.UseVisualStyleBackColor = true;
            // 
            // dgvConsultas
            // 
            this.dgvConsultas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConsultas.Location = new System.Drawing.Point(290, 12);
            this.dgvConsultas.Name = "dgvConsultas";
            this.dgvConsultas.RowHeadersWidth = 51;
            this.dgvConsultas.RowTemplate.Height = 24;
            this.dgvConsultas.Size = new System.Drawing.Size(528, 388);
            this.dgvConsultas.TabIndex = 37;
            // 
            // cmbConsVeterinario
            // 
            this.cmbConsVeterinario.FormattingEnabled = true;
            this.cmbConsVeterinario.Items.AddRange(new object[] {
            "Agendado",
            "Concluído",
            "Cancelado"});
            this.cmbConsVeterinario.Location = new System.Drawing.Point(108, 111);
            this.cmbConsVeterinario.Name = "cmbConsVeterinario";
            this.cmbConsVeterinario.Size = new System.Drawing.Size(121, 24);
            this.cmbConsVeterinario.TabIndex = 36;
            // 
            // lblConsVeterinario
            // 
            this.lblConsVeterinario.AutoSize = true;
            this.lblConsVeterinario.Location = new System.Drawing.Point(27, 114);
            this.lblConsVeterinario.Name = "lblConsVeterinario";
            this.lblConsVeterinario.Size = new System.Drawing.Size(75, 16);
            this.lblConsVeterinario.TabIndex = 35;
            this.lblConsVeterinario.Text = "Veterinário:";
            // 
            // txtConsDiagnostico
            // 
            this.txtConsDiagnostico.Location = new System.Drawing.Point(103, 182);
            this.txtConsDiagnostico.Name = "txtConsDiagnostico";
            this.txtConsDiagnostico.Size = new System.Drawing.Size(126, 22);
            this.txtConsDiagnostico.TabIndex = 32;
            // 
            // lblConsDiagnostico
            // 
            this.lblConsDiagnostico.AutoSize = true;
            this.lblConsDiagnostico.Location = new System.Drawing.Point(20, 185);
            this.lblConsDiagnostico.Name = "lblConsDiagnostico";
            this.lblConsDiagnostico.Size = new System.Drawing.Size(82, 16);
            this.lblConsDiagnostico.TabIndex = 31;
            this.lblConsDiagnostico.Text = "Diagnostico:";
            // 
            // cmbConsAgendamento
            // 
            this.cmbConsAgendamento.FormattingEnabled = true;
            this.cmbConsAgendamento.Location = new System.Drawing.Point(128, 70);
            this.cmbConsAgendamento.Name = "cmbConsAgendamento";
            this.cmbConsAgendamento.Size = new System.Drawing.Size(121, 24);
            this.cmbConsAgendamento.TabIndex = 30;
            // 
            // lblConsAgendamento
            // 
            this.lblConsAgendamento.AutoSize = true;
            this.lblConsAgendamento.Location = new System.Drawing.Point(27, 73);
            this.lblConsAgendamento.Name = "lblConsAgendamento";
            this.lblConsAgendamento.Size = new System.Drawing.Size(95, 16);
            this.lblConsAgendamento.TabIndex = 29;
            this.lblConsAgendamento.Text = "Agendamento:";
            // 
            // btnConsExcluir
            // 
            this.btnConsExcluir.Location = new System.Drawing.Point(68, 308);
            this.btnConsExcluir.Name = "btnConsExcluir";
            this.btnConsExcluir.Size = new System.Drawing.Size(86, 42);
            this.btnConsExcluir.TabIndex = 28;
            this.btnConsExcluir.Text = "Excluir";
            this.btnConsExcluir.UseVisualStyleBackColor = true;
            // 
            // btnConsAtualizar
            // 
            this.btnConsAtualizar.Location = new System.Drawing.Point(117, 260);
            this.btnConsAtualizar.Name = "btnConsAtualizar";
            this.btnConsAtualizar.Size = new System.Drawing.Size(86, 42);
            this.btnConsAtualizar.TabIndex = 27;
            this.btnConsAtualizar.Text = "Atualizar";
            this.btnConsAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnConsSalvar
            // 
            this.btnConsSalvar.Location = new System.Drawing.Point(16, 260);
            this.btnConsSalvar.Name = "btnConsSalvar";
            this.btnConsSalvar.Size = new System.Drawing.Size(86, 42);
            this.btnConsSalvar.TabIndex = 26;
            this.btnConsSalvar.Text = "Salvar";
            this.btnConsSalvar.UseVisualStyleBackColor = true;
            // 
            // txtConsSintomas
            // 
            this.txtConsSintomas.Location = new System.Drawing.Point(99, 146);
            this.txtConsSintomas.Name = "txtConsSintomas";
            this.txtConsSintomas.Size = new System.Drawing.Size(126, 22);
            this.txtConsSintomas.TabIndex = 25;
            // 
            // txtConsId
            // 
            this.txtConsId.Location = new System.Drawing.Point(56, 20);
            this.txtConsId.Name = "txtConsId";
            this.txtConsId.ReadOnly = true;
            this.txtConsId.Size = new System.Drawing.Size(126, 22);
            this.txtConsId.TabIndex = 24;
            // 
            // lblConsSintomas
            // 
            this.lblConsSintomas.AutoSize = true;
            this.lblConsSintomas.Location = new System.Drawing.Point(27, 152);
            this.lblConsSintomas.Name = "lblConsSintomas";
            this.lblConsSintomas.Size = new System.Drawing.Size(66, 16);
            this.lblConsSintomas.TabIndex = 23;
            this.lblConsSintomas.Text = "Sintomas:";
            // 
            // lblConsId
            // 
            this.lblConsId.AutoSize = true;
            this.lblConsId.Location = new System.Drawing.Point(27, 23);
            this.lblConsId.Name = "lblConsId";
            this.lblConsId.Size = new System.Drawing.Size(23, 16);
            this.lblConsId.TabIndex = 22;
            this.lblConsId.Text = "ID:";
            // 
            // tabServEsteticos
            // 
            this.tabServEsteticos.Controls.Add(this.dgvServicos);
            this.tabServEsteticos.Controls.Add(this.cmbServTosador);
            this.tabServEsteticos.Controls.Add(this.lblServTosador);
            this.tabServEsteticos.Controls.Add(this.txtServObs);
            this.tabServEsteticos.Controls.Add(this.lblServObs);
            this.tabServEsteticos.Controls.Add(this.cmbServAgendamento);
            this.tabServEsteticos.Controls.Add(this.lblServAgendamento);
            this.tabServEsteticos.Controls.Add(this.btnServExcluir);
            this.tabServEsteticos.Controls.Add(this.btnServAtualizar);
            this.tabServEsteticos.Controls.Add(this.btnServSalvar);
            this.tabServEsteticos.Controls.Add(this.txtServTipo);
            this.tabServEsteticos.Controls.Add(this.txtServId);
            this.tabServEsteticos.Controls.Add(this.lblServTipo);
            this.tabServEsteticos.Controls.Add(this.lblServId);
            this.tabServEsteticos.Location = new System.Drawing.Point(4, 25);
            this.tabServEsteticos.Name = "tabServEsteticos";
            this.tabServEsteticos.Size = new System.Drawing.Size(830, 412);
            this.tabServEsteticos.TabIndex = 6;
            this.tabServEsteticos.Text = "Serviços Estéticos";
            this.tabServEsteticos.UseVisualStyleBackColor = true;
            // 
            // dgvServicos
            // 
            this.dgvServicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServicos.Location = new System.Drawing.Point(287, 13);
            this.dgvServicos.Name = "dgvServicos";
            this.dgvServicos.RowHeadersWidth = 51;
            this.dgvServicos.RowTemplate.Height = 24;
            this.dgvServicos.Size = new System.Drawing.Size(531, 381);
            this.dgvServicos.TabIndex = 50;
            // 
            // cmbServTosador
            // 
            this.cmbServTosador.FormattingEnabled = true;
            this.cmbServTosador.Items.AddRange(new object[] {
            "Agendado",
            "Concluído",
            "Cancelado"});
            this.cmbServTosador.Location = new System.Drawing.Point(112, 114);
            this.cmbServTosador.Name = "cmbServTosador";
            this.cmbServTosador.Size = new System.Drawing.Size(121, 24);
            this.cmbServTosador.TabIndex = 49;
            // 
            // lblServTosador
            // 
            this.lblServTosador.AutoSize = true;
            this.lblServTosador.Location = new System.Drawing.Point(31, 117);
            this.lblServTosador.Name = "lblServTosador";
            this.lblServTosador.Size = new System.Drawing.Size(62, 16);
            this.lblServTosador.TabIndex = 48;
            this.lblServTosador.Text = "Tosador:";
            // 
            // txtServObs
            // 
            this.txtServObs.Location = new System.Drawing.Point(115, 185);
            this.txtServObs.Name = "txtServObs";
            this.txtServObs.Size = new System.Drawing.Size(126, 22);
            this.txtServObs.TabIndex = 47;
            // 
            // lblServObs
            // 
            this.lblServObs.AutoSize = true;
            this.lblServObs.Location = new System.Drawing.Point(24, 188);
            this.lblServObs.Name = "lblServObs";
            this.lblServObs.Size = new System.Drawing.Size(85, 16);
            this.lblServObs.TabIndex = 46;
            this.lblServObs.Text = "Observação:";
            // 
            // cmbServAgendamento
            // 
            this.cmbServAgendamento.FormattingEnabled = true;
            this.cmbServAgendamento.Location = new System.Drawing.Point(132, 73);
            this.cmbServAgendamento.Name = "cmbServAgendamento";
            this.cmbServAgendamento.Size = new System.Drawing.Size(121, 24);
            this.cmbServAgendamento.TabIndex = 45;
            // 
            // lblServAgendamento
            // 
            this.lblServAgendamento.AutoSize = true;
            this.lblServAgendamento.Location = new System.Drawing.Point(31, 76);
            this.lblServAgendamento.Name = "lblServAgendamento";
            this.lblServAgendamento.Size = new System.Drawing.Size(95, 16);
            this.lblServAgendamento.TabIndex = 44;
            this.lblServAgendamento.Text = "Agendamento:";
            // 
            // btnServExcluir
            // 
            this.btnServExcluir.Location = new System.Drawing.Point(72, 311);
            this.btnServExcluir.Name = "btnServExcluir";
            this.btnServExcluir.Size = new System.Drawing.Size(86, 42);
            this.btnServExcluir.TabIndex = 43;
            this.btnServExcluir.Text = "Excluir";
            this.btnServExcluir.UseVisualStyleBackColor = true;
            // 
            // btnServAtualizar
            // 
            this.btnServAtualizar.Location = new System.Drawing.Point(121, 263);
            this.btnServAtualizar.Name = "btnServAtualizar";
            this.btnServAtualizar.Size = new System.Drawing.Size(86, 42);
            this.btnServAtualizar.TabIndex = 42;
            this.btnServAtualizar.Text = "Atualizar";
            this.btnServAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnServSalvar
            // 
            this.btnServSalvar.Location = new System.Drawing.Point(20, 263);
            this.btnServSalvar.Name = "btnServSalvar";
            this.btnServSalvar.Size = new System.Drawing.Size(86, 42);
            this.btnServSalvar.TabIndex = 41;
            this.btnServSalvar.Text = "Salvar";
            this.btnServSalvar.UseVisualStyleBackColor = true;
            // 
            // txtServTipo
            // 
            this.txtServTipo.Location = new System.Drawing.Point(103, 149);
            this.txtServTipo.Name = "txtServTipo";
            this.txtServTipo.Size = new System.Drawing.Size(126, 22);
            this.txtServTipo.TabIndex = 40;
            // 
            // txtServId
            // 
            this.txtServId.Location = new System.Drawing.Point(60, 23);
            this.txtServId.Name = "txtServId";
            this.txtServId.ReadOnly = true;
            this.txtServId.Size = new System.Drawing.Size(126, 22);
            this.txtServId.TabIndex = 39;
            // 
            // lblServTipo
            // 
            this.lblServTipo.AutoSize = true;
            this.lblServTipo.Location = new System.Drawing.Point(31, 155);
            this.lblServTipo.Name = "lblServTipo";
            this.lblServTipo.Size = new System.Drawing.Size(38, 16);
            this.lblServTipo.TabIndex = 38;
            this.lblServTipo.Text = "Tipo:";
            // 
            // lblServId
            // 
            this.lblServId.AutoSize = true;
            this.lblServId.Location = new System.Drawing.Point(31, 26);
            this.lblServId.Name = "lblServId";
            this.lblServId.Size = new System.Drawing.Size(23, 16);
            this.lblServId.TabIndex = 37;
            this.lblServId.Text = "ID:";
            // 
            // tabPrescricoes
            // 
            this.tabPrescricoes.Controls.Add(this.dgvPrescricoes);
            this.tabPrescricoes.Controls.Add(this.btnPrescExcluir);
            this.tabPrescricoes.Controls.Add(this.btnPrescAtualizar);
            this.tabPrescricoes.Controls.Add(this.btnPrescSalvar);
            this.tabPrescricoes.Controls.Add(this.txtPrescPosologia);
            this.tabPrescricoes.Controls.Add(this.lblPrescPosologia);
            this.tabPrescricoes.Controls.Add(this.txtPrescMedicamentos);
            this.tabPrescricoes.Controls.Add(this.lblPrescMedicamentos);
            this.tabPrescricoes.Controls.Add(this.cmbPrescConsulta);
            this.tabPrescricoes.Controls.Add(this.lblPrescConsulta);
            this.tabPrescricoes.Controls.Add(this.txtPrescId);
            this.tabPrescricoes.Controls.Add(this.lblPrescId);
            this.tabPrescricoes.Location = new System.Drawing.Point(4, 25);
            this.tabPrescricoes.Name = "tabPrescricoes";
            this.tabPrescricoes.Size = new System.Drawing.Size(830, 412);
            this.tabPrescricoes.TabIndex = 7;
            this.tabPrescricoes.Text = "Prescrições";
            this.tabPrescricoes.UseVisualStyleBackColor = true;
            // 
            // dgvPrescricoes
            // 
            this.dgvPrescricoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrescricoes.Location = new System.Drawing.Point(297, 14);
            this.dgvPrescricoes.Name = "dgvPrescricoes";
            this.dgvPrescricoes.RowHeadersWidth = 51;
            this.dgvPrescricoes.RowTemplate.Height = 24;
            this.dgvPrescricoes.Size = new System.Drawing.Size(514, 386);
            this.dgvPrescricoes.TabIndex = 51;
            // 
            // btnPrescExcluir
            // 
            this.btnPrescExcluir.Location = new System.Drawing.Point(71, 276);
            this.btnPrescExcluir.Name = "btnPrescExcluir";
            this.btnPrescExcluir.Size = new System.Drawing.Size(86, 42);
            this.btnPrescExcluir.TabIndex = 50;
            this.btnPrescExcluir.Text = "Excluir";
            this.btnPrescExcluir.UseVisualStyleBackColor = true;
            // 
            // btnPrescAtualizar
            // 
            this.btnPrescAtualizar.Location = new System.Drawing.Point(120, 228);
            this.btnPrescAtualizar.Name = "btnPrescAtualizar";
            this.btnPrescAtualizar.Size = new System.Drawing.Size(86, 42);
            this.btnPrescAtualizar.TabIndex = 49;
            this.btnPrescAtualizar.Text = "Atualizar";
            this.btnPrescAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnPrescSalvar
            // 
            this.btnPrescSalvar.Location = new System.Drawing.Point(19, 228);
            this.btnPrescSalvar.Name = "btnPrescSalvar";
            this.btnPrescSalvar.Size = new System.Drawing.Size(86, 42);
            this.btnPrescSalvar.TabIndex = 48;
            this.btnPrescSalvar.Text = "Salvar";
            this.btnPrescSalvar.UseVisualStyleBackColor = true;
            // 
            // txtPrescPosologia
            // 
            this.txtPrescPosologia.Location = new System.Drawing.Point(105, 133);
            this.txtPrescPosologia.Name = "txtPrescPosologia";
            this.txtPrescPosologia.Size = new System.Drawing.Size(100, 22);
            this.txtPrescPosologia.TabIndex = 47;
            // 
            // lblPrescPosologia
            // 
            this.lblPrescPosologia.AutoSize = true;
            this.lblPrescPosologia.Location = new System.Drawing.Point(16, 136);
            this.lblPrescPosologia.Name = "lblPrescPosologia";
            this.lblPrescPosologia.Size = new System.Drawing.Size(72, 16);
            this.lblPrescPosologia.TabIndex = 46;
            this.lblPrescPosologia.Text = "Posologia:";
            // 
            // txtPrescMedicamentos
            // 
            this.txtPrescMedicamentos.Location = new System.Drawing.Point(121, 91);
            this.txtPrescMedicamentos.Name = "txtPrescMedicamentos";
            this.txtPrescMedicamentos.Size = new System.Drawing.Size(100, 22);
            this.txtPrescMedicamentos.TabIndex = 45;
            // 
            // lblPrescMedicamentos
            // 
            this.lblPrescMedicamentos.AutoSize = true;
            this.lblPrescMedicamentos.Location = new System.Drawing.Point(16, 94);
            this.lblPrescMedicamentos.Name = "lblPrescMedicamentos";
            this.lblPrescMedicamentos.Size = new System.Drawing.Size(99, 16);
            this.lblPrescMedicamentos.TabIndex = 44;
            this.lblPrescMedicamentos.Text = "Medicamentos:";
            // 
            // cmbPrescConsulta
            // 
            this.cmbPrescConsulta.FormattingEnabled = true;
            this.cmbPrescConsulta.Location = new System.Drawing.Point(84, 54);
            this.cmbPrescConsulta.Name = "cmbPrescConsulta";
            this.cmbPrescConsulta.Size = new System.Drawing.Size(121, 24);
            this.cmbPrescConsulta.TabIndex = 43;
            // 
            // lblPrescConsulta
            // 
            this.lblPrescConsulta.AutoSize = true;
            this.lblPrescConsulta.Location = new System.Drawing.Point(16, 57);
            this.lblPrescConsulta.Name = "lblPrescConsulta";
            this.lblPrescConsulta.Size = new System.Drawing.Size(62, 16);
            this.lblPrescConsulta.TabIndex = 42;
            this.lblPrescConsulta.Text = "Consulta:";
            // 
            // txtPrescId
            // 
            this.txtPrescId.Location = new System.Drawing.Point(45, 19);
            this.txtPrescId.Name = "txtPrescId";
            this.txtPrescId.ReadOnly = true;
            this.txtPrescId.Size = new System.Drawing.Size(126, 22);
            this.txtPrescId.TabIndex = 41;
            // 
            // lblPrescId
            // 
            this.lblPrescId.AutoSize = true;
            this.lblPrescId.Location = new System.Drawing.Point(16, 22);
            this.lblPrescId.Name = "lblPrescId";
            this.lblPrescId.Size = new System.Drawing.Size(23, 16);
            this.lblPrescId.TabIndex = 40;
            this.lblPrescId.Text = "ID:";
            // 
            // tabProntuario
            // 
            this.tabProntuario.Controls.Add(this.dgvProntuarios);
            this.tabProntuario.Controls.Add(this.btnProntExcluir);
            this.tabProntuario.Controls.Add(this.btnProntAtualizar);
            this.tabProntuario.Controls.Add(this.btnProntSalvar);
            this.tabProntuario.Controls.Add(this.txtProntObs);
            this.tabProntuario.Controls.Add(this.lblProntObs);
            this.tabProntuario.Controls.Add(this.txtProntAbertura);
            this.tabProntuario.Controls.Add(this.lblProntAbertura);
            this.tabProntuario.Controls.Add(this.cmbProntAgendamento);
            this.tabProntuario.Controls.Add(this.lblProntAgendamento);
            this.tabProntuario.Controls.Add(this.cmbProntAnimal);
            this.tabProntuario.Controls.Add(this.lblProntAnimal);
            this.tabProntuario.Controls.Add(this.txtProntId);
            this.tabProntuario.Controls.Add(this.lblProntId);
            this.tabProntuario.Location = new System.Drawing.Point(4, 25);
            this.tabProntuario.Name = "tabProntuario";
            this.tabProntuario.Size = new System.Drawing.Size(830, 412);
            this.tabProntuario.TabIndex = 8;
            this.tabProntuario.Text = "Prontuários";
            this.tabProntuario.UseVisualStyleBackColor = true;
            // 
            // dgvProntuarios
            // 
            this.dgvProntuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProntuarios.Location = new System.Drawing.Point(294, 11);
            this.dgvProntuarios.Name = "dgvProntuarios";
            this.dgvProntuarios.RowHeadersWidth = 51;
            this.dgvProntuarios.RowTemplate.Height = 24;
            this.dgvProntuarios.Size = new System.Drawing.Size(516, 385);
            this.dgvProntuarios.TabIndex = 13;
            // 
            // btnProntExcluir
            // 
            this.btnProntExcluir.Location = new System.Drawing.Point(87, 278);
            this.btnProntExcluir.Name = "btnProntExcluir";
            this.btnProntExcluir.Size = new System.Drawing.Size(92, 46);
            this.btnProntExcluir.TabIndex = 12;
            this.btnProntExcluir.Text = "Excluir";
            this.btnProntExcluir.UseVisualStyleBackColor = true;
            // 
            // btnProntAtualizar
            // 
            this.btnProntAtualizar.Location = new System.Drawing.Point(146, 226);
            this.btnProntAtualizar.Name = "btnProntAtualizar";
            this.btnProntAtualizar.Size = new System.Drawing.Size(92, 46);
            this.btnProntAtualizar.TabIndex = 11;
            this.btnProntAtualizar.Text = "Atualizar";
            this.btnProntAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnProntSalvar
            // 
            this.btnProntSalvar.Location = new System.Drawing.Point(33, 226);
            this.btnProntSalvar.Name = "btnProntSalvar";
            this.btnProntSalvar.Size = new System.Drawing.Size(92, 46);
            this.btnProntSalvar.TabIndex = 10;
            this.btnProntSalvar.Text = "Salvar";
            this.btnProntSalvar.UseVisualStyleBackColor = true;
            // 
            // txtProntObs
            // 
            this.txtProntObs.Location = new System.Drawing.Point(121, 176);
            this.txtProntObs.Name = "txtProntObs";
            this.txtProntObs.Size = new System.Drawing.Size(131, 22);
            this.txtProntObs.TabIndex = 9;
            // 
            // lblProntObs
            // 
            this.lblProntObs.AutoSize = true;
            this.lblProntObs.Location = new System.Drawing.Point(30, 179);
            this.lblProntObs.Name = "lblProntObs";
            this.lblProntObs.Size = new System.Drawing.Size(85, 16);
            this.lblProntObs.TabIndex = 8;
            this.lblProntObs.Text = "Observação:";
            // 
            // txtProntAbertura
            // 
            this.txtProntAbertura.Location = new System.Drawing.Point(97, 142);
            this.txtProntAbertura.Name = "txtProntAbertura";
            this.txtProntAbertura.Size = new System.Drawing.Size(155, 22);
            this.txtProntAbertura.TabIndex = 7;
            // 
            // lblProntAbertura
            // 
            this.lblProntAbertura.AutoSize = true;
            this.lblProntAbertura.Location = new System.Drawing.Point(30, 145);
            this.lblProntAbertura.Name = "lblProntAbertura";
            this.lblProntAbertura.Size = new System.Drawing.Size(61, 16);
            this.lblProntAbertura.TabIndex = 6;
            this.lblProntAbertura.Text = "Abertura:";
            // 
            // cmbProntAgendamento
            // 
            this.cmbProntAgendamento.FormattingEnabled = true;
            this.cmbProntAgendamento.Location = new System.Drawing.Point(131, 105);
            this.cmbProntAgendamento.Name = "cmbProntAgendamento";
            this.cmbProntAgendamento.Size = new System.Drawing.Size(121, 24);
            this.cmbProntAgendamento.TabIndex = 5;
            // 
            // lblProntAgendamento
            // 
            this.lblProntAgendamento.AutoSize = true;
            this.lblProntAgendamento.Location = new System.Drawing.Point(30, 108);
            this.lblProntAgendamento.Name = "lblProntAgendamento";
            this.lblProntAgendamento.Size = new System.Drawing.Size(95, 16);
            this.lblProntAgendamento.TabIndex = 4;
            this.lblProntAgendamento.Text = "Agendamento:";
            // 
            // cmbProntAnimal
            // 
            this.cmbProntAnimal.FormattingEnabled = true;
            this.cmbProntAnimal.Location = new System.Drawing.Point(87, 63);
            this.cmbProntAnimal.Name = "cmbProntAnimal";
            this.cmbProntAnimal.Size = new System.Drawing.Size(121, 24);
            this.cmbProntAnimal.TabIndex = 3;
            // 
            // lblProntAnimal
            // 
            this.lblProntAnimal.AutoSize = true;
            this.lblProntAnimal.Location = new System.Drawing.Point(30, 66);
            this.lblProntAnimal.Name = "lblProntAnimal";
            this.lblProntAnimal.Size = new System.Drawing.Size(51, 16);
            this.lblProntAnimal.TabIndex = 2;
            this.lblProntAnimal.Text = "Animal:";
            // 
            // txtProntId
            // 
            this.txtProntId.Location = new System.Drawing.Point(59, 22);
            this.txtProntId.Name = "txtProntId";
            this.txtProntId.ReadOnly = true;
            this.txtProntId.Size = new System.Drawing.Size(100, 22);
            this.txtProntId.TabIndex = 1;
            // 
            // lblProntId
            // 
            this.lblProntId.AutoSize = true;
            this.lblProntId.Location = new System.Drawing.Point(30, 25);
            this.lblProntId.Name = "lblProntId";
            this.lblProntId.Size = new System.Drawing.Size(23, 16);
            this.lblProntId.TabIndex = 0;
            this.lblProntId.Text = "ID:";
            // 
            // FormOperacoes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(862, 484);
            this.Controls.Add(this.tabOperacoes);
            this.Name = "FormOperacoes";
            this.Text = "FormOperacoes";
            this.tabOperacoes.ResumeLayout(false);
            this.tabEspecies.ResumeLayout(false);
            this.tabEspecies.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEspecies)).EndInit();
            this.tabRacas.ResumeLayout(false);
            this.tabRacas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRacas)).EndInit();
            this.tabVacinas.ResumeLayout(false);
            this.tabVacinas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVacinas)).EndInit();
            this.tabAplicacoes.ResumeLayout(false);
            this.tabAplicacoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAplicacoes)).EndInit();
            this.tabAgendamentos.ResumeLayout(false);
            this.tabAgendamentos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgendamentos)).EndInit();
            this.tabConsultas.ResumeLayout(false);
            this.tabConsultas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultas)).EndInit();
            this.tabServEsteticos.ResumeLayout(false);
            this.tabServEsteticos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicos)).EndInit();
            this.tabPrescricoes.ResumeLayout(false);
            this.tabPrescricoes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescricoes)).EndInit();
            this.tabProntuario.ResumeLayout(false);
            this.tabProntuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProntuarios)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabOperacoes;
        private System.Windows.Forms.TabPage tabEspecies;
        private System.Windows.Forms.TabPage tabRacas;
        private System.Windows.Forms.TabPage tabVacinas;
        private System.Windows.Forms.TabPage tabAplicacoes;
        private System.Windows.Forms.TabPage tabAgendamentos;
        private System.Windows.Forms.TabPage tabConsultas;
        private System.Windows.Forms.TabPage tabServEsteticos;
        private System.Windows.Forms.TabPage tabPrescricoes;
        private System.Windows.Forms.TabPage tabProntuario;
        private System.Windows.Forms.DataGridView dgvEspecies;
        private System.Windows.Forms.Button btnEspExcluir;
        private System.Windows.Forms.Button btnEspAtualizar;
        private System.Windows.Forms.Button btnEspSalvar;
        private System.Windows.Forms.TextBox txtEspNome;
        private System.Windows.Forms.TextBox txtEspId;
        private System.Windows.Forms.Label lblEspNome;
        private System.Windows.Forms.Label lblEspId;
        private System.Windows.Forms.DataGridView dgvRacas;
        private System.Windows.Forms.Label lblRacaEspecie;
        private System.Windows.Forms.ComboBox cmbRacaEspecie;
        private System.Windows.Forms.Button btnRacaExcluir;
        private System.Windows.Forms.Button btnRacaAtualizar;
        private System.Windows.Forms.Button btnRacaSalvar;
        private System.Windows.Forms.TextBox txtRacaNome;
        private System.Windows.Forms.TextBox txtRacaId;
        private System.Windows.Forms.Label lblRacNome;
        private System.Windows.Forms.Label lblRacId;
        private System.Windows.Forms.DataGridView dgvVacinas;
        private System.Windows.Forms.Button btnVacExcluir;
        private System.Windows.Forms.Button btnVacAtualizar;
        private System.Windows.Forms.Button btnVacSalvar;
        private System.Windows.Forms.TextBox txtVacNome;
        private System.Windows.Forms.TextBox txtVacId;
        private System.Windows.Forms.Label lblVacNome;
        private System.Windows.Forms.Label lblVacId;
        private System.Windows.Forms.TextBox txtVacFabricante;
        private System.Windows.Forms.Label lblVacFabricante;
        private System.Windows.Forms.Label lblAplLote;
        private System.Windows.Forms.Label lblAplValidade;
        private System.Windows.Forms.Label lblAplData;
        private System.Windows.Forms.Label lblAplVacina;
        private System.Windows.Forms.Label lblAplAnimal;
        private System.Windows.Forms.TextBox txtAplLote;
        private System.Windows.Forms.TextBox txtAplValidade;
        private System.Windows.Forms.TextBox txtAplData;
        private System.Windows.Forms.ComboBox cmbAplVacina;
        private System.Windows.Forms.ComboBox cmbAplAnimal;
        private System.Windows.Forms.DataGridView dgvAplicacoes;
        private System.Windows.Forms.Button btnAplExcluir;
        private System.Windows.Forms.Button btnAplAtualizar;
        private System.Windows.Forms.Button btnAplSalvar;
        private System.Windows.Forms.Button btnAgExcluir;
        private System.Windows.Forms.Button btnAgAtualizar;
        private System.Windows.Forms.Button btnAgSalvar;
        private System.Windows.Forms.TextBox txtAgInicio;
        private System.Windows.Forms.TextBox txtAgId;
        private System.Windows.Forms.Label lblAgInicio;
        private System.Windows.Forms.Label lblAgId;
        private System.Windows.Forms.ComboBox cmbAgAnimal;
        private System.Windows.Forms.Label lblAgAnimal;
        private System.Windows.Forms.TextBox txtAgFim;
        private System.Windows.Forms.Label lblAgFim;
        private System.Windows.Forms.ComboBox cmbAgStatus;
        private System.Windows.Forms.Label lblAgStatus;
        private System.Windows.Forms.TextBox txtAgValor;
        private System.Windows.Forms.Label lblAgValor;
        private System.Windows.Forms.DataGridView dgvAgendamentos;
        private System.Windows.Forms.ComboBox cmbConsVeterinario;
        private System.Windows.Forms.Label lblConsVeterinario;
        private System.Windows.Forms.TextBox txtConsDiagnostico;
        private System.Windows.Forms.Label lblConsDiagnostico;
        private System.Windows.Forms.ComboBox cmbConsAgendamento;
        private System.Windows.Forms.Label lblConsAgendamento;
        private System.Windows.Forms.Button btnConsExcluir;
        private System.Windows.Forms.Button btnConsAtualizar;
        private System.Windows.Forms.Button btnConsSalvar;
        private System.Windows.Forms.TextBox txtConsSintomas;
        private System.Windows.Forms.TextBox txtConsId;
        private System.Windows.Forms.Label lblConsSintomas;
        private System.Windows.Forms.Label lblConsId;
        private System.Windows.Forms.DataGridView dgvConsultas;
        private System.Windows.Forms.DataGridView dgvServicos;
        private System.Windows.Forms.ComboBox cmbServTosador;
        private System.Windows.Forms.Label lblServTosador;
        private System.Windows.Forms.TextBox txtServObs;
        private System.Windows.Forms.Label lblServObs;
        private System.Windows.Forms.ComboBox cmbServAgendamento;
        private System.Windows.Forms.Label lblServAgendamento;
        private System.Windows.Forms.Button btnServExcluir;
        private System.Windows.Forms.Button btnServAtualizar;
        private System.Windows.Forms.Button btnServSalvar;
        private System.Windows.Forms.TextBox txtServTipo;
        private System.Windows.Forms.TextBox txtServId;
        private System.Windows.Forms.Label lblServTipo;
        private System.Windows.Forms.Label lblServId;
        private System.Windows.Forms.DataGridView dgvPrescricoes;
        private System.Windows.Forms.Button btnPrescExcluir;
        private System.Windows.Forms.Button btnPrescAtualizar;
        private System.Windows.Forms.Button btnPrescSalvar;
        private System.Windows.Forms.TextBox txtPrescPosologia;
        private System.Windows.Forms.Label lblPrescPosologia;
        private System.Windows.Forms.TextBox txtPrescMedicamentos;
        private System.Windows.Forms.Label lblPrescMedicamentos;
        private System.Windows.Forms.ComboBox cmbPrescConsulta;
        private System.Windows.Forms.Label lblPrescConsulta;
        private System.Windows.Forms.TextBox txtPrescId;
        private System.Windows.Forms.Label lblPrescId;
        private System.Windows.Forms.Label lblProntId;
        private System.Windows.Forms.Label lblProntAbertura;
        private System.Windows.Forms.ComboBox cmbProntAgendamento;
        private System.Windows.Forms.Label lblProntAgendamento;
        private System.Windows.Forms.ComboBox cmbProntAnimal;
        private System.Windows.Forms.Label lblProntAnimal;
        private System.Windows.Forms.TextBox txtProntId;
        private System.Windows.Forms.DataGridView dgvProntuarios;
        private System.Windows.Forms.Button btnProntExcluir;
        private System.Windows.Forms.Button btnProntAtualizar;
        private System.Windows.Forms.Button btnProntSalvar;
        private System.Windows.Forms.TextBox txtProntObs;
        private System.Windows.Forms.Label lblProntObs;
        private System.Windows.Forms.TextBox txtProntAbertura;
    }
}