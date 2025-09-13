namespace Parctica2.Polimorfismo
{
    partial class PolimorfismoForm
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
            encenderButton = new Button();
            SuspendLayout();
            // 
            // encenderButton
            // 
            encenderButton.Location = new Point(133, 87);
            encenderButton.Name = "encenderButton";
            encenderButton.Size = new Size(512, 206);
            encenderButton.TabIndex = 0;
            encenderButton.Text = "Encender";
            encenderButton.UseVisualStyleBackColor = true;
            encenderButton.Click += encenderButton_Click;
            // 
            // PolimorfismoForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(encenderButton);
            Name = "PolimorfismoForm";
            Text = "PolimorfismoForm";
            ResumeLayout(false);
        }

        #endregion

        private Button encenderButton;
    }
}