namespace WordsCounterUI.Forms
{
    partial class WordsCounterForm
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
            wordsCounterTextBox = new TextBox();
            resultLabel = new Label();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(308, 45);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(184, 25);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Contador de palabras";
            // 
            // wordsCounterTextBox
            // 
            wordsCounterTextBox.BorderStyle = BorderStyle.FixedSingle;
            wordsCounterTextBox.Location = new Point(62, 95);
            wordsCounterTextBox.Multiline = true;
            wordsCounterTextBox.Name = "wordsCounterTextBox";
            wordsCounterTextBox.Size = new Size(683, 214);
            wordsCounterTextBox.TabIndex = 1;
            wordsCounterTextBox.KeyDown += wordsCounterTextBox_KeyDown;
            wordsCounterTextBox.KeyUp += wordsCounterTextBox_KeyUp;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(124, 374);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(0, 25);
            resultLabel.TabIndex = 2;
            // 
            // WordsCounterForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(resultLabel);
            Controls.Add(wordsCounterTextBox);
            Controls.Add(titleLabel);
            Name = "WordsCounterForm";
            Text = "WordsCounterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private TextBox wordsCounterTextBox;
        private Label resultLabel;
    }
}