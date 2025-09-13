namespace MouseEventUI.Forms
{
    partial class MouseEventsForm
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
            testingButton = new Button();
            messageLabel = new Label();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(246, 46);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(301, 25);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Evento Mouse Hover y Mouse leave ";
            // 
            // testingButton
            // 
            testingButton.Location = new Point(339, 166);
            testingButton.Name = "testingButton";
            testingButton.Size = new Size(112, 34);
            testingButton.TabIndex = 1;
            testingButton.Text = "Eventos";
            testingButton.UseVisualStyleBackColor = true;
            testingButton.MouseLeave += testingButton_MouseLeave;
            testingButton.MouseHover += testingButton_MouseHover;
            // 
            // messageLabel
            // 
            messageLabel.AutoSize = true;
            messageLabel.Location = new Point(114, 330);
            messageLabel.Name = "messageLabel";
            messageLabel.Size = new Size(59, 25);
            messageLabel.TabIndex = 2;
            messageLabel.Text = "label1";
            // 
            // MouseEventsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(messageLabel);
            Controls.Add(testingButton);
            Controls.Add(titleLabel);
            Name = "MouseEventsForm";
            Text = "MouseEventsForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Button testingButton;
        private Label messageLabel;
    }
}