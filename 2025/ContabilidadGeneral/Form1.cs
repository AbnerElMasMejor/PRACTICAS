using ContabilidadGeneral.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContabilidadGeneral
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

      
        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnCuentas_Click(object sender, EventArgs e)
        {
            FormCuentas formCuentas = new FormCuentas();
            formCuentas.ShowDialog();
        }

        private void btnLibroDiario_Click(object sender, EventArgs e)
        {
            FormLibroDiario formDiario = new FormLibroDiario();
            formDiario.ShowDialog();
        }

        private void btnLibroMayor_Click(object sender, EventArgs e)
        {
            FormLibroMayor formMayor = new FormLibroMayor();
            formMayor.ShowDialog();
        }

        private void btnEstadoResultados_Click(object sender, EventArgs e)
        {
            FormEstadoResultados formResultados = new FormEstadoResultados();
            formResultados.ShowDialog();
        }

        private void btnBalanceGeneral_Click(object sender, EventArgs e)
        {
            FormBalanceGeneral formBalance = new FormBalanceGeneral();
            formBalance.ShowDialog();
        }
 
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Desea salir del sistema?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
