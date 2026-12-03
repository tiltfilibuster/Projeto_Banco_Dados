namespace ProjetoBancoDadosClinicaVet
{
    partial class FormConsultas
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
            this.lblConsultas = new System.Windows.Forms.Label();
            this.cmbConsultas = new System.Windows.Forms.ComboBox();
            this.txtSqlExibido = new System.Windows.Forms.TextBox();
            this.btnExecutarConsulta = new System.Windows.Forms.Button();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.dgvResultado = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultado)).BeginInit();
            this.SuspendLayout();
            // 
            // lblConsultas
            // 
            this.lblConsultas.AutoSize = true;
            this.lblConsultas.Location = new System.Drawing.Point(40, 68);
            this.lblConsultas.Name = "lblConsultas";
            this.lblConsultas.Size = new System.Drawing.Size(69, 16);
            this.lblConsultas.TabIndex = 0;
            this.lblConsultas.Text = "Consultas:";
            // 
            // cmbConsultas
            // 
            this.cmbConsultas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConsultas.FormattingEnabled = true;
            this.cmbConsultas.Location = new System.Drawing.Point(115, 65);
            this.cmbConsultas.Name = "cmbConsultas";
            this.cmbConsultas.Size = new System.Drawing.Size(187, 24);
            this.cmbConsultas.TabIndex = 1;
            this.cmbConsultas.SelectedIndexChanged += new System.EventHandler(this.cmbConsultas_SelectedIndexChanged);
            // 
            // txtSqlExibido
            // 
            this.txtSqlExibido.Location = new System.Drawing.Point(43, 106);
            this.txtSqlExibido.Multiline = true;
            this.txtSqlExibido.Name = "txtSqlExibido";
            this.txtSqlExibido.ReadOnly = true;
            this.txtSqlExibido.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSqlExibido.Size = new System.Drawing.Size(259, 183);
            this.txtSqlExibido.TabIndex = 2;
            // 
            // btnExecutarConsulta
            // 
            this.btnExecutarConsulta.Location = new System.Drawing.Point(48, 312);
            this.btnExecutarConsulta.Name = "btnExecutarConsulta";
            this.btnExecutarConsulta.Size = new System.Drawing.Size(109, 60);
            this.btnExecutarConsulta.TabIndex = 3;
            this.btnExecutarConsulta.Text = "Executar Consulta";
            this.btnExecutarConsulta.UseVisualStyleBackColor = true;
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Location = new System.Drawing.Point(193, 312);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(109, 60);
            this.btnExportarExcel.TabIndex = 4;
            this.btnExportarExcel.Text = "Exportar";
            this.btnExportarExcel.UseVisualStyleBackColor = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // dgvResultado
            // 
            this.dgvResultado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultado.Location = new System.Drawing.Point(332, 13);
            this.dgvResultado.Name = "dgvResultado";
            this.dgvResultado.RowHeadersWidth = 51;
            this.dgvResultado.RowTemplate.Height = 24;
            this.dgvResultado.Size = new System.Drawing.Size(457, 429);
            this.dgvResultado.TabIndex = 5;
            // 
            // FormConsultas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvResultado);
            this.Controls.Add(this.btnExportarExcel);
            this.Controls.Add(this.btnExecutarConsulta);
            this.Controls.Add(this.txtSqlExibido);
            this.Controls.Add(this.cmbConsultas);
            this.Controls.Add(this.lblConsultas);
            this.Name = "FormConsultas";
            this.Text = "FormConsultas";
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblConsultas;
        private System.Windows.Forms.ComboBox cmbConsultas;
        private System.Windows.Forms.TextBox txtSqlExibido;
        private System.Windows.Forms.Button btnExecutarConsulta;
        private System.Windows.Forms.Button btnExportarExcel;
        private System.Windows.Forms.DataGridView dgvResultado;
    }
}