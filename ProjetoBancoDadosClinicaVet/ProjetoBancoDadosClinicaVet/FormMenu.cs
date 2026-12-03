using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoBancoDadosClinicaVet
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();

            btnTutores.Click += (s, e) => AbrirFormulario(new FormTutores());
            btnAnimais.Click += (s, e) => AbrirFormulario(new FormAnimais());
            btnFuncionarios.Click += (s, e) => AbrirFormulario(new FormFuncionarios());
            btnAgendamentos.Click += (s, e) => AbrirFormulario(new FormOperacoes());
            btnConsultas.Click += (s, e) => AbrirFormulario(new FormConsultas());
        }

        private void AbrirFormulario(Form tela)
        {
            tela.ShowDialog();
        }

        private void btnTutores_Click(object sender, EventArgs e)
        {

        }
    }
}
