namespace Parctica2.Encasulamiento
{
    partial class EncasulamientoForm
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
            label1 = new Label();
            ingresoTextBox = new TextBox();
            depositarButton = new Button();
            retirarButton = new Button();
            saldoButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(243, 23);
            label1.Name = "label1";
            label1.Size = new Size(312, 25);
            label1.TabIndex = 0;
            label1.Text = "Ingrese el monto a depositar o retirar:";
            // 
            // ingresoTextBox
            // 
            ingresoTextBox.Location = new Point(259, 111);
            ingresoTextBox.Name = "ingresoTextBox";
            ingresoTextBox.Size = new Size(262, 31);
            ingresoTextBox.TabIndex = 1;
            // 
            // depositarButton
            // 
            depositarButton.Location = new Point(91, 266);
            depositarButton.Name = "depositarButton";
            depositarButton.Size = new Size(112, 34);
            depositarButton.TabIndex = 2;
            depositarButton.Text = "Despositar";
            depositarButton.UseVisualStyleBackColor = true;
            depositarButton.Click += depositarButton_Click;
            // 
            // retirarButton
            // 
            retirarButton.Location = new Point(340, 266);
            retirarButton.Name = "retirarButton";
            retirarButton.Size = new Size(112, 34);
            retirarButton.TabIndex = 3;
            retirarButton.Text = "Retirar";
            retirarButton.UseVisualStyleBackColor = true;
            retirarButton.Click += retirarButton_Click;
            // 
            // saldoButton
            // 
            saldoButton.Location = new Point(570, 266);
            saldoButton.Name = "saldoButton";
            saldoButton.Size = new Size(112, 34);
            saldoButton.TabIndex = 4;
            saldoButton.Text = "Saldo";
            saldoButton.UseVisualStyleBackColor = true;
            saldoButton.Click += saldoButton_Click;
            // 
            // EncasulamientoForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(saldoButton);
            Controls.Add(retirarButton);
            Controls.Add(depositarButton);
            Controls.Add(ingresoTextBox);
            Controls.Add(label1);
            Name = "EncasulamientoForm";
            Text = "EncasulamientoForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox ingresoTextBox;
        private Button depositarButton;
        private Button retirarButton;
        private Button saldoButton;
    }
}