using System;
using System.Windows.Forms;

namespace lab6
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            Game gameForm = new Game();
            this.Hide();
            gameForm.ShowDialog();
            this.Show();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Settings settingsForm = new Settings();
            settingsForm.ShowDialog();
        }

        private void btnScores_Click(object sender, EventArgs e)
        {
            if (Config.Scoreboard.Count == 0)
            {
                MessageBox.Show("Nic tu nie ma", "Tabela wyników");
                return;
            }
            string scores = string.Join("\n", Config.Scoreboard);
            MessageBox.Show(scores, "Tabela wyników");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}