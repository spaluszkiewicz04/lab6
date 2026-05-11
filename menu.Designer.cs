namespace lab6
{
    partial class Menu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnStart = new Button();
            btnSettings = new Button();
            btnExit = new Button();
            lblTitle = new Label();
            btnScores = new Button();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 79);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(372, 66);
            btnStart.TabIndex = 3;
            btnStart.Text = "START";
            btnStart.Click += btnStart_Click;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(138, 160);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(120, 40);
            btnSettings.TabIndex = 2;
            btnSettings.Text = "USTAWIENIA";
            btnSettings.Click += btnSettings_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(264, 160);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(120, 40);
            btnExit.TabIndex = 0;
            btnExit.Text = "KONIEC";
            btnExit.Click += btnExit_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            lblTitle.Location = new Point(78, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(306, 46);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "ZŁAP HYRAXY";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Click += lblTitle_Click;
            // 
            // btnScores
            // 
            btnScores.Location = new Point(12, 160);
            btnScores.Name = "btnScores";
            btnScores.Size = new Size(120, 40);
            btnScores.TabIndex = 1;
            btnScores.Text = "WYNIKI";
            btnScores.Click += btnScores_Click;
            // 
            // Menu
            // 
            ClientSize = new Size(398, 212);
            Controls.Add(btnExit);
            Controls.Add(btnScores);
            Controls.Add(btnSettings);
            Controls.Add(btnStart);
            Controls.Add(lblTitle);
            Name = "Menu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu Główne";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnScores;
        private System.Windows.Forms.Label lblTitle;
    }
}