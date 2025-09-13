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
            components = new System.ComponentModel.Container();
            titleCategory = new Label();
            nameCategoryLabel = new Label();
            nameCategoryTextBox = new TextBox();
            descriptionLabel = new Label();
            descriptionTextBox = new TextBox();
            saveCategoryButton = new Button();
            updateCategoryButton = new Button();
            deleteCategoryButton = new Button();
            CategoryDataGridView = new DataGridView();
            errorProvider = new ErrorProvider(components);
            nameCategoryErrorProvide = new Label();
            descriptionErrorProvide = new Label();
            ((System.ComponentModel.ISupportInitialize)CategoryDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // titleCategory
            // 
            titleCategory.AutoSize = true;
            titleCategory.Location = new Point(596, 34);
            titleCategory.Name = "titleCategory";
            titleCategory.Size = new Size(237, 25);
            titleCategory.TabIndex = 0;
            titleCategory.Text = "Adminitracion de Categorias";
            // 
            // nameCategoryLabel
            // 
            nameCategoryLabel.AutoSize = true;
            nameCategoryLabel.Location = new Point(68, 142);
            nameCategoryLabel.Name = "nameCategoryLabel";
            nameCategoryLabel.Size = new Size(168, 25);
            nameCategoryLabel.TabIndex = 1;
            nameCategoryLabel.Text = "Nombre Categoria: ";
            // 
            // nameCategoryTextBox
            // 
            nameCategoryTextBox.Location = new Point(68, 183);
            nameCategoryTextBox.Name = "nameCategoryTextBox";
            nameCategoryTextBox.Size = new Size(435, 31);
            nameCategoryTextBox.TabIndex = 2;
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new Point(68, 267);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(108, 25);
            descriptionLabel.TabIndex = 3;
            descriptionLabel.Text = "Descripcion:";
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Location = new Point(68, 312);
            descriptionTextBox.Multiline = true;
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(435, 175);
            descriptionTextBox.TabIndex = 4;
            // 
            // saveCategoryButton
            // 
            saveCategoryButton.Location = new Point(73, 547);
            saveCategoryButton.Name = "saveCategoryButton";
            saveCategoryButton.Size = new Size(112, 34);
            saveCategoryButton.TabIndex = 5;
            saveCategoryButton.Text = "Guardar";
            saveCategoryButton.UseVisualStyleBackColor = true;
            saveCategoryButton.Click += saveCategoryButton_Click;
            // 
            // updateCategoryButton
            // 
            updateCategoryButton.Location = new Point(233, 547);
            updateCategoryButton.Name = "updateCategoryButton";
            updateCategoryButton.Size = new Size(112, 34);
            updateCategoryButton.TabIndex = 6;
            updateCategoryButton.Text = "Editar";
            updateCategoryButton.UseVisualStyleBackColor = true;
            updateCategoryButton.Click += updateCategoryButton_Click;
            // 
            // deleteCategoryButton
            // 
            deleteCategoryButton.Location = new Point(396, 547);
            deleteCategoryButton.Name = "deleteCategoryButton";
            deleteCategoryButton.Size = new Size(112, 34);
            deleteCategoryButton.TabIndex = 7;
            deleteCategoryButton.Text = "Eliminar";
            deleteCategoryButton.UseVisualStyleBackColor = true;
            deleteCategoryButton.Click += deleteCategoryButton_Click;
            // 
            // CategoryDataGridView
            // 
            CategoryDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CategoryDataGridView.Location = new Point(596, 111);
            CategoryDataGridView.Name = "CategoryDataGridView";
            CategoryDataGridView.RowHeadersWidth = 62;
            CategoryDataGridView.Size = new Size(740, 424);
            CategoryDataGridView.TabIndex = 8;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // nameCategoryErrorProvide
            // 
            nameCategoryErrorProvide.AutoSize = true;
            nameCategoryErrorProvide.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            nameCategoryErrorProvide.ForeColor = Color.Red;
            nameCategoryErrorProvide.Location = new Point(70, 219);
            nameCategoryErrorProvide.Name = "nameCategoryErrorProvide";
            nameCategoryErrorProvide.Size = new Size(0, 25);
            nameCategoryErrorProvide.TabIndex = 9;
            // 
            // descriptionErrorProvide
            // 
            descriptionErrorProvide.AutoSize = true;
            descriptionErrorProvide.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            descriptionErrorProvide.ForeColor = Color.Red;
            descriptionErrorProvide.Location = new Point(65, 492);
            descriptionErrorProvide.Name = "descriptionErrorProvide";
            descriptionErrorProvide.Size = new Size(0, 25);
            descriptionErrorProvide.TabIndex = 10;
            // 
            // CategoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1391, 634);
            Controls.Add(descriptionErrorProvide);
            Controls.Add(nameCategoryErrorProvide);
            Controls.Add(CategoryDataGridView);
            Controls.Add(deleteCategoryButton);
            Controls.Add(updateCategoryButton);
            Controls.Add(saveCategoryButton);
            Controls.Add(descriptionTextBox);
            Controls.Add(descriptionLabel);
            Controls.Add(nameCategoryTextBox);
            Controls.Add(nameCategoryLabel);
            Controls.Add(titleCategory);
            Name = "CategoryForm";
            Text = "CategoryForm";
            ((System.ComponentModel.ISupportInitialize)CategoryDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleCategory;
        private Label nameCategoryLabel;
        private TextBox nameCategoryTextBox;
        private Label descriptionLabel;
        private TextBox descriptionTextBox;
        private Button saveCategoryButton;
        private Button updateCategoryButton;
        private Button deleteCategoryButton;
        private DataGridView CategoryDataGridView;
        private ErrorProvider errorProvider;
        private Label descriptionErrorProvide;
        private Label nameCategoryErrorProvide;
    }
}