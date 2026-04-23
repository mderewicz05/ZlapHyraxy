namespace ZlapHyraxy
{
    partial class SettingsForm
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
            numX = new NumericUpDown();
            numY = new NumericUpDown();
            numHyrax = new NumericUpDown();
            numCrocodile = new NumericUpDown();
            numTime = new NumericUpDown();
            lblX = new Label();
            lblY = new Label();
            lblHyraxy = new Label();
            lblRacoons = new Label();
            lblCroc = new Label();
            lblTime = new Label();
            numRaccoon = new NumericUpDown();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHyrax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCrocodile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRaccoon).BeginInit();
            SuspendLayout();
            // 
            // numX
            // 
            numX.Location = new Point(409, 206);
            numX.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numX.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numX.Name = "numX";
            numX.Size = new Size(360, 55);
            numX.TabIndex = 0;
            numX.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // numY
            // 
            numY.Location = new Point(409, 334);
            numY.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numY.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numY.Name = "numY";
            numY.Size = new Size(360, 55);
            numY.TabIndex = 1;
            numY.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // numHyrax
            // 
            numHyrax.Location = new Point(993, 179);
            numHyrax.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            numHyrax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHyrax.Name = "numHyrax";
            numHyrax.Size = new Size(360, 55);
            numHyrax.TabIndex = 2;
            numHyrax.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numCrocodile
            // 
            numCrocodile.Location = new Point(993, 513);
            numCrocodile.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numCrocodile.Name = "numCrocodile";
            numCrocodile.Size = new Size(360, 55);
            numCrocodile.TabIndex = 4;
            // 
            // numTime
            // 
            numTime.Location = new Point(409, 471);
            numTime.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numTime.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numTime.Name = "numTime";
            numTime.Size = new Size(360, 55);
            numTime.TabIndex = 5;
            numTime.Value = new decimal(new int[] { 37, 0, 0, 0 });
            // 
            // lblX
            // 
            lblX.AutoSize = true;
            lblX.Location = new Point(161, 206);
            lblX.Name = "lblX";
            lblX.Size = new Size(173, 48);
            lblX.TabIndex = 6;
            lblX.Text = "Wymiar X";
            // 
            // lblY
            // 
            lblY.AutoSize = true;
            lblY.Location = new Point(161, 341);
            lblY.Name = "lblY";
            lblY.Size = new Size(172, 48);
            lblY.TabIndex = 7;
            lblY.Text = "Wymiar Y";
            // 
            // lblHyraxy
            // 
            lblHyraxy.AutoSize = true;
            lblHyraxy.Location = new Point(1117, 117);
            lblHyraxy.Name = "lblHyraxy";
            lblHyraxy.Size = new Size(128, 48);
            lblHyraxy.TabIndex = 8;
            lblHyraxy.Text = "Hyraxy";
            // 
            // lblRacoons
            // 
            lblRacoons.AutoSize = true;
            lblRacoons.Location = new Point(1107, 288);
            lblRacoons.Name = "lblRacoons";
            lblRacoons.Size = new Size(113, 48);
            lblRacoons.TabIndex = 9;
            lblRacoons.Text = "Szopy";
            // 
            // lblCroc
            // 
            lblCroc.AutoSize = true;
            lblCroc.Location = new Point(1107, 453);
            lblCroc.Name = "lblCroc";
            lblCroc.Size = new Size(180, 48);
            lblCroc.TabIndex = 10;
            lblCroc.Text = "Krokodyle";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(161, 478);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(91, 48);
            lblTime.TabIndex = 11;
            lblTime.Text = "Czas";
            // 
            // numRaccoon
            // 
            numRaccoon.Location = new Point(993, 354);
            numRaccoon.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            numRaccoon.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numRaccoon.Name = "numRaccoon";
            numRaccoon.Size = new Size(360, 55);
            numRaccoon.TabIndex = 3;
            numRaccoon.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // btnSave
            // 
            btnSave.Location = new Point(1062, 658);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(225, 69);
            btnSave.TabIndex = 12;
            btnSave.Text = "ZAPISZ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1511, 910);
            Controls.Add(btnSave);
            Controls.Add(lblTime);
            Controls.Add(lblCroc);
            Controls.Add(lblRacoons);
            Controls.Add(lblHyraxy);
            Controls.Add(lblY);
            Controls.Add(lblX);
            Controls.Add(numTime);
            Controls.Add(numCrocodile);
            Controls.Add(numRaccoon);
            Controls.Add(numHyrax);
            Controls.Add(numY);
            Controls.Add(numX);
            Name = "SettingsForm";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)numX).EndInit();
            ((System.ComponentModel.ISupportInitialize)numY).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHyrax).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCrocodile).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRaccoon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numX;
        private NumericUpDown numY;
        private NumericUpDown numHyrax;
        private NumericUpDown numCrocodile;
        private NumericUpDown numTime;
        private Label lblX;
        private Label lblY;
        private Label lblHyraxy;
        private Label lblRacoons;
        private Label lblCroc;
        private Label lblTime;
        private NumericUpDown numRaccoon;
        private Button btnSave;
    }
}