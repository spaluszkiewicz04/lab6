using System;
using System.Windows.Forms;

namespace lab6
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            numX.Value = Config.BoardX;
            numY.Value = Config.BoardY;
            numHyrax.Value = Config.HyraxCount;
            numRaccoon.Value = Config.RaccoonCount;
            numCroc.Value = Config.CrocCount;
            numTime.Value = Config.TimeSeconds;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Config.BoardX = (int)numX.Value;
            Config.BoardY = (int)numY.Value;
            Config.HyraxCount = (int)numHyrax.Value;
            Config.RaccoonCount = (int)numRaccoon.Value;
            Config.CrocCount = (int)numCroc.Value;
            Config.TimeSeconds = (int)numTime.Value;

            this.Close();
        }
    }
}