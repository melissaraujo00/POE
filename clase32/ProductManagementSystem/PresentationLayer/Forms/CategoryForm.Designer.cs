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
            deleteButton = new Button();
            editButton = new Button();
            SaveButton = new Button();
            nameTextBox = new TextBox();
            nameLabel = new Label();
            categoriesReportButton = new Button();
            categoriesDataGridView = new DataGridView();
            searchGroupBox = new GroupBox();
            searchButton = new Button();
            searchTextBox = new TextBox();
            label1 = new Label();
            filterGroupBox = new GroupBox();
            endDateTimePicker = new DateTimePicker();
            startDateTimePicker = new DateTimePicker();
            endDateLabel = new Label();
            filterButton = new Button();
            startDateLabel = new Label();
            loadCategoriesButton = new Button();
            categoryFormGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)categoriesDataGridView).BeginInit();
            searchGroupBox.SuspendLayout();
            filterGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(489, 21);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(297, 38);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Listado de Categorias";
            // 
            // categoryFormGroupBox
            // 
            categoryFormGroupBox.Controls.Add(deleteButton);
            categoryFormGroupBox.Controls.Add(editButton);
            categoryFormGroupBox.Controls.Add(SaveButton);
            categoryFormGroupBox.Controls.Add(nameTextBox);
            categoryFormGroupBox.Controls.Add(nameLabel);
            categoryFormGroupBox.Location = new Point(67, 95);
            categoryFormGroupBox.Name = "categoryFormGroupBox";
            categoryFormGroupBox.Size = new Size(564, 210);
            categoryFormGroupBox.TabIndex = 1;
            categoryFormGroupBox.TabStop = false;
            categoryFormGroupBox.Text = "Formulario";
            // 
            // deleteButton
            // 
            deleteButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            deleteButton.Location = new Point(374, 156);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(140, 38);
            deleteButton.TabIndex = 4;
            deleteButton.Text = "Eliminar";
            deleteButton.UseVisualStyleBackColor = true;
            // 
            // editButton
            // 
            editButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            editButton.Location = new Point(198, 156);
            editButton.Name = "editButton";
            editButton.Size = new Size(140, 38);
            editButton.TabIndex = 3;
            editButton.Text = "Editar";
            editButton.UseVisualStyleBackColor = true;
            editButton.Click += editButton_Click;
            // 
            // SaveButton
            // 
            SaveButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SaveButton.Location = new Point(22, 156);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(140, 38);
            SaveButton.TabIndex = 2;
            SaveButton.Text = "Guardar";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // nameTextBox
            // 
            nameTextBox.BorderStyle = BorderStyle.FixedSingle;
            nameTextBox.Location = new Point(20, 104);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(494, 27);
            nameTextBox.TabIndex = 1;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nameLabel.Location = new Point(16, 50);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(103, 28);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Categoría";
            // 
            // categoriesReportButton
            // 
            categoriesReportButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            categoriesReportButton.Location = new Point(171, 140);
            categoriesReportButton.Name = "categoriesReportButton";
            categoriesReportButton.Size = new Size(140, 38);
            categoriesReportButton.TabIndex = 5;
            categoriesReportButton.Text = "Reporte PDF";
            categoriesReportButton.UseVisualStyleBackColor = true;
            categoriesReportButton.Click += categoriesReportButton_Click;
            // 
            // categoriesDataGridView
            // 
            categoriesDataGridView.AllowUserToAddRows = false;
            categoriesDataGridView.AllowUserToDeleteRows = false;
            categoriesDataGridView.AllowUserToResizeColumns = false;
            categoriesDataGridView.AllowUserToResizeRows = false;
            categoriesDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            categoriesDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            categoriesDataGridView.Location = new Point(67, 511);
            categoriesDataGridView.Name = "categoriesDataGridView";
            categoriesDataGridView.RowHeadersWidth = 51;
            categoriesDataGridView.Size = new Size(1151, 180);
            categoriesDataGridView.TabIndex = 2;
            // 
            // searchGroupBox
            // 
            searchGroupBox.Controls.Add(searchButton);
            searchGroupBox.Controls.Add(searchTextBox);
            searchGroupBox.Controls.Add(label1);
            searchGroupBox.Controls.Add(categoriesReportButton);
            searchGroupBox.Location = new Point(659, 111);
            searchGroupBox.Name = "searchGroupBox";
            searchGroupBox.Size = new Size(559, 194);
            searchGroupBox.TabIndex = 3;
            searchGroupBox.TabStop = false;
            searchGroupBox.Text = "Buscador";
            // 
            // searchButton
            // 
            searchButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            searchButton.Location = new Point(342, 140);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(140, 38);
            searchButton.TabIndex = 6;
            searchButton.Text = "Buscar";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // searchTextBox
            // 
            searchTextBox.BorderStyle = BorderStyle.FixedSingle;
            searchTextBox.Location = new Point(26, 88);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(456, 27);
            searchTextBox.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 34);
            label1.Name = "label1";
            label1.Size = new Size(75, 28);
            label1.TabIndex = 6;
            label1.Text = "Buscar";
            // 
            // filterGroupBox
            // 
            filterGroupBox.Controls.Add(loadCategoriesButton);
            filterGroupBox.Controls.Add(endDateTimePicker);
            filterGroupBox.Controls.Add(startDateTimePicker);
            filterGroupBox.Controls.Add(endDateLabel);
            filterGroupBox.Controls.Add(filterButton);
            filterGroupBox.Controls.Add(startDateLabel);
            filterGroupBox.Location = new Point(67, 327);
            filterGroupBox.Name = "filterGroupBox";
            filterGroupBox.Size = new Size(1151, 127);
            filterGroupBox.TabIndex = 7;
            filterGroupBox.TabStop = false;
            filterGroupBox.Text = "Filtado por Fechas";
            // 
            // endDateTimePicker
            // 
            endDateTimePicker.Format = DateTimePickerFormat.Short;
            endDateTimePicker.Location = new Point(337, 76);
            endDateTimePicker.Name = "endDateTimePicker";
            endDateTimePicker.Size = new Size(226, 27);
            endDateTimePicker.TabIndex = 9;
            // 
            // startDateTimePicker
            // 
            startDateTimePicker.Format = DateTimePickerFormat.Short;
            startDateTimePicker.Location = new Point(32, 76);
            startDateTimePicker.Name = "startDateTimePicker";
            startDateTimePicker.Size = new Size(226, 27);
            startDateTimePicker.TabIndex = 8;
            // 
            // endDateLabel
            // 
            endDateLabel.AutoSize = true;
            endDateLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            endDateLabel.Location = new Point(337, 34);
            endDateLabel.Name = "endDateLabel";
            endDateLabel.Size = new Size(66, 28);
            endDateLabel.TabIndex = 7;
            endDateLabel.Text = "Hasta";
            // 
            // filterButton
            // 
            filterButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            filterButton.Location = new Point(592, 69);
            filterButton.Name = "filterButton";
            filterButton.Size = new Size(140, 38);
            filterButton.TabIndex = 6;
            filterButton.Text = "Filtrar";
            filterButton.UseVisualStyleBackColor = true;
            filterButton.Click += filterButton_Click;
            // 
            // startDateLabel
            // 
            startDateLabel.AutoSize = true;
            startDateLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            startDateLabel.Location = new Point(26, 34);
            startDateLabel.Name = "startDateLabel";
            startDateLabel.Size = new Size(70, 28);
            startDateLabel.TabIndex = 6;
            startDateLabel.Text = "Desde";
            // 
            // loadCategoriesButton
            // 
            loadCategoriesButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loadCategoriesButton.Location = new Point(763, 65);
            loadCategoriesButton.Name = "loadCategoriesButton";
            loadCategoriesButton.Size = new Size(251, 38);
            loadCategoriesButton.TabIndex = 10;
            loadCategoriesButton.Text = "Cargar Categorias";
            loadCategoriesButton.UseVisualStyleBackColor = true;
            loadCategoriesButton.Click += loadCategoriesButton_Click;
            // 
            // CategoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1230, 703);
            Controls.Add(filterGroupBox);
            Controls.Add(searchGroupBox);
            Controls.Add(categoriesDataGridView);
            Controls.Add(categoryFormGroupBox);
            Controls.Add(titleLabel);
            Name = "CategoryForm";
            Text = "CategoryForm";
            categoryFormGroupBox.ResumeLayout(false);
            categoryFormGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)categoriesDataGridView).EndInit();
            searchGroupBox.ResumeLayout(false);
            searchGroupBox.PerformLayout();
            filterGroupBox.ResumeLayout(false);
            filterGroupBox.PerformLayout();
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
        private GroupBox searchGroupBox;
        private Button searchButton;
        private TextBox searchTextBox;
        private Label label1;
        private GroupBox filterGroupBox;
        private Label endDateLabel;
        private Button filterButton;
        private Label startDateLabel;
        private DateTimePicker endDateTimePicker;
        private DateTimePicker startDateTimePicker;
        private Button loadCategoriesButton;
    }
}