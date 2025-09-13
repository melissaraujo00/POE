namespace Parcial2._0
{
    partial class TardemarkForm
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
            titleLabel = new Label();
            nameSupplierLabel = new Label();
            nameSupplierTextBox = new TextBox();
            errorValidationLabel = new Label();
            saveTrademarkButton = new Button();
            deleteTrademarkButton = new Button();
            updateTrademarkButton = new Button();
            TardemarkDataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)TardemarkDataGridView).BeginInit();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(552, 26);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(59, 25);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "label1";
            // 
            // nameSupplierLabel
            // 
            nameSupplierLabel.AutoSize = true;
            nameSupplierLabel.Location = new Point(39, 141);
            nameSupplierLabel.Name = "nameSupplierLabel";
            nameSupplierLabel.Size = new Size(198, 25);
            nameSupplierLabel.TabIndex = 1;
            nameSupplierLabel.Text = "Nombre del Proveedor:";
            // 
            // nameSupplierTextBox
            // 
            nameSupplierTextBox.Location = new Point(39, 194);
            nameSupplierTextBox.Name = "nameSupplierTextBox";
            nameSupplierTextBox.Size = new Size(352, 31);
            nameSupplierTextBox.TabIndex = 2;
            // 
            // errorValidationLabel
            // 
            errorValidationLabel.AutoSize = true;
            errorValidationLabel.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            errorValidationLabel.ForeColor = Color.Red;
            errorValidationLabel.Location = new Point(41, 235);
            errorValidationLabel.Name = "errorValidationLabel";
            errorValidationLabel.Size = new Size(0, 25);
            errorValidationLabel.TabIndex = 3;
            // 
            // saveTrademarkButton
            // 
            saveTrademarkButton.Location = new Point(51, 300);
            saveTrademarkButton.Name = "saveTrademarkButton";
            saveTrademarkButton.Size = new Size(112, 34);
            saveTrademarkButton.TabIndex = 4;
            saveTrademarkButton.Text = "Guardar";
            saveTrademarkButton.UseVisualStyleBackColor = true;
            // 
            // deleteTrademarkButton
            // 
            deleteTrademarkButton.Location = new Point(51, 429);
            deleteTrademarkButton.Name = "deleteTrademarkButton";
            deleteTrademarkButton.Size = new Size(112, 34);
            deleteTrademarkButton.TabIndex = 5;
            deleteTrademarkButton.Text = "Eliminar";
            deleteTrademarkButton.UseVisualStyleBackColor = true;
            // 
            // updateTrademarkButton
            // 
            updateTrademarkButton.Location = new Point(51, 358);
            updateTrademarkButton.Name = "updateTrademarkButton";
            updateTrademarkButton.Size = new Size(112, 34);
            updateTrademarkButton.TabIndex = 6;
            updateTrademarkButton.Text = "Editar";
            updateTrademarkButton.UseVisualStyleBackColor = true;
            // 
            // TardemarkDataGridView
            // 
            TardemarkDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TardemarkDataGridView.Location = new Point(478, 90);
            TardemarkDataGridView.Name = "TardemarkDataGridView";
            TardemarkDataGridView.RowHeadersWidth = 62;
            TardemarkDataGridView.Size = new Size(795, 407);
            TardemarkDataGridView.TabIndex = 7;
            // 
            // TardemarkForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1326, 583);
            Controls.Add(TardemarkDataGridView);
            Controls.Add(updateTrademarkButton);
            Controls.Add(deleteTrademarkButton);
            Controls.Add(saveTrademarkButton);
            Controls.Add(errorValidationLabel);
            Controls.Add(nameSupplierTextBox);
            Controls.Add(nameSupplierLabel);
            Controls.Add(titleLabel);
            Name = "TardemarkForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)TardemarkDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label nameSupplierLabel;
        private TextBox nameSupplierTextBox;
        private Label errorValidationLabel;
        private Button saveTrademarkButton;
        private Button deleteTrademarkButton;
        private Button updateTrademarkButton;
        private DataGridView TardemarkDataGridView;
    }
}
