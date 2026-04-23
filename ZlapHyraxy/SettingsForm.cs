using System;
using System.Windows.Forms;

namespace ZlapHyraxy
{
	public partial class SettingsForm : Form
	{
		public SettingsForm()
		{
			InitializeComponent();
			
			numX.Value = GameData.BoardX;
			numY.Value = GameData.BoardY;
			numHyrax.Value = GameData.HyraxCount;
			numRaccoon.Value = GameData.RaccoonCount;
			numCrocodile.Value = GameData.CrocodileCount;
			numTime.Value = GameData.GameTimeSeconds;
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			
			GameData.BoardX = (int)numX.Value;
			GameData.BoardY = (int)numY.Value;
			GameData.HyraxCount = (int)numHyrax.Value;
			GameData.RaccoonCount = (int)numRaccoon.Value;
			GameData.CrocodileCount = (int)numCrocodile.Value;
			GameData.GameTimeSeconds = (int)numTime.Value;

			this.Close(); 
		}
	}
}