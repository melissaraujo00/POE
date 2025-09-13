namespace BankAccountUI
{
    partial class MainForm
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
            balanceGroupBox = new GroupBox();
            getBalanceButton = new Button();
            depositGroupBox = new GroupBox();
            depositTextBox = new TextBox();
            saveDespositButton = new Button();
            balanceGroupBox.SuspendLayout();
            depositGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titleLabel.Location = new Point(214, 107);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(465, 45);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Administracion cuenta Bancaria";
            // 
            // balanceGroupBox
            // 
            balanceGroupBox.Controls.Add(getBalanceButton);
            balanceGroupBox.Location = new Point(58, 215);
            balanceGroupBox.Name = "balanceGroupBox";
            balanceGroupBox.Size = new Size(300, 150);
            balanceGroupBox.TabIndex = 1;
            balanceGroupBox.TabStop = false;
            balanceGroupBox.Text = "Ver Saldo";
            // 
            // getBalanceButton
            // 
            getBalanceButton.Location = new Point(92, 74);
            getBalanceButton.Name = "getBalanceButton";
            getBalanceButton.Size = new Size(112, 34);
            getBalanceButton.TabIndex = 0;
            getBalanceButton.Text = "Ver Saldo";
            getBalanceButton.UseVisualStyleBackColor = true;
            getBalanceButton.Click += getBalanceButton_Click;
            // 
            // depositGroupBox
            // 
            depositGroupBox.Controls.Add(depositTextBox);
            depositGroupBox.Controls.Add(saveDespositButton);
            depositGroupBox.Location = new Point(392, 215);
            depositGroupBox.Name = "depositGroupBox";
            depositGroupBox.Size = new Size(378, 180);
            depositGroupBox.TabIndex = 2;
            depositGroupBox.TabStop = false;
            depositGroupBox.Text = "Depositos";
            // 
            // depositTextBox
            // 
            depositTextBox.Location = new Point(120, 49);
            depositTextBox.Name = "depositTextBox";
            depositTextBox.Size = new Size(150, 31);
            depositTextBox.TabIndex = 1;
            // 
            // saveDespositButton
            // 
            saveDespositButton.Location = new Point(83, 116);
            saveDespositButton.Name = "saveDespositButton";
            saveDespositButton.Size = new Size(213, 34);
            saveDespositButton.TabIndex = 0;
            saveDespositButton.Text = "Hacer Desposito";
            saveDespositButton.UseVisualStyleBackColor = true;
            saveDespositButton.Click += saveDespositButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(912, 697);
            Controls.Add(depositGroupBox);
            Controls.Add(balanceGroupBox);
            Controls.Add(titleLabel);
            Name = "MainForm";
            Text = "Form1";
            balanceGroupBox.ResumeLayout(false);
            depositGroupBox.ResumeLayout(false);
            depositGroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private GroupBox balanceGroupBox;
        private Button getBalanceButton;
        private GroupBox depositGroupBox;
        private Button saveDespositButton;
        private TextBox depositTextBox;
    }
}
