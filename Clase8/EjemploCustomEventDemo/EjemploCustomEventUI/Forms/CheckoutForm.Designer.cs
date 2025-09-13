namespace EjemploCustomEventUI
{
    partial class CheckoutForm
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
            addressPanel = new Panel();
            countryTextBox = new TextBox();
            countryLabel = new Label();
            cityTextBox = new TextBox();
            cityLabel = new Label();
            addressTextBox = new TextBox();
            addressLabel = new Label();
            emailTextBox = new TextBox();
            emailLabel = new Label();
            nameTextBox = new TextBox();
            nameLabel = new Label();
            billingAddressLabel = new Label();
            paymentPanel = new Panel();
            cvcTextBox = new TextBox();
            cvcLabel = new Label();
            expirationYearComboBox = new ComboBox();
            expirationYearLabel = new Label();
            expirationMonthComboBox = new ComboBox();
            expirationMonthLabel = new Label();
            numberCreditCardTextBox = new TextBox();
            numberCreditCardLabel = new Label();
            nameOnCardTextBox = new TextBox();
            nameOnCardLabel = new Label();
            paymentLabel = new Label();
            footerPanel = new Panel();
            submitButton = new Button();
            addressPanel.SuspendLayout();
            paymentPanel.SuspendLayout();
            footerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // addressPanel
            // 
            addressPanel.BackColor = SystemColors.HotTrack;
            addressPanel.Controls.Add(countryTextBox);
            addressPanel.Controls.Add(countryLabel);
            addressPanel.Controls.Add(cityTextBox);
            addressPanel.Controls.Add(cityLabel);
            addressPanel.Controls.Add(addressTextBox);
            addressPanel.Controls.Add(addressLabel);
            addressPanel.Controls.Add(emailTextBox);
            addressPanel.Controls.Add(emailLabel);
            addressPanel.Controls.Add(nameTextBox);
            addressPanel.Controls.Add(nameLabel);
            addressPanel.Controls.Add(billingAddressLabel);
            addressPanel.Location = new Point(0, 0);
            addressPanel.Name = "addressPanel";
            addressPanel.Size = new Size(449, 610);
            addressPanel.TabIndex = 0;
            // 
            // countryTextBox
            // 
            countryTextBox.BorderStyle = BorderStyle.FixedSingle;
            countryTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            countryTextBox.Location = new Point(53, 529);
            countryTextBox.Name = "countryTextBox";
            countryTextBox.Size = new Size(363, 34);
            countryTextBox.TabIndex = 10;
            // 
            // countryLabel
            // 
            countryLabel.AutoSize = true;
            countryLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            countryLabel.ForeColor = SystemColors.HighlightText;
            countryLabel.Location = new Point(45, 495);
            countryLabel.Name = "countryLabel";
            countryLabel.Size = new Size(56, 31);
            countryLabel.TabIndex = 9;
            countryLabel.Text = "País";
            // 
            // cityTextBox
            // 
            cityTextBox.BorderStyle = BorderStyle.FixedSingle;
            cityTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cityTextBox.Location = new Point(53, 440);
            cityTextBox.Name = "cityTextBox";
            cityTextBox.Size = new Size(363, 34);
            cityTextBox.TabIndex = 8;
            // 
            // cityLabel
            // 
            cityLabel.AutoSize = true;
            cityLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cityLabel.ForeColor = SystemColors.HighlightText;
            cityLabel.Location = new Point(45, 406);
            cityLabel.Name = "cityLabel";
            cityLabel.Size = new Size(89, 31);
            cityLabel.TabIndex = 7;
            cityLabel.Text = "Ciudad";
            // 
            // addressTextBox
            // 
            addressTextBox.BorderStyle = BorderStyle.FixedSingle;
            addressTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addressTextBox.Location = new Point(53, 342);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.Size = new Size(363, 34);
            addressTextBox.TabIndex = 6;
            // 
            // addressLabel
            // 
            addressLabel.AutoSize = true;
            addressLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addressLabel.ForeColor = SystemColors.HighlightText;
            addressLabel.Location = new Point(45, 308);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new Size(116, 31);
            addressLabel.TabIndex = 5;
            addressLabel.Text = "Dirección";
            // 
            // emailTextBox
            // 
            emailTextBox.BorderStyle = BorderStyle.FixedSingle;
            emailTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            emailTextBox.Location = new Point(53, 241);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(363, 34);
            emailTextBox.TabIndex = 4;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            emailLabel.ForeColor = SystemColors.HighlightText;
            emailLabel.Location = new Point(45, 207);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(73, 31);
            emailLabel.TabIndex = 3;
            emailLabel.Text = "Email";
            // 
            // nameTextBox
            // 
            nameTextBox.BorderStyle = BorderStyle.FixedSingle;
            nameTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nameTextBox.Location = new Point(53, 132);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(363, 34);
            nameTextBox.TabIndex = 2;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nameLabel.ForeColor = SystemColors.HighlightText;
            nameLabel.Location = new Point(45, 93);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(102, 31);
            nameLabel.TabIndex = 1;
            nameLabel.Text = "Nombre";
            // 
            // billingAddressLabel
            // 
            billingAddressLabel.AutoSize = true;
            billingAddressLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            billingAddressLabel.ForeColor = SystemColors.HighlightText;
            billingAddressLabel.Location = new Point(74, 33);
            billingAddressLabel.Name = "billingAddressLabel";
            billingAddressLabel.Size = new Size(252, 38);
            billingAddressLabel.TabIndex = 0;
            billingAddressLabel.Text = "Datos Facturación";
            // 
            // paymentPanel
            // 
            paymentPanel.BackColor = SystemColors.Control;
            paymentPanel.Controls.Add(cvcTextBox);
            paymentPanel.Controls.Add(cvcLabel);
            paymentPanel.Controls.Add(expirationYearComboBox);
            paymentPanel.Controls.Add(expirationYearLabel);
            paymentPanel.Controls.Add(expirationMonthComboBox);
            paymentPanel.Controls.Add(expirationMonthLabel);
            paymentPanel.Controls.Add(numberCreditCardTextBox);
            paymentPanel.Controls.Add(numberCreditCardLabel);
            paymentPanel.Controls.Add(nameOnCardTextBox);
            paymentPanel.Controls.Add(nameOnCardLabel);
            paymentPanel.Controls.Add(paymentLabel);
            paymentPanel.Location = new Point(448, 0);
            paymentPanel.Name = "paymentPanel";
            paymentPanel.Size = new Size(476, 607);
            paymentPanel.TabIndex = 1;
            // 
            // cvcTextBox
            // 
            cvcTextBox.BorderStyle = BorderStyle.FixedSingle;
            cvcTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cvcTextBox.Location = new Point(78, 529);
            cvcTextBox.Name = "cvcTextBox";
            cvcTextBox.Size = new Size(363, 34);
            cvcTextBox.TabIndex = 17;
            // 
            // cvcLabel
            // 
            cvcLabel.AutoSize = true;
            cvcLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cvcLabel.ForeColor = SystemColors.ControlText;
            cvcLabel.Location = new Point(74, 495);
            cvcLabel.Name = "cvcLabel";
            cvcLabel.Size = new Size(57, 31);
            cvcLabel.TabIndex = 18;
            cvcLabel.Text = "CVC";
            // 
            // expirationYearComboBox
            // 
            expirationYearComboBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            expirationYearComboBox.FormattingEnabled = true;
            expirationYearComboBox.Location = new Point(76, 440);
            expirationYearComboBox.Name = "expirationYearComboBox";
            expirationYearComboBox.Size = new Size(361, 36);
            expirationYearComboBox.TabIndex = 16;
            // 
            // expirationYearLabel
            // 
            expirationYearLabel.AutoSize = true;
            expirationYearLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            expirationYearLabel.ForeColor = SystemColors.ControlText;
            expirationYearLabel.Location = new Point(74, 406);
            expirationYearLabel.Name = "expirationYearLabel";
            expirationYearLabel.Size = new Size(199, 31);
            expirationYearLabel.TabIndex = 15;
            expirationYearLabel.Text = "Año Vencimiento";
            // 
            // expirationMonthComboBox
            // 
            expirationMonthComboBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            expirationMonthComboBox.FormattingEnabled = true;
            expirationMonthComboBox.Location = new Point(78, 343);
            expirationMonthComboBox.Name = "expirationMonthComboBox";
            expirationMonthComboBox.Size = new Size(361, 36);
            expirationMonthComboBox.TabIndex = 14;
            // 
            // expirationMonthLabel
            // 
            expirationMonthLabel.AutoSize = true;
            expirationMonthLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            expirationMonthLabel.ForeColor = SystemColors.ControlText;
            expirationMonthLabel.Location = new Point(67, 303);
            expirationMonthLabel.Name = "expirationMonthLabel";
            expirationMonthLabel.Size = new Size(199, 31);
            expirationMonthLabel.TabIndex = 13;
            expirationMonthLabel.Text = "Mes Vencimiento";
            // 
            // numberCreditCardTextBox
            // 
            numberCreditCardTextBox.BorderStyle = BorderStyle.FixedSingle;
            numberCreditCardTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numberCreditCardTextBox.Location = new Point(76, 241);
            numberCreditCardTextBox.Name = "numberCreditCardTextBox";
            numberCreditCardTextBox.Size = new Size(363, 34);
            numberCreditCardTextBox.TabIndex = 10;
            // 
            // numberCreditCardLabel
            // 
            numberCreditCardLabel.AutoSize = true;
            numberCreditCardLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numberCreditCardLabel.ForeColor = SystemColors.ControlText;
            numberCreditCardLabel.Location = new Point(67, 202);
            numberCreditCardLabel.Name = "numberCreditCardLabel";
            numberCreditCardLabel.Size = new Size(297, 31);
            numberCreditCardLabel.TabIndex = 11;
            numberCreditCardLabel.Text = "Número Tarjeta de Crédito";
            // 
            // nameOnCardTextBox
            // 
            nameOnCardTextBox.BorderStyle = BorderStyle.FixedSingle;
            nameOnCardTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nameOnCardTextBox.Location = new Point(76, 132);
            nameOnCardTextBox.Name = "nameOnCardTextBox";
            nameOnCardTextBox.Size = new Size(363, 34);
            nameOnCardTextBox.TabIndex = 9;
            // 
            // nameOnCardLabel
            // 
            nameOnCardLabel.AutoSize = true;
            nameOnCardLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nameOnCardLabel.ForeColor = SystemColors.ControlText;
            nameOnCardLabel.Location = new Point(67, 93);
            nameOnCardLabel.Name = "nameOnCardLabel";
            nameOnCardLabel.Size = new Size(237, 31);
            nameOnCardLabel.TabIndex = 9;
            nameOnCardLabel.Text = "Nombre en la Tarjeta";
            // 
            // paymentLabel
            // 
            paymentLabel.AutoSize = true;
            paymentLabel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            paymentLabel.Location = new Point(107, 33);
            paymentLabel.Name = "paymentLabel";
            paymentLabel.Size = new Size(230, 38);
            paymentLabel.TabIndex = 0;
            paymentLabel.Text = "Datos de Tarjeta";
            // 
            // footerPanel
            // 
            footerPanel.BackColor = Color.Black;
            footerPanel.Controls.Add(submitButton);
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Location = new Point(0, 594);
            footerPanel.Name = "footerPanel";
            footerPanel.Size = new Size(924, 139);
            footerPanel.TabIndex = 2;
            // 
            // submitButton
            // 
            submitButton.BackColor = Color.White;
            submitButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            submitButton.Location = new Point(319, 42);
            submitButton.Name = "submitButton";
            submitButton.Size = new Size(260, 54);
            submitButton.TabIndex = 0;
            submitButton.Text = "Procesar Compra";
            submitButton.UseVisualStyleBackColor = false;
            submitButton.Click += submitButton_Click;
            // 
            // CheckoutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 733);
            Controls.Add(footerPanel);
            Controls.Add(paymentPanel);
            Controls.Add(addressPanel);
            Name = "CheckoutForm";
            Text = "CheckoutForm";
            addressPanel.ResumeLayout(false);
            addressPanel.PerformLayout();
            paymentPanel.ResumeLayout(false);
            paymentPanel.PerformLayout();
            footerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel addressPanel;
        private Panel paymentPanel;
        private Label billingAddressLabel;
        private Label nameLabel;
        private TextBox nameTextBox;
        private TextBox emailTextBox;
        private Label emailLabel;
        private TextBox addressTextBox;
        private Label addressLabel;
        private TextBox cityTextBox;
        private Label cityLabel;
        private Label paymentLabel;
        private Label nameOnCardLabel;
        private TextBox nameOnCardTextBox;
        private TextBox numberCreditCardTextBox;
        private Label numberCreditCardLabel;
        private Label expirationMonthLabel;
        private ComboBox expirationMonthComboBox;
        private ComboBox expirationYearComboBox;
        private Label expirationYearLabel;
        private TextBox cvcTextBox;
        private Label cvcLabel;
        private TextBox countryTextBox;
        private Label countryLabel;
        private Panel footerPanel;
        private Button submitButton;
    }
}