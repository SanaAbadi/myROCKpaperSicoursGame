using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace myROCKpaperSicoursGame
{
    public partial class Form1 : Form
    {
        private Random random = new Random();
        public Form1()
        {
            InitializeComponent();
           
        }

        private void sicours_Click(object sender, EventArgs e)
        {
            PlayRound("Scissors", sicours);
        }

        private void rock_Click(object sender, EventArgs e)
        {
           PlayRound("Rock", rock);
        }

        private void paper_click(object sender, EventArgs e)
        {
            PlayRound("Paper", paper);
        }
        private void PlayRound(string playerChoice, PictureBox playerPb)
        {
            // Reset all highlights
            rockPanel.BackColor = SystemColors.Control;
            paperPanel.BackColor = SystemColors.Control;
            sicoursPanel.BackColor = SystemColors.Control;
            rock.BorderStyle = BorderStyle.None;
            paper.BorderStyle = BorderStyle.None;
            sicours.BorderStyle = BorderStyle.None;

            // Get computer choice
            int roll = random.Next(3);
            string computerChoice;
            PictureBox computerPb;

            if (roll == 0) { computerChoice = "Rock"; computerPb = rock; }
            else if (roll == 1) { computerChoice = "Paper"; computerPb = paper; }
            else { computerChoice = "Scissors"; computerPb = sicours; }

            // Highlight choices
            playerPb.BorderStyle = BorderStyle.Fixed3D;
            computerPb.BorderStyle = BorderStyle.Fixed3D;

            if (playerPb == rock) rockPanel.BackColor = Color.LightGreen;
            else if (playerPb == paper) paperPanel.BackColor = Color.LightGreen;
            else sicoursPanel.BackColor = Color.LightGreen;

            // Only set computer color if different from player
            if (computerPb != playerPb)
            {
                if (computerPb == rock) rockPanel.BackColor = Color.LightCoral;
                else if (computerPb == paper) paperPanel.BackColor = Color.LightCoral;
                else sicoursPanel.BackColor = Color.LightCoral;
            }

            // Show result
            if (playerChoice == computerChoice)
                MessageBox.Show("It's a Draw!");
            else if ((playerChoice == "Rock" && computerChoice == "Scissors") ||
                     (playerChoice == "Paper" && computerChoice == "Rock") ||
                     (playerChoice == "Scissors" && computerChoice == "Paper"))
                MessageBox.Show("You Win!");
            else
                MessageBox.Show("You Lose!");
        }
    }
}
