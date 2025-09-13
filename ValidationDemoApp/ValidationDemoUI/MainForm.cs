using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ValidationDemoUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void nameTextBox_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(nameTextBox.Text))
            {
                e.Cancel = true;
                validationErrorProvider.SetError(nameTextBox, "El nombre no debe estar vacio");
                nameErrorLabel.Text = "El nombre no debe estar vacio";
                nameTextBox.Focus();
            }
            else
            {
                e.Cancel = false;
                validationErrorProvider.SetError(nameTextBox, "");
                nameErrorLabel.Text = string.Empty;
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void ageTextBox_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(ageTextBox.Text))
            {
                e.Cancel = true;
                validationErrorProvider.SetError(ageTextBox, "El edad no debe estar vacio");
                ageErrorLabel.Text = "El edad no debe estar vacio";
                ageTextBox.Focus();
            }
            else if (!int.TryParse(ageTextBox.Text, out int age))
            {
                e.Cancel = true;
                validationErrorProvider.SetError(ageTextBox, "El edad debe ser un numero ");
                ageErrorLabel.Text = "El edad debe ser un numero ";
                ageTextBox.Focus();
            }
            else
            {
                e.Cancel = false;
                validationErrorProvider.SetError(ageTextBox, "");
                ageErrorLabel.Text = string.Empty;
            }
        }

        private void appointentDatePicker_Validating(object sender, CancelEventArgs e)
        {
            if(appointentDatePicker.Value.DayOfWeek == DayOfWeek.Sunday ||
                appointentDatePicker.Value.DayOfWeek == DayOfWeek.Saturday)
            {
                e.Cancel = true;
                validationErrorProvider.SetError(appointentDatePicker, "No puede programar cita el fin de semana");
                apormentErrorLabel.Text = "No puede programar cita el fin de semana";
            }
            else 
            {
                e.Cancel = false;
                validationErrorProvider.SetError(appointentDatePicker, "");
                apormentErrorLabel.Text = string.Empty;
                
            }
        }
    }
}
