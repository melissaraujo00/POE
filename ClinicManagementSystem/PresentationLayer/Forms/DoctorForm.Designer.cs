namespace PresentationLayer.Forms
{
    partial class DoctorForm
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
            components = new System.ComponentModel.Container();
            doctorDataGridView = new DataGridView();
            firstNmeLabel = new Label();
            firstNameTextBox = new TextBox();
            lastNameTextBox = new TextBox();
            lastNameLabel = new Label();
            addDoctorButton = new Button();
            deleteDoctorButton = new Button();
            editDoctorButton = new Button();
            validationErrorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)doctorDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)validationErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // doctorDataGridView
            // 
            doctorDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            doctorDataGridView.Location = new Point(41, 329);
            doctorDataGridView.Name = "doctorDataGridView";
            doctorDataGridView.RowHeadersWidth = 62;
            doctorDataGridView.Size = new Size(721, 225);
            doctorDataGridView.TabIndex = 0;
            // 
            // firstNmeLabel
            // 
            firstNmeLabel.AutoSize = true;
            firstNmeLabel.Location = new Point(81, 40);
            firstNmeLabel.Name = "firstNmeLabel";
            firstNmeLabel.Size = new Size(82, 25);
            firstNmeLabel.TabIndex = 1;
            firstNmeLabel.Text = "Nombre:";
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(81, 91);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(256, 31);
            firstNameTextBox.TabIndex = 2;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(81, 196);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(256, 31);
            lastNameTextBox.TabIndex = 4;
            // 
            // lastNameLabel
            // 
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(81, 145);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(82, 25);
            lastNameLabel.TabIndex = 3;
            lastNameLabel.Text = "Apellido:";
            // 
            // addDoctorButton
            // 
            addDoctorButton.Location = new Point(81, 269);
            addDoctorButton.Name = "addDoctorButton";
            addDoctorButton.Size = new Size(112, 34);
            addDoctorButton.TabIndex = 5;
            addDoctorButton.Text = "Guardar";
            addDoctorButton.UseVisualStyleBackColor = true;
            addDoctorButton.Click += addDoctorButton_Click;
            // 
            // deleteDoctorButton
            // 
            deleteDoctorButton.Location = new Point(289, 269);
            deleteDoctorButton.Name = "deleteDoctorButton";
            deleteDoctorButton.Size = new Size(112, 34);
            deleteDoctorButton.TabIndex = 6;
            deleteDoctorButton.Text = "Eliminar";
            deleteDoctorButton.UseVisualStyleBackColor = true;
            deleteDoctorButton.Click += deleteDoctorButton_Click;
            // 
            // editDoctorButton
            // 
            editDoctorButton.Location = new Point(523, 269);
            editDoctorButton.Name = "editDoctorButton";
            editDoctorButton.Size = new Size(112, 34);
            editDoctorButton.TabIndex = 7;
            editDoctorButton.Text = "Editar";
            editDoctorButton.UseVisualStyleBackColor = true;
            editDoctorButton.Click += editDoctorButton_Click;
            // 
            // validationErrorProvider
            // 
            validationErrorProvider.ContainerControl = this;
            // 
            // DoctorForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 676);
            Controls.Add(editDoctorButton);
            Controls.Add(deleteDoctorButton);
            Controls.Add(addDoctorButton);
            Controls.Add(lastNameTextBox);
            Controls.Add(lastNameLabel);
            Controls.Add(firstNameTextBox);
            Controls.Add(firstNmeLabel);
            Controls.Add(doctorDataGridView);
            Name = "DoctorForm";
            Text = "DoctorForm";
            ((System.ComponentModel.ISupportInitialize)doctorDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)validationErrorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView doctorDataGridView;
        private Label firstNmeLabel;
        private TextBox firstNameTextBox;
        private TextBox lastNameTextBox;
        private Label lastNameLabel;
        private Button addDoctorButton;
        private Button deleteDoctorButton;
        private Button editDoctorButton;
        private ErrorProvider validationErrorProvider;
    }
}