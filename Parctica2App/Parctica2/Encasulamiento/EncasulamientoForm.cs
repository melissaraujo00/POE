using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Parctica2.Encasulamiento.Modelo;

namespace Parctica2.Encasulamiento
{

    public partial class EncasulamientoForm : Form
    {
        Cuenta cuenta = new Cuenta();
        public EncasulamientoForm()
        {
            InitializeComponent();
        }

        private void depositarButton_Click(object sender, EventArgs e)
        {
            cuenta.RealizarDepositar(double.Parse(ingresoTextBox.Text));
        }

        private void retirarButton_Click(object sender, EventArgs e)
        {
            cuenta.RealizarRetiro(double.Parse(ingresoTextBox.Text));
        }

        private void saldoButton_Click(object sender, EventArgs e)
        {
            cuenta.SaldoActual();
        }
    }
}
