using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ZlapHyraxy
{
	public partial class GameForm : Form
	{
		private Button[,] boardButtons;
		private int timeLeft;
		private int points = 0;
		private int targetPoints;
		private Random random = new Random();

		public GameForm()
		{
			InitializeComponent();
			InitializeGame();
		}

		private void InitializeGame()
		{
			timeLeft = GameData.GameTimeSeconds;
			lblTime.Text = $"Czas: {timeLeft} s";
			targetPoints = GameData.HyraxCount;

			boardButtons = new Button[GameData.BoardX, GameData.BoardY];
			int buttonSize = 150;

			for (int x = 0; x < GameData.BoardX; x++)
			{
				for (int y = 0; y < GameData.BoardY; y++)
				{
					Button btn = new Button
					{
						Width = buttonSize,
						Height = buttonSize,
						Left = x * buttonSize + 20,
						Top = y * buttonSize + 50,
						BackColor = Color.Gray,
						Text = "ŚMIETNIK",
						Tag = "Smietnik",
						Font = new Font("Arial", 6)

					};

					btn.Click += BoardButton_Click;
					this.Controls.Add(btn);
					boardButtons[x, y] = btn;
				}
			}

			this.Width = GameData.BoardX * buttonSize + 60;
			this.Height = GameData.BoardY * buttonSize + 100;


			gameTimer.Tick += GameTimer_Tick;
			spawnTimer.Tick += SpawnTimer_Tick;
			hideTimer.Tick += HideTimer_Tick;

			gameTimer.Start();
			spawnTimer.Start();
		}

		private void BoardButton_Click(object sender, EventArgs e)
		{
			Button clickedBtn = sender as Button;
			string animalType = clickedBtn.Tag.ToString();

			if (animalType == "Hyraxa")
			{
				points++;
				clickedBtn.BackColor = Color.Gray;
				clickedBtn.Tag = "Smietnik";
				clickedBtn.Text = "ŚMIETNIK";

				if (points >= targetPoints)
				{
					EndGame(true, "Złapałeś wszystkie Hyraxy! Wygrywasz!");
				}
			}
			else if (animalType == "Szop")
			{
				points--;
				clickedBtn.BackColor = Color.Gray;
				clickedBtn.Tag = "Smietnik";
				clickedBtn.Text = "ŚMIETNIK";
			}
			else if (animalType == "Krokodyl")
			{
				EndGame(false, "Zjadł Cię krokodyl! Koniec gry.");
			}
		}

		private void GameTimer_Tick(object sender, EventArgs e)
		{
			timeLeft--;
			lblTime.Text = $"Czas: {timeLeft} s (Punkty: {points}/{targetPoints})";

			if (timeLeft <= 0)
			{
				EndGame(false, "Czas minął!");
			}
		}

		private void SpawnTimer_Tick(object sender, EventArgs e)
		{
			spawnTimer.Stop();

			ResetBoard();

			List<Button> allButtons = boardButtons.Cast<Button>().ToList();


			PlaceAnimals(allButtons, GameData.HyraxCount, "Hyraxa", Color.Green);

			PlaceAnimals(allButtons, GameData.RaccoonCount, "Szop", Color.Red);

			PlaceAnimals(allButtons, GameData.CrocodileCount, "Krokodyl", Color.Black);

			hideTimer.Start();
		}

		private void HideTimer_Tick(object sender, EventArgs e)
		{
			hideTimer.Stop();
			ResetBoard();
			spawnTimer.Start();
		}

		private void PlaceAnimals(List<Button> availableButtons, int count, string name, Color color)
		{
			for (int i = 0; i < count; i++)
			{
				if (availableButtons.Count == 0) break;

				int index = random.Next(availableButtons.Count);
				Button btn = availableButtons[index];

				btn.Tag = name;
				btn.Text = name.ToUpper();
				btn.BackColor = color;

				availableButtons.RemoveAt(index);
			}
		}

		private void ResetBoard()
		{
			foreach (var btn in boardButtons)
			{
				btn.Tag = "Smietnik";
				btn.Text = "ŚMIETNIK";
				btn.BackColor = Color.Gray;
			}
		}

		private void EndGame(bool isWin, string message)
		{
			gameTimer.Stop();
			spawnTimer.Stop();
			hideTimer.Stop();

			foreach (var btn in boardButtons) { btn.Enabled = false; }

			if (isWin)
			{
				int timeTaken = GameData.GameTimeSeconds - timeLeft;
				GameData.Highscores.Add(timeTaken);
			}

			MessageBox.Show(message, isWin ? "Sukces" : "Porażka", MessageBoxButtons.OK, isWin ? MessageBoxIcon.Information : MessageBoxIcon.Error);
			this.Close();
		}
	}
}