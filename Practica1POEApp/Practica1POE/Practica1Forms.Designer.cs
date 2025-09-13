namespace Practica1POE
{
    partial class Practica1Forms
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
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            ejeXLabel = new Label();
            label3 = new Label();
            ejeYLabel = new Label();
            nombreClickLabel = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Location = new Point(56, 45);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(354, 184);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "MouseDown y MouseUp";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(ejeYLabel);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(ejeXLabel);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(527, 54);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(373, 180);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "MouseMove";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(nombreClickLabel);
            groupBox3.Location = new Point(308, 279);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(395, 204);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "MouseWheel";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(82, 60);
            label2.Name = "label2";
            label2.Size = new Size(54, 25);
            label2.TabIndex = 0;
            label2.Text = "Eje X:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(81, 69);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 75);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // ejeXLabel
            // 
            ejeXLabel.AutoSize = true;
            ejeXLabel.Location = new Point(242, 66);
            ejeXLabel.Name = "ejeXLabel";
            ejeXLabel.Size = new Size(59, 25);
            ejeXLabel.TabIndex = 1;
            ejeXLabel.Text = "label1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(88, 116);
            label3.Name = "label3";
            label3.Size = new Size(53, 25);
            label3.TabIndex = 2;
            label3.Text = "Eje Y:";
            // 
            // ejeYLabel
            // 
            ejeYLabel.AutoSize = true;
            ejeYLabel.Location = new Point(238, 117);
            ejeYLabel.Name = "ejeYLabel";
            ejeYLabel.Size = new Size(59, 25);
            ejeYLabel.TabIndex = 3;
            ejeYLabel.Text = "label4";
            // 
            // nombreClickLabel
            // 
            nombreClickLabel.AutoSize = true;
            nombreClickLabel.Location = new Point(104, 90);
            nombreClickLabel.Name = "nombreClickLabel";
            nombreClickLabel.Size = new Size(54, 25);
            nombreClickLabel.TabIndex = 0;
            nombreClickLabel.Text = "Nada";
            // 
            // Practica1Forms
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(957, 548);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Practica1Forms";
            Text = "Practica1Forms";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private PictureBox pictureBox1;
        private Label ejeYLabel;
        private Label label3;
        private Label ejeXLabel;
        private Label label2;
        private Label nombreClickLabel;
    }
}