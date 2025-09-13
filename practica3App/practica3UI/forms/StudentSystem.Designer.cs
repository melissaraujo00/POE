namespace practica3UI.forms
{
    partial class StudentSystem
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
            nombresLabel = new Label();
            apellidosTextBox = new TextBox();
            apellidosLabel = new Label();
            telefonoTextBox = new TextBox();
            telefonoLabel = new Label();
            carreraTextBox = new TextBox();
            label4 = new Label();
            nombresTextBox = new TextBox();
            agregarbutton = new Button();
            eliminarButton = new Button();
            datosListBox = new ListBox();
            carreraLabel = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // nombresLabel
            // 
            nombresLabel.AutoSize = true;
            nombresLabel.Location = new Point(229, 68);
            nombresLabel.Name = "nombresLabel";
            nombresLabel.Size = new Size(152, 20);
            nombresLabel.TabIndex = 0;
            nombresLabel.Text = "Nombres del alumno:";
            // 
            // apellidosTextBox
            // 
            apellidosTextBox.Location = new Point(398, 105);
            apellidosTextBox.Name = "apellidosTextBox";
            apellidosTextBox.Size = new Size(125, 27);
            apellidosTextBox.TabIndex = 3;
            // 
            // apellidosLabel
            // 
            apellidosLabel.AutoSize = true;
            apellidosLabel.Location = new Point(227, 108);
            apellidosLabel.Name = "apellidosLabel";
            apellidosLabel.Size = new Size(154, 20);
            apellidosLabel.TabIndex = 2;
            apellidosLabel.Text = "Apellidos del alumno:";
            // 
            // telefonoTextBox
            // 
            telefonoTextBox.Location = new Point(398, 157);
            telefonoTextBox.Name = "telefonoTextBox";
            telefonoTextBox.Size = new Size(125, 27);
            telefonoTextBox.TabIndex = 5;
            // 
            // telefonoLabel
            // 
            telefonoLabel.AutoSize = true;
            telefonoLabel.Location = new Point(151, 157);
            telefonoLabel.Name = "telefonoLabel";
            telefonoLabel.Size = new Size(230, 20);
            telefonoLabel.TabIndex = 4;
            telefonoLabel.Text = "Numero de Telefono del Alumno:";
            // 
            // carreraTextBox
            // 
            carreraTextBox.Location = new Point(398, 202);
            carreraTextBox.Name = "carreraTextBox";
            carreraTextBox.Size = new Size(125, 27);
            carreraTextBox.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(145, 268);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 6;
            // 
            // nombresTextBox
            // 
            nombresTextBox.Location = new Point(398, 68);
            nombresTextBox.Name = "nombresTextBox";
            nombresTextBox.Size = new Size(125, 27);
            nombresTextBox.TabIndex = 8;
            // 
            // agregarbutton
            // 
            agregarbutton.Location = new Point(260, 268);
            agregarbutton.Name = "agregarbutton";
            agregarbutton.Size = new Size(94, 29);
            agregarbutton.TabIndex = 9;
            agregarbutton.Text = "Agregar";
            agregarbutton.UseVisualStyleBackColor = true;
            agregarbutton.Click += agregarbutton_Click;
            // 
            // eliminarButton
            // 
            eliminarButton.Location = new Point(398, 268);
            eliminarButton.Name = "eliminarButton";
            eliminarButton.Size = new Size(94, 29);
            eliminarButton.TabIndex = 10;
            eliminarButton.Text = "eliminar";
            eliminarButton.UseVisualStyleBackColor = true;
            eliminarButton.Click += eliminarButton_Click;
            // 
            // datosListBox
            // 
            datosListBox.FormattingEnabled = true;
            datosListBox.Location = new Point(151, 317);
            datosListBox.Name = "datosListBox";
            datosListBox.Size = new Size(445, 104);
            datosListBox.TabIndex = 11;
            // 
            // carreraLabel
            // 
            carreraLabel.AutoSize = true;
            carreraLabel.Location = new Point(240, 202);
            carreraLabel.Name = "carreraLabel";
            carreraLabel.Size = new Size(139, 20);
            carreraLabel.TabIndex = 12;
            carreraLabel.Text = "Carrera del alumno:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(306, 23);
            label3.Name = "label3";
            label3.Size = new Size(156, 20);
            label3.TabIndex = 13;
            label3.Text = "Registro de Alumnos";
            // 
            // StudentSystem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(carreraLabel);
            Controls.Add(datosListBox);
            Controls.Add(eliminarButton);
            Controls.Add(agregarbutton);
            Controls.Add(nombresTextBox);
            Controls.Add(carreraTextBox);
            Controls.Add(label4);
            Controls.Add(telefonoTextBox);
            Controls.Add(telefonoLabel);
            Controls.Add(apellidosTextBox);
            Controls.Add(apellidosLabel);
            Controls.Add(nombresLabel);
            Name = "StudentSystem";
            Text = "StudentSystem";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nombresLabel;
        private TextBox apellidosTextBox;
        private Label apellidosLabel;
        private TextBox telefonoTextBox;
        private Label telefonoLabel;
        private TextBox carreraTextBox;
        private Label label4;
        private TextBox nombresTextBox;
        private Button agregarbutton;
        private Button eliminarButton;
        private ListBox datosListBox;
        private Label carreraLabel;
        private Label label3;
    }
}