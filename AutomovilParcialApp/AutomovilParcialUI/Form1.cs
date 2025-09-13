using System.Text.RegularExpressions;
using DatosAutmovilLibrary;

namespace AutomovilParcialUI
{
    public partial class Form1 : Form
    {
        private List<DatosAutomovil> listaDatos;
        public Form1()
        {
            InitializeComponent();

            listaDatos = new List<DatosAutomovil>();
        }

        private void agregarButton_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = nombreTextBox.Text;
                double precio = Convert.ToDouble(precioTextBox.Text);
                string marca = marcaTextBox.Text;
                string tipo = tipoComboBox.Text;
                int year = Convert.ToInt32(añoTextBox.Text);
                string color = colorTextBox.Text;

                Marca marcaNombre = new Marca();
                marcaNombre.MarcaAutomovil = marca;

                DatosAutomovil datos = new DatosAutomovil();
                datos.Nombre = nombre;
                datos.Precio = precio;
                datos.Marca = marcaNombre;
                datos.Tipo = tipo;
                datos.Year = year;
                datos.Color = color;


                listaDatos.Add(datos);
                listaAutomovilListBox.Items.Add(datos);
                LimpirarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Se produjo un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tipoComboBox.Items.AddRange([
                "Deportivo",
                    "Camioneta",
                    "Troca"
                ]);
        }

        private void LimpirarDatos()
        {
            nombreTextBox.Clear();
            precioTextBox.Clear();
            marcaTextBox.Clear();
            añoTextBox.Clear();
            colorTextBox.Clear();
        }
        private void ActualizarDato()
        {
            listaAutomovilListBox.Items.Clear();

            foreach (var datos in listaDatos)
            {
                listaAutomovilListBox.Items.Add(datos);
            }
        }


        private void editarButton_Click(object sender, EventArgs e)
        {
            if (listaAutomovilListBox.SelectedItem is DatosAutomovil seleccionarDato)
            {
                seleccionarDato.Nombre = nombreTextBox.Text;
                seleccionarDato.Precio = Convert.ToDouble(precioTextBox.Text);
                seleccionarDato.Marca.MarcaAutomovil = marcaTextBox.Text;
                seleccionarDato.Tipo = tipoComboBox.Text;
                seleccionarDato.Year = Convert.ToInt32(añoTextBox.Text);
                seleccionarDato.Color = colorTextBox.Text;

                ActualizarDato();
            }
        }
        private void EliminarDato()
        {
            listaAutomovilListBox.Items.Clear();

            foreach (var datos in listaDatos)
            {
                listaAutomovilListBox.Items.Remove(datos);
            }
        }
        private void eliminarButton_Click(object sender, EventArgs e)
        {
            if (listaAutomovilListBox.SelectedItem is DatosAutomovil seleccionarDato)
            {
                EliminarDato();
            }
        }

