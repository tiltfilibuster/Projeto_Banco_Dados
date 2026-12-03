namespace ProjetoBancoDadosClinicaVet
{
    partial class FormMenu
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
            this.btnTutores = new System.Windows.Forms.Button();
            this.btnAnimais = new System.Windows.Forms.Button();
            this.btnFuncionarios = new System.Windows.Forms.Button();
            this.btnAgendamentos = new System.Windows.Forms.Button();
            this.btnConsultas = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnTutores
            // 
            this.btnTutores.Location = new System.Drawing.Point(46, 46);
            this.btnTutores.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTutores.Name = "btnTutores";
            this.btnTutores.Size = new System.Drawing.Size(91, 45);
            this.btnTutores.TabIndex = 0;
            this.btnTutores.Text = "Tutores";
            this.btnTutores.UseVisualStyleBackColor = true;
            this.btnTutores.Click += new System.EventHandler(this.btnTutores_Click);
            // 
            // btnAnimais
            // 
            this.btnAnimais.Location = new System.Drawing.Point(46, 145);
            this.btnAnimais.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAnimais.Name = "btnAnimais";
            this.btnAnimais.Size = new System.Drawing.Size(91, 45);
            this.btnAnimais.TabIndex = 1;
            this.btnAnimais.Text = "Animais";
            this.btnAnimais.UseVisualStyleBackColor = true;
            // 
            // btnFuncionarios
            // 
            this.btnFuncionarios.Location = new System.Drawing.Point(46, 95);
            this.btnFuncionarios.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnFuncionarios.Name = "btnFuncionarios";
            this.btnFuncionarios.Size = new System.Drawing.Size(91, 45);
            this.btnFuncionarios.TabIndex = 2;
            this.btnFuncionarios.Text = "Funcionários";
            this.btnFuncionarios.UseVisualStyleBackColor = true;
            // 
            // btnAgendamentos
            // 
            this.btnAgendamentos.Location = new System.Drawing.Point(46, 194);
            this.btnAgendamentos.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAgendamentos.Name = "btnAgendamentos";
            this.btnAgendamentos.Size = new System.Drawing.Size(91, 45);
            this.btnAgendamentos.TabIndex = 3;
            this.btnAgendamentos.Text = "Agendamentos";
            this.btnAgendamentos.UseVisualStyleBackColor = true;
            // 
            // btnConsultas
            // 
            this.btnConsultas.Location = new System.Drawing.Point(46, 244);
            this.btnConsultas.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnConsultas.Name = "btnConsultas";
            this.btnConsultas.Size = new System.Drawing.Size(91, 45);
            this.btnConsultas.TabIndex = 4;
            this.btnConsultas.Text = "Consultas";
            this.btnConsultas.UseVisualStyleBackColor = true;
            // 
            // FormMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.btnConsultas);
            this.Controls.Add(this.btnAgendamentos);
            this.Controls.Add(this.btnFuncionarios);
            this.Controls.Add(this.btnAnimais);
            this.Controls.Add(this.btnTutores);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormMenu";
            this.Text = "FormMenu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnTutores;
        private System.Windows.Forms.Button btnAnimais;
        private System.Windows.Forms.Button btnFuncionarios;
        private System.Windows.Forms.Button btnAgendamentos;
        private System.Windows.Forms.Button btnConsultas;
    }
}