namespace lab6
{
    partial class Game
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTime = new Label();
            lblScore = new Label();
            timerGame = new System.Windows.Forms.Timer(components);
            timerWave = new System.Windows.Forms.Timer(components);
            timerHide = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblTime.Location = new Point(20, 19);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(27, 29);
            lblTime.TabIndex = 1;
            lblTime.Text = "";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            lblScore.Location = new Point(20, 48);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(27, 29);
            lblScore.TabIndex = 0;
            lblScore.Text = "";
            // 
            // timerGame
            // 
            timerGame.Interval = 1000;
            timerGame.Tick += timerGame_Tick;
            // 
            // timerWave
            // 
            timerWave.Interval = 3000;
            timerWave.Tick += timerWave_Tick;
            // 
            // timerHide
            // 
            timerHide.Interval = 1000;
            timerHide.Tick += timerHide_Tick;
            // 
            // Game
            // 
            ClientSize = new Size(808, 464);
            Controls.Add(lblScore);
            Controls.Add(lblTime);
            Name = "Game";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Złap Hyraxy";
            Load += GameForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Timer timerGame;
        private System.Windows.Forms.Timer timerWave;
        private System.Windows.Forms.Timer timerHide;
    }
}