        private void nombreTextBox_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(nombreTextBox.Text))
            {
                e.Cancel = true;
                provedorError.SetError(nombreTextBox, "El nombre no debe estar vacio");
                errorNombreLabel.Text = "El nombre no debe de estar vacio";
                nombreTextBox.Focus();
            }
            else if (double.TryParse(nombreTextBox.Text, out _))
            {
                e.Cancel = true;
                provedorError.SetError(nombreTextBox, "El nombre no debe ser un numero");
                errorNombreLabel.Text = "El nombre no debe ser un numero";
                nombreTextBox.Focus();
            }
            else if (Regex.IsMatch(nombreTextBox.Text, @"[^a-zA-Z0-9\s]"))
            {
                e.Cancel = true;
                provedorError.SetError(nombreTextBox, "El nombre no debe contener caracteres especiales.");
                errorNombreLabel.Text = "El nombre no debe contener caracteres especiales.";
                nombreTextBox.Focus();
            }
            else
            {
                e.Cancel = false;
                provedorError.SetError(nombreTextBox, "");
                errorNombreLabel.Text = string.Empty;
            }
        }

        private void precioTextBox_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(precioTextBox.Text))
            {
                e.Cancel = true;
                provedorError.SetError(precioTextBox, "El numero no debe de estar vacio");
                errorPrecioLabel.Text = "El numero no debe de estar vacio";
                precioTextBox.Focus();
            }
            else if (!int.TryParse(precioTextBox.Text, out int numero))
            {
                e.Cancel = true;
                provedorError.SetError(precioTextBox, "Debe colocar solo numeros y numeros enteros");
                errorPrecioLabel.Text = "Debe colocar solo numeros y numeros enteros";
                precioTextBox.Focus();
            }
            else if (numero <= 0)
            {
                e.Cancel = true;
                provedorError.SetError(precioTextBox, "El numero debe ser mayor a 0");
                errorPrecioLabel.Text = "El numero debe ser mayor a 0";
                precioTextBox.Focus();
            }
            else
            {
                e.Cancel = false;
                provedorError.SetError(precioTextBox, "");
                errorPrecioLabel.Text = string.Empty;

            }
        }

        private void marcaTextBox_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(marcaTextBox.Text))
            {
                e.Cancel = true;
                provedorError.SetError(marcaTextBox, "El nombre no debe estar vacio");
                errorMarcaLabel.Text = "El nombre no debe de estar vacio";
                marcaTextBox.Focus();
            }
            else if (double.TryParse(marcaTextBox.Text, out _))
            {
                e.Cancel = true;
                provedorError.SetError(nombreTextBox, "El nombre no debe ser un numero");
                errorMarcaLabel.Text = "El nombre no debe ser un numero";
                marcaTextBox.Focus();
            }
            else if (Regex.IsMatch(marcaTextBox.Text, @"[^a-zA-Z0-9\s]"))
            {
                e.Cancel = true;
                provedorError.SetError(marcaTextBox, "El nombre no debe contener caracteres especiales.");
                errorMarcaLabel.Text = "El nombre no debe contener caracteres especiales.";
                marcaTextBox.Focus();
            }
            else
            {
                e.Cancel = false;
                provedorError.SetError(marcaTextBox, "");
                errorMarcaLabel.Text = string.Empty;
            }
        }

        private void añoTextBox_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(añoTextBox.Text))
            {
                e.Cancel = true;
                provedorError.SetError(añoLabel, "El numero no debe de estar vacio");
                errorañoLabel.Text = "El numero no debe de estar vacio";
                añoTextBox.Focus();
            }
            else if (!int.TryParse(añoTextBox.Text, out int numero))
            {
                e.Cancel = true;
                provedorError.SetError(añoTextBox, "Debe colocar solo numeros y numeros enteros");
                errorañoLabel.Text = "Debe colocar solo numeros y numeros enteros";
                añoTextBox.Focus();
            }
            else if (numero < 0)
            {
                e.Cancel = true;
                provedorError.SetError(añoTextBox, "El numero debe ser mayor a 0");
                errorañoLabel.Text = "El numero debe ser mayor a 0";
                añoTextBox.Focus();

            }
            else if (numero > 2024)
            {
                e.Cancel = true;
                provedorError.SetError(añoTextBox, "El numero debe ser menor a 2024");
                errorañoLabel.Text = "El numero debe ser menor a 2024";
                añoTextBox.Focus();
            }
            else
            {
                e.Cancel = false;
                provedorError.SetError(añoTextBox, "");
                errorañoLabel.Text = string.Empty;

            }
        }

        private void tipoComboBox_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool isValid = ValidateChildren();

            if (tipoComboBox.SelectedIndex == -1)
            {
                isValid = false;
                provedorError.SetError(tipoComboBox, "Debe seleccionar un tipo.");
                errorTipoLabel.Text = "Debe seleccionar un tipo.";
            }
            else
            {
                provedorError.SetError(tipoComboBox, "");
                errorTipoLabel.Text = string.Empty;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void listaAutomovilListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listaAutomovilListBox.SelectedItem is DatosAutomovil seleccionarDato)
            {
                nombreTextBox.Text = listaAutomovilListBox.Items[0].ToString();
            }
        }
    }
}