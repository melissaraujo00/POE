using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentSystemData;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace practica3UI.forms
{
    public partial class StudentSystem : Form
    {
        public StudentSystem()
        {
            InitializeComponent();
        }

        private void agregarbutton_Click(object sender, EventArgs e)
        {
            Career career = new Career();
            Student student = new Student();

            career.Name = carreraTextBox.Text;
            student.FirstName = nombresTextBox.Text;
            student.LastName = apellidosTextBox.Text;
            student.PhoneNumber = telefonoTextBox.Text;
            student.Carreer = career;

            datosListBox.Items.Add(student);
            MessageBox.Show("Estudiante Registrado con Exito");

        }

        private void eliminarButton_Click(object sender, EventArgs e)
        {
            if(datosListBox.SelectedItem is Student selectedStudent)
            {
                datosListBox.Items.Remove(selectedStudent);
                limpiarCampos();
                MessageBox.Show("Estudiante Eliminado con Exito");
            }
            else
            {
                MessageBox.Show("No ha seleccionado un Estudiante");
            }
        }

        public void limpiarCampos()
        {
            carreraTextBox.Clear();
            nombresTextBox.Clear();
            apellidosTextBox.Clear();
            telefonoTextBox.Clear();
            carreraTextBox.Focus();
        }
    }
}
