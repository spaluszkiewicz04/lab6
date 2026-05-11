using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace lab6
{
    public partial class Game : Form
    {
        private Button[,] gridButtons;
        private int score = 0;
        private int timeRemaining;
        private int hyraxesCaught = 0;
        private int targetHyraxes = 10;
        private Random rnd = new Random();

        public Game()
        {
            InitializeComponent();
            timeRemaining = Config.TimeSeconds;
            lblTime.Text = $"{timeRemaining} s";
            lblScore.Text = $"0/{targetHyraxes}";
            GenerateBoard();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            timerGame.Start();
            timerWave.Start();
        }

        private void GenerateBoard()
        {
            int btnSize = 66;
            gridButtons = new Button[Config.BoardX, Config.BoardY];

            int offsetX = 20;
            int offsetY = 90;

            for (int x = 0; x < Config.BoardX; x++)
            {
                for (int y = 0; y < Config.BoardY; y++)
                {
                    Button btn = new Button
                    {
                        Width = btnSize,
                        Height = btnSize,
                        Location = new Point(offsetX + (x * btnSize), offsetY + (y * btnSize)),
                        Tag = "Empty",
                        Font = new Font("Arial", 8, FontStyle.Bold),
                        BackColor = Color.LightGray,
                        BackgroundImageLayout = ImageLayout.Stretch
                    };
                    btn.Click += GridButton_Click;
                    ResetButtonAppearance(btn);

                    gridButtons[x, y] = btn;
                    this.Controls.Add(btn);
                }
            }

            this.ClientSize = new Size(offsetX * 2 + (Config.BoardX * btnSize), offsetY + 20 + (Config.BoardY * btnSize));
        }

        private void ResetButtonAppearance(Button btn)
        {
            btn.BackgroundImage = Image.FromFile(@"Assets\bin.png");
            btn.Text = "";
            btn.Tag = "Empty";
        }

        private void timerGame_Tick(object sender, EventArgs e)
        {
            timeRemaining--;
            lblTime.Text = $"{timeRemaining} s";

            if (timeRemaining <= 0)
            {
                EndGame(false, "Czas minął! Wstyd.");
            }
        }

        private void timerWave_Tick(object sender, EventArgs e)
        {
            foreach (var btn in gridButtons) ResetButtonAppearance(btn);

            List<Button> availableButtons = gridButtons.Cast<Button>().ToList();

            PlaceAnimals(availableButtons, Config.HyraxCount, "Hyrax");
            PlaceAnimals(availableButtons, Config.RaccoonCount, "Raccoon");
            PlaceAnimals(availableButtons, Config.CrocCount, "Croc");

            timerHide.Start();
        }

        private void PlaceAnimals(List<Button> availableButtons, int count, string tag)
        {
            for (int i = 0; i < count; i++)
            {
                if (availableButtons.Count == 0) break;
                int index = rnd.Next(availableButtons.Count);
                Button btn = availableButtons[index];

                btn.Tag = tag;

                if (tag == "Hyrax") btn.BackgroundImage = Image.FromFile(@"Assets\hyrax.jpg");
                else if (tag == "Raccoon") btn.BackgroundImage = Image.FromFile(@"Assets\racoon.png");
                else if (tag == "Croc") btn.BackgroundImage = Image.FromFile(@"Assets\croc.jpg");

                availableButtons.RemoveAt(index);
            }
        }

        private void timerHide_Tick(object sender, EventArgs e)
        {
            timerHide.Stop();
            foreach (var btn in gridButtons)
            {
                ResetButtonAppearance(btn);
            }
        }

        private void GridButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null || btn.Tag.ToString() == "Empty" || btn.Tag.ToString() == "Caught") return;

            string animal = btn.Tag.ToString();
            btn.Tag = "Caught";
            btn.Text = "ZŁAPANY";
            btn.BackgroundImage = null;

            if (animal == "Hyrax")
            {
                score++;
                hyraxesCaught++;
                if (hyraxesCaught >= targetHyraxes)
                {
                    EndGame(true, "Ez win");
                }
            }
            else if (animal == "Raccoon")
            {
                score--;
            }
            else if (animal == "Croc")
            {
                EndGame(false, "Zjadł Cię krokodyl! Wstyd.");
                return;
            }

            lblScore.Text = $"{score}/{targetHyraxes}";
        }

        private void EndGame(bool won, string message)
        {
            timerGame.Stop();
            timerWave.Stop();
            timerHide.Stop();

            foreach (var btn in gridButtons) btn.Enabled = false;

            string result = won ? "WYGRANA" : "PORAŻKA";
            Config.Scoreboard.Add($"[{result}] Czas: {Config.TimeSeconds - timeRemaining}s, Punkty: {score}");

            MessageBox.Show(message, "Koniec Gry", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}