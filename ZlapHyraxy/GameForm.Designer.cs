namespace ZlapHyraxy
{
    partial class GameForm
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
            lblTime = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            spawnTimer = new System.Windows.Forms.Timer(components);
            hideTimer = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(54, 668);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(113, 48);
            lblTime.TabIndex = 0;
            lblTime.Text = "CZAS:";
            // 
            // gameTimer
            // 
            gameTimer.Interval = 1000;
            // 
            // spawnTimer
            // 
            spawnTimer.Interval = 3000;
            // 
            // hideTimer
            // 
            hideTimer.Interval = 1000;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1347, 806);
            Controls.Add(lblTime);
            Name = "GameForm";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTime;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Timer spawnTimer;
        private System.Windows.Forms.Timer hideTimer;
    }
}