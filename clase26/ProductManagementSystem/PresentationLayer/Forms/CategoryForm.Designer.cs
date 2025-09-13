namespace PresentationLayer.Forms
{
    partial class CategoryForm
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
            titleLabel = new Label();
            categoryFormGroupBox = new GroupBox();
            categoriesReportButton = new Button();
            deleteButton = new Button();
            editButton = new Button();
            SaveButton = new Button();
            nameTextBox = new TextBox();
            nameLabel = new Label();
            categoriesDataGridView = new DataGridView();
            groupBox1 = new GroupBox();
            label1 = new Label();
            searchTextBox = new TextBox();
            searchButton = new Button();
            categoryFormGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)categoriesDataGridView).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(271, 28);
            titleLabel.Margin = new Padding(4, 0, 4, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(353, 45);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Listado de Categorias";
            // 
            // categoryFormGroupBox
            // 
            categoryFormGroupBox.Controls.Add(categoriesReportButton);
            categoryFormGroupBox.Controls.Add(deleteButton);
            categoryFormGroupBox.Controls.Add(editButton);
            categoryFormGroupBox.Controls.Add(SaveButton);
            categoryFormGroupBox.Controls.Add(nameTextBox);
            categoryFormGroupBox.Controls.Add(nameLabel);
            categoryFormGroupBox.Location = new Point(84, 119);
            categoryFormGroupBox.Margin = new Padding(4);
            categoryFormGroupBox.Name = "categoryFormGroupBox";
            categoryFormGroupBox.Padding = new Padding(4);
            categoryFormGroupBox.Size = new Size(705, 399);
            categoryFormGroupBox.TabIndex = 1;
            categoryFormGroupBox.TabStop = false;
            categoryFormGroupBox.Text = "Formulario";
            // 
            // categoriesReportButton
            // 
            categoriesReportButton.Location = new Point(41, 299);
            categoriesReportButton.Name = "categoriesReportButton";
            categoriesReportButton.Size = new Size(162, 52);
            categoriesReportButton.TabIndex = 5;
            categoriesReportButton.Text = "Reporte PDF";
            categoriesReportButton.UseVisualStyleBackColor = true;
            categoriesReportButton.Click += categoriesReportButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            deleteButton.Location = new Point(468, 195);
            deleteButton.Margin = new Padding(4);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(175, 48);
            deleteButton.TabIndex = 4;
            deleteButton.Text = "Eliminar";
            deleteButton.UseVisualStyleBackColor = true;
            // 
            // editButton
            // 
            editButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            editButton.Location = new Point(248, 195);
            editButton.Margin = new Padding(4);
            editButton.Name = "editButton";
            editButton.Size = new Size(175, 48);
            editButton.TabIndex = 3;
            editButton.Text = "Editar";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += editButton_Click;
            // 
            // SaveButton
            // 
            SaveButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SaveButton.Location = new Point(28, 195);
            SaveButton.Margin = new Padding(4);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(175, 48);
            SaveButton.TabIndex = 2;
            SaveButton.Text = "Guardar";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // nameTextBox
            // 
            nameTextBox.BorderStyle = BorderStyle.FixedSingle;
            nameTextBox.Location = new Point(25, 130);
            nameTextBox.Margin = new Padding(4);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(617, 31);
            nameTextBox.TabIndex = 1;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nameLabel.Location = new Point(20, 62);
            nameLabel.Margin = new Padding(4, 0, 4, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(124, 32);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Categoría";
            // 
            // categoriesDataGridView
            // 
            categoriesDataGridView.AllowUserToAddRows = false;
            categoriesDataGridView.AllowUserToDeleteRows = false;
            categoriesDataGridView.AllowUserToResizeColumns = false;
            categoriesDataGridView.AllowUserToResizeRows = false;
            categoriesDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            categoriesDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            categoriesDataGridView.Location = new Point(84, 572);
            categoriesDataGridView.Margin = new Padding(4);
            categoriesDataGridView.Name = "categoriesDataGridView";
            categoriesDataGridView.RowHeadersWidth = 51;
            categoriesDataGridView.Size = new Size(1422, 344);
            categoriesDataGridView.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(searchButton);
            groupBox1.Controls.Add(searchTextBox);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(852, 137);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(702, 341);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 44);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(90, 32);
            label1.TabIndex = 6;
            label1.Text = "Buscar";
            // 
            // searchTextBox
            // 
            searchTextBox.BorderStyle = BorderStyle.FixedSingle;
            searchTextBox.Location = new Point(24, 112);
            searchTextBox.Margin = new Padding(4);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(617, 31);
            searchTextBox.TabIndex = 6;
            // 
            // searchButton
            // 
            searchButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            searchButton.Location = new Point(466, 211);
            searchButton.Margin = new Padding(4);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(175, 48);
            searchButton.TabIndex = 6;
            searchButton.Text = "Buscar";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // CategoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1592, 961);
            Controls.Add(groupBox1);
            Controls.Add(categoriesDataGridView);
            Controls.Add(categoryFormGroupBox);
            Controls.Add(titleLabel);
            Margin = new Padding(4);
            Name = "CategoryForm";
            Text = "CategoryForm";
            categoryFormGroupBox.ResumeLayout(false);
            categoryFormGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)categoriesDataGridView).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private GroupBox categoryFormGroupBox;
        private TextBox nameTextBox;
        private Label nameLabel;
        private Button deleteButton;
        private Button editButton;
        private Button SaveButton;
        private DataGridView categoriesDataGridView;
        private Button categoriesReportButton;
        private GroupBox groupBox1;
        private Button searchButton;
        private TextBox searchTextBox;
        private Label label1;
    }
}