namespace ZlapHyraxy
{
    partial class Form1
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
            btnStart = new Button();
            btnSettings = new Button();
            btnExit = new Button();
            textBox1 = new TextBox();
            lblHighscores = new Label();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(83, 384);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(245, 69);
            btnStart.TabIndex = 0;
            btnStart.Text = "START";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(83, 496);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(245, 69);
            btnSettings.TabIndex = 1;
            btnSettings.Text = "USTAWIENIA";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(83, 601);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(245, 69);
            btnExit.TabIndex = 2;
            btnExit.Text = "KONIEC";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(48, 230);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(300, 55);
            textBox1.TabIndex = 3;
            textBox1.Text = "ZŁAP HYRAXY";
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // lblHighscores
            // 
            lblHighscores.AutoSize = true;
            lblHighscores.Location = new Point(141, 732);
            lblHighscores.Name = "lblHighscores";
            lblHighscores.Size = new Size(135, 48);
            lblHighscores.TabIndex = 4;
            lblHighscores.Text = "Wyniki:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 994);
            Controls.Add(lblHighscores);
            Controls.Add(textBox1);
            Controls.Add(btnExit);
            Controls.Add(btnSettings);
            Controls.Add(btnStart);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private Button btnSettings;
        private Button btnExit;
        private TextBox textBox1;
        private Label lblHighscores;
    }
}
