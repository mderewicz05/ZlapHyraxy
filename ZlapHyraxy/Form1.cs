using System;
using System.Windows.Forms;

namespace ZlapHyraxy
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
			UpdateHighscores();
		}

		private void btnStart_Click(object sender, EventArgs e)
		{
			
			GameForm gameForm = new GameForm();
			gameForm.ShowDialog();
			UpdateHighscores(); // Aktualizuj wyniki po zamkniêciu gry
		}

		private void btnSettings_Click(object sender, EventArgs e)
		{
			SettingsForm settingsForm = new SettingsForm();
			settingsForm.ShowDialog();
		}

		private void btnExit_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}

		private void UpdateHighscores()
		{
			if (GameData.Highscores.Count > 0)
			{
				lblHighscores.Text = "Wyniki (czasy): " + string.Join(" s, ", GameData.Highscores) + " s";
			}
		}
	}
}