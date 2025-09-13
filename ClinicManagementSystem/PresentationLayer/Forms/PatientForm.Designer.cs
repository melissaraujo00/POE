namespace PresentationLayer.Forms
{
    partial class PatientForm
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
            patientsDataGridView = new DataGridView();
            titleLabel = new Label();
            patientsFormGroupBox = new GroupBox();
            doctorComboBox = new ComboBox();
            doctorLabel = new Label();
            ageTextBox = new TextBox();
            ageLabel = new Label();
            lastNameTexBox = new TextBox();
            lastNameLabel = new Label();
            firstNameTextBox = new TextBox();
            firstNameLabel = new Label();
            savePatientButton = new Button();
            editPatientButton = new Button();
            deletePatientButton = new Button();
            ((System.ComponentModel.ISupportInitialize)patientsDataGridView).BeginInit();
            patientsFormGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // patientsDataGridView
            // 
            patientsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            patientsDataGridView.Location = new Point(91, 514);
            patientsDataGridView.Margin = new Padding(4);
            patientsDataGridView.Name = "patientsDataGridView";
            patientsDataGridView.RowHeadersWidth = 51;
            patientsDataGridView.Size = new Size(804, 235);
            patientsDataGridView.TabIndex = 1;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(282, 55);
            titleLabel.Margin = new Padding(4, 0, 4, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(334, 45);
            titleLabel.TabIndex = 2;
            titleLabel.Text = "Listado de Pacientes";
            // 
            // patientsFormGroupBox
            // 
            patientsFormGroupBox.Controls.Add(doctorComboBox);
            patientsFormGroupBox.Controls.Add(doctorLabel);
            patientsFormGroupBox.Controls.Add(ageTextBox);
            patientsFormGroupBox.Controls.Add(ageLabel);
            patientsFormGroupBox.Controls.Add(lastNameTexBox);
            patientsFormGroupBox.Controls.Add(lastNameLabel);
            patientsFormGroupBox.Controls.Add(firstNameTextBox);
            patientsFormGroupBox.Controls.Add(firstNameLabel);
            patientsFormGroupBox.Location = new Point(91, 136);
            patientsFormGroupBox.Margin = new Padding(4);
            patientsFormGroupBox.Name = "patientsFormGroupBox";
            patientsFormGroupBox.Padding = new Padding(4);
            patientsFormGroupBox.Size = new Size(804, 279);
            patientsFormGroupBox.TabIndex = 3;
            patientsFormGroupBox.TabStop = false;
            patientsFormGroupBox.Text = "Formulario";
            // 
            // doctorComboBox
            // 
            doctorComboBox.FormattingEnabled = true;
            doctorComboBox.Location = new Point(448, 210);
            doctorComboBox.Margin = new Padding(4);
            doctorComboBox.Name = "doctorComboBox";
            doctorComboBox.Size = new Size(296, 33);
            doctorComboBox.TabIndex = 7;
            // 
            // doctorLabel
            // 
            doctorLabel.AutoSize = true;
            doctorLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            doctorLabel.Location = new Point(448, 162);
            doctorLabel.Margin = new Padding(4, 0, 4, 0);
            doctorLabel.Name = "doctorLabel";
            doctorLabel.Size = new Size(93, 32);
            doctorLabel.TabIndex = 6;
            doctorLabel.Text = "Doctor";
            // 
            // ageTextBox
            // 
            ageTextBox.BorderStyle = BorderStyle.FixedSingle;
            ageTextBox.Location = new Point(42, 210);
            ageTextBox.Margin = new Padding(4);
            ageTextBox.Name = "ageTextBox";
            ageTextBox.Size = new Size(297, 31);
            ageTextBox.TabIndex = 5;
            // 
            // ageLabel
            // 
            ageLabel.AutoSize = true;
            ageLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ageLabel.Location = new Point(35, 162);
            ageLabel.Margin = new Padding(4, 0, 4, 0);
            ageLabel.Name = "ageLabel";
            ageLabel.Size = new Size(70, 32);
            ageLabel.TabIndex = 4;
            ageLabel.Text = "Edad";
            // 
            // lastNameTexBox
            // 
            lastNameTexBox.BorderStyle = BorderStyle.FixedSingle;
            lastNameTexBox.Location = new Point(448, 91);
            lastNameTexBox.Margin = new Padding(4);
            lastNameTexBox.Name = "lastNameTexBox";
            lastNameTexBox.Size = new Size(297, 31);
            lastNameTexBox.TabIndex = 3;
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lastNameLabel.Location = new Point(440, 44);
            lastNameLabel.Margin = new Padding(4, 0, 4, 0);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(121, 32);
            lastNameLabel.TabIndex = 2;
            lastNameLabel.Text = "Apellidos";
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            firstNameTextBox.Location = new Point(29, 91);
            firstNameTextBox.Margin = new Padding(4);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(297, 31);
            firstNameTextBox.TabIndex = 1;
            // 
            // firstNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            firstNameLabel.Location = new Point(21, 44);
            firstNameLabel.Margin = new Padding(4, 0, 4, 0);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(108, 32);
            firstNameLabel.TabIndex = 0;
            firstNameLabel.Text = "Nombre";
            // 
            // savePatientButton
            // 
            savePatientButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            savePatientButton.Location = new Point(91, 439);
            savePatientButton.Margin = new Padding(4);
            savePatientButton.Name = "savePatientButton";
            savePatientButton.Size = new Size(194, 51);
            savePatientButton.TabIndex = 4;
            savePatientButton.Text = "Guardar";
            savePatientButton.UseVisualStyleBackColor = true;
            savePatientButton.Click += savePatientButton_Click;
            // 
            // editPatientButton
            // 
            editPatientButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editPatientButton.Location = new Point(383, 439);
            editPatientButton.Margin = new Padding(4);
            editPatientButton.Name = "editPatientButton";
            editPatientButton.Size = new Size(194, 51);
            editPatientButton.TabIndex = 5;
            editPatientButton.Text = "Editar";
            editPatientButton.UseVisualStyleBackColor = true;
            editPatientButton.Click += editPatientButton_Click;
            // 
            // deletePatientButton
            // 
            deletePatientButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deletePatientButton.Location = new Point(662, 439);
            deletePatientButton.Margin = new Padding(4);
            deletePatientButton.Name = "deletePatientButton";
            deletePatientButton.Size = new Size(194, 51);
            deletePatientButton.TabIndex = 6;
            deletePatientButton.Text = "Eliminar";
            deletePatientButton.UseVisualStyleBackColor = true;
            deletePatientButton.Click += deletePatientButton_Click;
            // 
            // PatientForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(992, 764);
            Controls.Add(deletePatientButton);
            Controls.Add(editPatientButton);
            Controls.Add(savePatientButton);
            Controls.Add(patientsFormGroupBox);
            Controls.Add(titleLabel);
            Controls.Add(patientsDataGridView);
            Margin = new Padding(4);
            Name = "PatientForm";
            Text = "PatientForm";
            ((System.ComponentModel.ISupportInitialize)patientsDataGridView).EndInit();
            patientsFormGroupBox.ResumeLayout(false);
            patientsFormGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView patientsDataGridView;
        private Label titleLabel;
        private GroupBox patientsFormGroupBox;
        private Label firstNameLabel;
        private TextBox lastNameTexBox;
        private Label lastNameLabel;
        private TextBox firstNameTextBox;
        private TextBox ageTextBox;
        private Label ageLabel;
        private Label doctorLabel;
        private ComboBox doctorComboBox;
        private Button savePatientButton;
        private Button editPatientButton;
        private Button deletePatientButton;
    }
}