namespace AutomovilParcialUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tituloLabel = new Label();
            listaGroupBox = new GroupBox();
            listaAutomovilListBox = new ListBox();
            datosGroupBox = new GroupBox();
            errorColorLabel = new Label();
            colorLabel = new Label();
            colorTextBox = new TextBox();
            errorañoLabel = new Label();
            añoLabel = new Label();
            añoTextBox = new TextBox();
            errorTipoLabel = new Label();
            tipoLabel = new Label();
            errorMarcaLabel = new Label();
            tipoComboBox = new ComboBox();
            marcaTextBox = new TextBox();
            marcaLabel = new Label();
            errorPrecioLabel = new Label();
            precioTextBox = new TextBox();
            signoLabel = new Label();
            precioLabel = new Label();
            errorNombreLabel = new Label();
            nombreTextBox = new TextBox();
            nombreLabel = new Label();
            botonesGroupBox = new GroupBox();
            eliminarButton = new Button();
            editarButton = new Button();
            agregarButton = new Button();
            provedorError = new ErrorProvider(components);
            listaGroupBox.SuspendLayout();
            datosGroupBox.SuspendLayout();
            botonesGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)provedorError).BeginInit();
            SuspendLayout();
            // 
            // tituloLabel
            // 
            tituloLabel.AutoSize = true;
            tituloLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tituloLabel.Location = new Point(302, 40);
            tituloLabel.Name = "tituloLabel";
            tituloLabel.Size = new Size(360, 32);
            tituloLabel.TabIndex = 0;
            tituloLabel.Text = "Administración de Autmoviles";
            // 
            // listaGroupBox
            // 
            listaGroupBox.Controls.Add(listaAutomovilListBox);
            listaGroupBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            listaGroupBox.Location = new Point(41, 88);
            listaGroupBox.Name = "listaGroupBox";
            listaGroupBox.Size = new Size(604, 739);
            listaGroupBox.TabIndex = 1;
            listaGroupBox.TabStop = false;
            listaGroupBox.Text = "Lista de Automoviles";
            // 
            // listaAutomovilListBox
            // 
            listaAutomovilListBox.FormattingEnabled = true;
            listaAutomovilListBox.ItemHeight = 25;
            listaAutomovilListBox.Location = new Point(22, 30);
            listaAutomovilListBox.Name = "listaAutomovilListBox";
            listaAutomovilListBox.Size = new Size(548, 679);
            listaAutomovilListBox.TabIndex = 0;
            listaAutomovilListBox.SelectedIndexChanged += listaAutomovilListBox_SelectedIndexChanged;
            // 
            // datosGroupBox
            // 
            datosGroupBox.Controls.Add(errorColorLabel);
            datosGroupBox.Controls.Add(colorLabel);
            datosGroupBox.Controls.Add(colorTextBox);
            datosGroupBox.Controls.Add(errorañoLabel);
            datosGroupBox.Controls.Add(añoLabel);
            datosGroupBox.Controls.Add(añoTextBox);
            datosGroupBox.Controls.Add(errorTipoLabel);
            datosGroupBox.Controls.Add(tipoLabel);
            datosGroupBox.Controls.Add(errorMarcaLabel);
            datosGroupBox.Controls.Add(tipoComboBox);
            datosGroupBox.Controls.Add(marcaTextBox);
            datosGroupBox.Controls.Add(marcaLabel);
            datosGroupBox.Controls.Add(errorPrecioLabel);
            datosGroupBox.Controls.Add(precioTextBox);
            datosGroupBox.Controls.Add(signoLabel);
            datosGroupBox.Controls.Add(precioLabel);
            datosGroupBox.Controls.Add(errorNombreLabel);
            datosGroupBox.Controls.Add(nombreTextBox);
            datosGroupBox.Controls.Add(nombreLabel);
            datosGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            datosGroupBox.Location = new Point(673, 101);
            datosGroupBox.Name = "datosGroupBox";
            datosGroupBox.Size = new Size(571, 726);
            datosGroupBox.TabIndex = 2;
            datosGroupBox.TabStop = false;
            datosGroupBox.Text = "Datos de Automovil:";
            // 
            // errorColorLabel
            // 
            errorColorLabel.AutoSize = true;
            errorColorLabel.Font = new Font("Segoe UI", 8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            errorColorLabel.ForeColor = Color.Red;
            errorColorLabel.Location = new Point(61, 692);
            errorColorLabel.Name = "errorColorLabel";
            errorColorLabel.Size = new Size(0, 21);
            errorColorLabel.TabIndex = 18;
            // 
            // colorLabel
            // 
            colorLabel.AutoSize = true;
            colorLabel.Location = new Point(47, 599);
            colorLabel.Name = "colorLabel";
            colorLabel.Size = new Size(213, 28);
            colorLabel.TabIndex = 17;
            colorLabel.Text = "Color del Automovil: ";
            // 
            // colorTextBox
            // 
            colorTextBox.Location = new Point(47, 641);
            colorTextBox.Name = "colorTextBox";
            colorTextBox.Size = new Size(446, 34);
            colorTextBox.TabIndex = 16;
            // 
            // errorañoLabel
            // 
            errorañoLabel.AutoSize = true;
            errorañoLabel.Font = new Font("Segoe UI", 8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            errorañoLabel.ForeColor = Color.Red;
            errorañoLabel.Location = new Point(47, 556);
            errorañoLabel.Name = "errorañoLabel";
            errorañoLabel.Size = new Size(0, 21);
            errorañoLabel.TabIndex = 15;
            // 
            // añoLabel
            // 
            añoLabel.AutoSize = true;
            añoLabel.Location = new Point(47, 488);
            añoLabel.Name = "añoLabel";
            añoLabel.Size = new Size(195, 28);
            añoLabel.TabIndex = 14;
            añoLabel.Text = "Año del Automovil:";
            // 
            // añoTextBox
            // 
            añoTextBox.Location = new Point(47, 519);
            añoTextBox.Name = "añoTextBox";
            añoTextBox.Size = new Size(150, 34);
            añoTextBox.TabIndex = 13;
            añoTextBox.Validating += añoTextBox_Validating;
            // 
            // errorTipoLabel
            // 
            errorTipoLabel.AutoSize = true;
            errorTipoLabel.Font = new Font("Segoe UI", 8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            errorTipoLabel.ForeColor = Color.Red;
            errorTipoLabel.Location = new Point(46, 456);
            errorTipoLabel.Name = "errorTipoLabel";
            errorTipoLabel.Size = new Size(0, 21);
            errorTipoLabel.TabIndex = 12;
            // 
            // tipoLabel
            // 
            tipoLabel.AutoSize = true;
            tipoLabel.Location = new Point(47, 386);
            tipoLabel.Name = "tipoLabel";
            tipoLabel.Size = new Size(193, 28);
            tipoLabel.TabIndex = 11;
            tipoLabel.Text = "Tipo de Automovil:";
            // 
            // errorMarcaLabel
            // 
            errorMarcaLabel.AutoSize = true;
            errorMarcaLabel.Font = new Font("Segoe UI", 8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            errorMarcaLabel.ForeColor = Color.Red;
            errorMarcaLabel.Location = new Point(40, 345);
            errorMarcaLabel.Name = "errorMarcaLabel";
            errorMarcaLabel.Size = new Size(0, 21);
            errorMarcaLabel.TabIndex = 10;
            // 
            // tipoComboBox
            // 
            tipoComboBox.FormattingEnabled = true;
            tipoComboBox.Location = new Point(47, 417);
            tipoComboBox.Name = "tipoComboBox";
            tipoComboBox.Size = new Size(446, 36);
            tipoComboBox.TabIndex = 9;
            tipoComboBox.Text = "Selecciona una opcion";
            // 
            // marcaTextBox
            // 
            marcaTextBox.Location = new Point(47, 308);
            marcaTextBox.Name = "marcaTextBox";
            marcaTextBox.Size = new Size(446, 34);
            marcaTextBox.TabIndex = 8;
            marcaTextBox.Validating += marcaTextBox_Validating;
            // 
            // marcaLabel
            // 
            marcaLabel.AutoSize = true;
            marcaLabel.Location = new Point(47, 277);
            marcaLabel.Name = "marcaLabel";
            marcaLabel.Size = new Size(216, 28);
            marcaLabel.TabIndex = 7;
            marcaLabel.Text = "Marca del Automovil:";
            // 
            // errorPrecioLabel
            // 
            errorPrecioLabel.AutoSize = true;
            errorPrecioLabel.Font = new Font("Segoe UI", 8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            errorPrecioLabel.ForeColor = Color.Red;
            errorPrecioLabel.Location = new Point(40, 226);
            errorPrecioLabel.Name = "errorPrecioLabel";
            errorPrecioLabel.Size = new Size(0, 21);
            errorPrecioLabel.TabIndex = 6;
            // 
            // precioTextBox
            // 
            precioTextBox.Location = new Point(73, 189);
            precioTextBox.Name = "precioTextBox";
            precioTextBox.Size = new Size(276, 34);
            precioTextBox.TabIndex = 5;
            precioTextBox.Validating += precioTextBox_Validating;
            // 
            // signoLabel
            // 
            signoLabel.AutoSize = true;
            signoLabel.Location = new Point(38, 195);
            signoLabel.Name = "signoLabel";
            signoLabel.Size = new Size(29, 28);
            signoLabel.TabIndex = 4;
            signoLabel.Text = "$:";
            // 
            // precioLabel
            // 
            precioLabel.AutoSize = true;
            precioLabel.Location = new Point(47, 158);
            precioLabel.Name = "precioLabel";
            precioLabel.Size = new Size(204, 28);
            precioLabel.TabIndex = 3;
            precioLabel.Text = "Precio del Autmovil:";
            // 
            // errorNombreLabel
            // 
            errorNombreLabel.AutoSize = true;
            errorNombreLabel.Font = new Font("Segoe UI", 8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            errorNombreLabel.ForeColor = Color.Red;
            errorNombreLabel.Location = new Point(35, 122);
            errorNombreLabel.Name = "errorNombreLabel";
            errorNombreLabel.Size = new Size(0, 21);
            errorNombreLabel.TabIndex = 2;
            // 
            // nombreTextBox
            // 
            nombreTextBox.Location = new Point(47, 78);
            nombreTextBox.Name = "nombreTextBox";
            nombreTextBox.Size = new Size(467, 34);
            nombreTextBox.TabIndex = 1;
            nombreTextBox.Validating += nombreTextBox_Validating;
            // 
            // nombreLabel
            // 
            nombreLabel.AutoSize = true;
            nombreLabel.Location = new Point(47, 47);
            nombreLabel.Name = "nombreLabel";
            nombreLabel.Size = new Size(237, 28);
            nombreLabel.TabIndex = 0;
            nombreLabel.Text = "Nombre del automovil: ";
            // 
            // botonesGroupBox
            // 
            botonesGroupBox.Controls.Add(eliminarButton);
            botonesGroupBox.Controls.Add(editarButton);
            botonesGroupBox.Controls.Add(agregarButton);
            botonesGroupBox.Location = new Point(273, 854);
            botonesGroupBox.Name = "botonesGroupBox";
            botonesGroupBox.Size = new Size(732, 157);
            botonesGroupBox.TabIndex = 3;
            botonesGroupBox.TabStop = false;
            // 
            // eliminarButton
            // 
            eliminarButton.Location = new Point(514, 55);
            eliminarButton.Name = "eliminarButton";
            eliminarButton.Size = new Size(170, 58);
            eliminarButton.TabIndex = 2;
            eliminarButton.Text = "Eliminar";
            eliminarButton.UseVisualStyleBackColor = true;
            eliminarButton.Click += eliminarButton_Click;
            // 
            // editarButton
            // 
            editarButton.Location = new Point(290, 59);
            editarButton.Name = "editarButton";
            editarButton.Size = new Size(171, 51);
            editarButton.TabIndex = 1;
            editarButton.Text = "Editar";
            editarButton.UseVisualStyleBackColor = true;
            editarButton.Click += editarButton_Click;
            // 
            // agregarButton
            // 
            agregarButton.Location = new Point(61, 59);
            agregarButton.Name = "agregarButton";
            agregarButton.Size = new Size(164, 51);
            agregarButton.TabIndex = 0;
            agregarButton.Text = "Agregar";
            agregarButton.UseVisualStyleBackColor = true;
            agregarButton.Click += agregarButton_Click;
            // 
            // provedorError
            // 
            provedorError.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1256, 1036);
            Controls.Add(botonesGroupBox);
            Controls.Add(datosGroupBox);
            Controls.Add(listaGroupBox);
            Controls.Add(tituloLabel);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            listaGroupBox.ResumeLayout(false);
            datosGroupBox.ResumeLayout(false);
            datosGroupBox.PerformLayout();
            botonesGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)provedorError).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label tituloLabel;
        private GroupBox listaGroupBox;
        private ListBox listaAutomovilListBox;
        private GroupBox datosGroupBox;
        private Label errorañoLabel;
        private Label añoLabel;
        private TextBox añoTextBox;
        private Label errorTipoLabel;
        private Label tipoLabel;
        private Label errorMarcaLabel;
        private ComboBox tipoComboBox;
        private TextBox marcaTextBox;
        private Label marcaLabel;
        private Label errorPrecioLabel;
        private TextBox precioTextBox;
        private Label signoLabel;
        private Label precioLabel;
        private Label errorNombreLabel;
        private TextBox nombreTextBox;
        private Label nombreLabel;
        private Label colorLabel;
        private TextBox colorTextBox;
        private Label errorColorLabel;
        private GroupBox botonesGroupBox;
        private Button eliminarButton;
        private Button editarButton;
        private Button agregarButton;
        private ErrorProvider provedorError;
    }
}
