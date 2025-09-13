namespace PresentationLayer.Forms
{
    partial class ProveedoresForm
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
            label1 = new Label();
            nameProveedorTextBox = new TextBox();
            telefonoTextBox = new TextBox();
            label2 = new Label();
            direccionTextBox = new TextBox();
            label3 = new Label();
            proveedorDataGridView = new DataGridView();
            saveProveedorButton = new Button();
            updateProveedorButton = new Button();
            deleteProveedorButton = new Button();
            ValidatiorError = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)proveedorDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ValidatiorError).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 143);
            label1.Name = "label1";
            label1.Size = new Size(82, 25);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // nameProveedorTextBox
            // 
            nameProveedorTextBox.Location = new Point(60, 184);
            nameProveedorTextBox.Name = "nameProveedorTextBox";
            nameProveedorTextBox.Size = new Size(325, 31);
            nameProveedorTextBox.TabIndex = 1;
            // 
            // telefonoTextBox
            // 
            telefonoTextBox.Location = new Point(60, 298);
            telefonoTextBox.Name = "telefonoTextBox";
            telefonoTextBox.Size = new Size(325, 31);
            telefonoTextBox.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 257);
            label2.Name = "label2";
            label2.Size = new Size(83, 25);
            label2.TabIndex = 2;
            label2.Text = "Telefono:";
            // 
            // direccionTextBox
            // 
            direccionTextBox.Location = new Point(60, 418);
            direccionTextBox.Name = "direccionTextBox";
            direccionTextBox.Size = new Size(325, 31);
            direccionTextBox.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 377);
            label3.Name = "label3";
            label3.Size = new Size(89, 25);
            label3.TabIndex = 4;
            label3.Text = "Direccion:";
            // 
            // proveedorDataGridView
            // 
            proveedorDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            proveedorDataGridView.Location = new Point(526, 123);
            proveedorDataGridView.Name = "proveedorDataGridView";
            proveedorDataGridView.RowHeadersWidth = 62;
            proveedorDataGridView.Size = new Size(807, 412);
            proveedorDataGridView.TabIndex = 6;
            // 
            // saveProveedorButton
            // 
            saveProveedorButton.Location = new Point(52, 517);
            saveProveedorButton.Name = "saveProveedorButton";
            saveProveedorButton.Size = new Size(119, 40);
            saveProveedorButton.TabIndex = 7;
            saveProveedorButton.Text = "Guardar";
            saveProveedorButton.UseVisualStyleBackColor = true;
            // 
            // updateProveedorButton
            // 
            updateProveedorButton.Location = new Point(206, 517);
            updateProveedorButton.Name = "updateProveedorButton";
            updateProveedorButton.Size = new Size(119, 40);
            updateProveedorButton.TabIndex = 8;
            updateProveedorButton.Text = "Editar";
            updateProveedorButton.UseVisualStyleBackColor = true;
            // 
            // deleteProveedorButton
            // 
            deleteProveedorButton.Location = new Point(365, 517);
            deleteProveedorButton.Name = "deleteProveedorButton";
            deleteProveedorButton.Size = new Size(119, 40);
            deleteProveedorButton.TabIndex = 9;
            deleteProveedorButton.Text = "Eliminar";
            deleteProveedorButton.UseVisualStyleBackColor = true;
            // 
            // ValidatiorError
            // 
            ValidatiorError.ContainerControl = this;
            // 
            // ProveedoresForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1363, 616);
            Controls.Add(deleteProveedorButton);
            Controls.Add(updateProveedorButton);
            Controls.Add(saveProveedorButton);
            Controls.Add(proveedorDataGridView);
            Controls.Add(direccionTextBox);
            Controls.Add(label3);
            Controls.Add(telefonoTextBox);
            Controls.Add(label2);
            Controls.Add(nameProveedorTextBox);
            Controls.Add(label1);
            Name = "ProveedoresForm";
            Text = "ProveedoresForm";
            ((System.ComponentModel.ISupportInitialize)proveedorDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)ValidatiorError).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox nameProveedorTextBox;
        private TextBox telefonoTextBox;
        private Label label2;
        private TextBox direccionTextBox;
        private Label label3;
        private DataGridView proveedorDataGridView;
        private Button saveProveedorButton;
        private Button updateProveedorButton;
        private Button deleteProveedorButton;
        private ErrorProvider ValidatiorError;
    }
}