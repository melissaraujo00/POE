namespace ValidationDemoUI
{
    partial class MainForm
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
            titleLabel = new Label();
            nameLabel = new Label();
            nameTextBox = new TextBox();
            ageTextBox = new TextBox();
            ageLabel = new Label();
            appointentLabel = new Label();
            appointentDatePicker = new DateTimePicker();
            saveButton = new Button();
            validationErrorProvider = new ErrorProvider(components);
            nameErrorLabel = new Label();
            ageErrorLabel = new Label();
            apormentErrorLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)validationErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(284, 56);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(204, 32);
            titleLabel.TabIndex = 0;
            titleLabel.Text = " Control de citas";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nameLabel.Location = new Point(113, 143);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(109, 30);
            nameLabel.TabIndex = 1;
            nameLabel.Text = "Nombre:";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(249, 144);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(409, 31);
            nameTextBox.TabIndex = 2;
            nameTextBox.Validating += nameTextBox_Validating;
            // 
            // ageTextBox
            // 
            ageTextBox.Location = new Point(249, 209);
            ageTextBox.Name = "ageTextBox";
            ageTextBox.Size = new Size(409, 31);
            ageTextBox.TabIndex = 4;
            ageTextBox.Validating += ageTextBox_Validating;
            // 
            // ageLabel
            // 
            ageLabel.AutoSize = true;
            ageLabel.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ageLabel.Location = new Point(113, 208);
            ageLabel.Name = "ageLabel";
            ageLabel.Size = new Size(72, 30);
            ageLabel.TabIndex = 3;
            ageLabel.Text = "Edad:";
            // 
            // appointentLabel
            // 
            appointentLabel.AutoSize = true;
            appointentLabel.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            appointentLabel.Location = new Point(113, 282);
            appointentLabel.Name = "appointentLabel";
            appointentLabel.Size = new Size(126, 30);
            appointentLabel.TabIndex = 5;
            appointentLabel.Text = "Fecha cita:";
            // 
            // appointentDatePicker
            // 
            appointentDatePicker.Location = new Point(249, 282);
            appointentDatePicker.Name = "appointentDatePicker";
            appointentDatePicker.Size = new Size(430, 31);
            appointentDatePicker.TabIndex = 6;
            appointentDatePicker.Validating += appointentDatePicker_Validating;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(271, 361);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(358, 34);
            saveButton.TabIndex = 7;
            saveButton.Text = "Guardar";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // validationErrorProvider
            // 
            validationErrorProvider.ContainerControl = this;
            // 
            // nameErrorLabel
            // 
            nameErrorLabel.AutoSize = true;
            nameErrorLabel.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nameErrorLabel.ForeColor = Color.Crimson;
            nameErrorLabel.Location = new Point(248, 178);
            nameErrorLabel.Name = "nameErrorLabel";
            nameErrorLabel.Size = new Size(0, 25);
            nameErrorLabel.TabIndex = 8;
            // 
            // ageErrorLabel
            // 
            ageErrorLabel.AutoSize = true;
            ageErrorLabel.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ageErrorLabel.ForeColor = Color.Red;
            ageErrorLabel.Location = new Point(252, 253);
            ageErrorLabel.Name = "ageErrorLabel";
            ageErrorLabel.Size = new Size(0, 25);
            ageErrorLabel.TabIndex = 9;
            // 
            // apormentErrorLabel
            // 
            apormentErrorLabel.AutoSize = true;
            apormentErrorLabel.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            apormentErrorLabel.ForeColor = Color.Red;
            apormentErrorLabel.Location = new Point(248, 323);
            apormentErrorLabel.Name = "apormentErrorLabel";
            apormentErrorLabel.Size = new Size(0, 25);
            apormentErrorLabel.TabIndex = 10;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(apormentErrorLabel);
            Controls.Add(ageErrorLabel);
            Controls.Add(nameErrorLabel);
            Controls.Add(saveButton);
            Controls.Add(appointentDatePicker);
            Controls.Add(appointentLabel);
            Controls.Add(ageTextBox);
            Controls.Add(ageLabel);
            Controls.Add(nameTextBox);
            Controls.Add(nameLabel);
            Controls.Add(titleLabel);
            Name = "MainForm";
            Text = "MainForm";
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)validationErrorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label nameLabel;
        private TextBox nameTextBox;
        private TextBox ageTextBox;
        private Label ageLabel;
        private Label appointentLabel;
        private DateTimePicker appointentDatePicker;
        private Button saveButton;
        private ErrorProvider validationErrorProvider;
        private Label nameErrorLabel;
        private Label apormentErrorLabel;
        private Label ageErrorLabel;
    }
}