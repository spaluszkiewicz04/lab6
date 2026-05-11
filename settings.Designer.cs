namespace lab6
{
    partial class Settings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            numX = new NumericUpDown();
            numY = new NumericUpDown();
            numHyrax = new NumericUpDown();
            numRaccoon = new NumericUpDown();
            numCroc = new NumericUpDown();
            numTime = new NumericUpDown();
            btnSave = new Button();
            lblX = new Label();
            lblY = new Label();
            lblHyrax = new Label();
            lblRaccoon = new Label();
            lblCroc = new Label();
            lblTime = new Label();
            ((System.ComponentModel.ISupportInitialize)numX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHyrax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRaccoon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCroc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTime).BeginInit();
            SuspendLayout();
            // 
            // numX
            // 
            numX.Location = new Point(223, 15);
            numX.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numX.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numX.Name = "numX";
            numX.Size = new Size(120, 27);
            numX.TabIndex = 1;
            numX.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // numY
            // 
            numY.Location = new Point(223, 48);
            numY.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numY.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numY.Name = "numY";
            numY.Size = new Size(120, 27);
            numY.TabIndex = 3;
            numY.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // numHyrax
            // 
            numHyrax.Location = new Point(223, 81);
            numHyrax.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            numHyrax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numHyrax.Name = "numHyrax";
            numHyrax.Size = new Size(120, 27);
            numHyrax.TabIndex = 5;
            numHyrax.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numRaccoon
            // 
            numRaccoon.Location = new Point(223, 114);
            numRaccoon.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            numRaccoon.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numRaccoon.Name = "numRaccoon";
            numRaccoon.Size = new Size(120, 27);
            numRaccoon.TabIndex = 7;
            numRaccoon.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // numCroc
            // 
            numCroc.Location = new Point(223, 147);
            numCroc.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numCroc.Name = "numCroc";
            numCroc.Size = new Size(120, 27);
            numCroc.TabIndex = 9;
            // 
            // numTime
            // 
            numTime.Location = new Point(223, 180);
            numTime.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numTime.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numTime.Name = "numTime";
            numTime.Size = new Size(120, 27);
            numTime.TabIndex = 11;
            numTime.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnSave
            // 
            btnSave.Location = new Point(117, 232);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 40);
            btnSave.TabIndex = 12;
            btnSave.Text = "ZAPISZ";
            btnSave.Click += btnSave_Click;
            // 
            // lblX
            // 
            lblX.Location = new Point(12, 17);
            lblX.Name = "lblX";
            lblX.Size = new Size(205, 23);
            lblX.TabIndex = 0;
            lblX.Text = "Szerokość planszy (X):";
            // 
            // lblY
            // 
            lblY.Location = new Point(12, 52);
            lblY.Name = "lblY";
            lblY.Size = new Size(157, 23);
            lblY.TabIndex = 2;
            lblY.Text = "Wysokość planszy (Y):";
            // 
            // lblHyrax
            // 
            lblHyrax.Location = new Point(12, 85);
            lblHyrax.Name = "lblHyrax";
            lblHyrax.Size = new Size(135, 23);
            lblHyrax.TabIndex = 4;
            lblHyrax.Text = "Liczba hyraxów:";
            // 
            // lblRaccoon
            // 
            lblRaccoon.Location = new Point(12, 118);
            lblRaccoon.Name = "lblRaccoon";
            lblRaccoon.Size = new Size(135, 23);
            lblRaccoon.TabIndex = 6;
            lblRaccoon.Text = "Liczba szopów:";
            // 
            // lblCroc
            // 
            lblCroc.Location = new Point(12, 151);
            lblCroc.Name = "lblCroc";
            lblCroc.Size = new Size(135, 23);
            lblCroc.TabIndex = 8;
            lblCroc.Text = "Liczba krokodyli:";
            // 
            // lblTime
            // 
            lblTime.Location = new Point(12, 184);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(100, 23);
            lblTime.TabIndex = 10;
            lblTime.Text = "Czas gry (s):";
            // 
            // Settings
            // 
            ClientSize = new Size(360, 284);
            Controls.Add(lblX);
            Controls.Add(numX);
            Controls.Add(lblY);
            Controls.Add(numY);
            Controls.Add(lblHyrax);
            Controls.Add(numHyrax);
            Controls.Add(lblRaccoon);
            Controls.Add(numRaccoon);
            Controls.Add(lblCroc);
            Controls.Add(numCroc);
            Controls.Add(lblTime);
            Controls.Add(numTime);
            Controls.Add(btnSave);
            Name = "Settings";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ustawienia";
            ((System.ComponentModel.ISupportInitialize)numX).EndInit();
            ((System.ComponentModel.ISupportInitialize)numY).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHyrax).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRaccoon).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCroc).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTime).EndInit();
            ResumeLayout(false);
        }

        private System.Windows.Forms.NumericUpDown numX;
        private System.Windows.Forms.NumericUpDown numY;
        private System.Windows.Forms.NumericUpDown numHyrax;
        private System.Windows.Forms.NumericUpDown numRaccoon;
        private System.Windows.Forms.NumericUpDown numCroc;
        private System.Windows.Forms.NumericUpDown numTime;
        private System.Windows.Forms.Button btnSave;
        private Label lblX;
        private Label lblY;
        private Label lblHyrax;
        private Label lblRaccoon;
        private Label lblCroc;
        private Label lblTime;
    }
}