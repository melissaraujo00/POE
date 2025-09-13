namespace LibraryManagementSystemUI.Forms
{
    partial class LibraryForm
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
            booksListGroupBox = new GroupBox();
            allBooksListBox = new ListBox();
            bookDataGroupBox = new GroupBox();
            autorTextBox = new TextBox();
            autorLabel = new Label();
            isbnTextBox = new TextBox();
            isbnLabel = new Label();
            nameTextBox = new TextBox();
            nameLabel = new Label();
            managementGroupBox = new GroupBox();
            addBookButton = new Button();
            borrowBookButton = new Button();
            booksListGroupBox.SuspendLayout();
            bookDataGroupBox.SuspendLayout();
            managementGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(307, 34);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(452, 48);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Administración Biblioteca";
            // 
            // booksListGroupBox
            // 
            booksListGroupBox.Controls.Add(allBooksListBox);
            booksListGroupBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            booksListGroupBox.Location = new Point(80, 124);
            booksListGroupBox.Name = "booksListGroupBox";
            booksListGroupBox.Size = new Size(425, 555);
            booksListGroupBox.TabIndex = 1;
            booksListGroupBox.TabStop = false;
            booksListGroupBox.Text = "Listado de libros";
            // 
            // allBooksListBox
            // 
            allBooksListBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            allBooksListBox.FormattingEnabled = true;
            allBooksListBox.HorizontalScrollbar = true;
            allBooksListBox.ItemHeight = 32;
            allBooksListBox.Location = new Point(36, 48);
            allBooksListBox.Name = "allBooksListBox";
            allBooksListBox.Size = new Size(357, 452);
            allBooksListBox.TabIndex = 0;
            // 
            // bookDataGroupBox
            // 
            bookDataGroupBox.Controls.Add(autorTextBox);
            bookDataGroupBox.Controls.Add(autorLabel);
            bookDataGroupBox.Controls.Add(isbnTextBox);
            bookDataGroupBox.Controls.Add(isbnLabel);
            bookDataGroupBox.Controls.Add(nameTextBox);
            bookDataGroupBox.Controls.Add(nameLabel);
            bookDataGroupBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bookDataGroupBox.Location = new Point(561, 133);
            bookDataGroupBox.Name = "bookDataGroupBox";
            bookDataGroupBox.Size = new Size(422, 394);
            bookDataGroupBox.TabIndex = 2;
            bookDataGroupBox.TabStop = false;
            bookDataGroupBox.Text = "Datos Libros";
            // 
            // autorTextBox
            // 
            autorTextBox.Location = new Point(48, 325);
            autorTextBox.Name = "autorTextBox";
            autorTextBox.Size = new Size(341, 39);
            autorTextBox.TabIndex = 5;
            // 
            // autorLabel
            // 
            autorLabel.AutoSize = true;
            autorLabel.Location = new Point(45, 276);
            autorLabel.Name = "autorLabel";
            autorLabel.Size = new Size(80, 32);
            autorLabel.TabIndex = 4;
            autorLabel.Text = "Autor";
            // 
            // isbnTextBox
            // 
            isbnTextBox.Location = new Point(45, 211);
            isbnTextBox.Name = "isbnTextBox";
            isbnTextBox.Size = new Size(339, 39);
            isbnTextBox.TabIndex = 3;
            // 
            // isbnLabel
            // 
            isbnLabel.AutoSize = true;
            isbnLabel.Location = new Point(45, 163);
            isbnLabel.Name = "isbnLabel";
            isbnLabel.Size = new Size(69, 32);
            isbnLabel.TabIndex = 2;
            isbnLabel.Text = "ISBN";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(45, 107);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(344, 39);
            nameTextBox.TabIndex = 1;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(45, 55);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(211, 32);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Nombre del libro";
            // 
            // managementGroupBox
            // 
            managementGroupBox.Controls.Add(borrowBookButton);
            managementGroupBox.Controls.Add(addBookButton);
            managementGroupBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            managementGroupBox.Location = new Point(566, 560);
            managementGroupBox.Name = "managementGroupBox";
            managementGroupBox.Size = new Size(417, 119);
            managementGroupBox.TabIndex = 3;
            managementGroupBox.TabStop = false;
            managementGroupBox.Text = "Administración";
            // 
            // addBookButton
            // 
            addBookButton.Location = new Point(17, 51);
            addBookButton.Name = "addBookButton";
            addBookButton.Size = new Size(141, 46);
            addBookButton.TabIndex = 0;
            addBookButton.Text = "Agregar";
            addBookButton.UseVisualStyleBackColor = true;
            addBookButton.Click += addBookButton_Click;
            // 
            // borrowBookButton
            // 
            borrowBookButton.Location = new Point(231, 51);
            borrowBookButton.Name = "borrowBookButton";
            borrowBookButton.Size = new Size(148, 46);
            borrowBookButton.TabIndex = 1;
            borrowBookButton.Text = "Prestar";
            borrowBookButton.UseVisualStyleBackColor = true;
            borrowBookButton.Click += borrowBookButton_Click;
            // 
            // LibraryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1031, 718);
            Controls.Add(managementGroupBox);
            Controls.Add(bookDataGroupBox);
            Controls.Add(booksListGroupBox);
            Controls.Add(titleLabel);
            Name = "LibraryForm";
            Text = "LibraryForm";
            booksListGroupBox.ResumeLayout(false);
            bookDataGroupBox.ResumeLayout(false);
            bookDataGroupBox.PerformLayout();
            managementGroupBox.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private GroupBox booksListGroupBox;
        private GroupBox bookDataGroupBox;
        private TextBox isbnTextBox;
        private Label isbnLabel;
        private TextBox nameTextBox;
        private Label nameLabel;
        private TextBox autorTextBox;
        private Label autorLabel;
        private GroupBox managementGroupBox;
        private Button addBookButton;
        private ListBox allBooksListBox;
        private Button borrowBookButton;
    }
}