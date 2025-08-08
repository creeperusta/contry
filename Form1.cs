using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace contry
{
    public partial class country : Form
    {
        string[] county = { "India", "USA", "Canada", "UK", "Australia", "Germany", "France", "Japan", "China", "Brazil" };
        string continent;
        int correttAnswer = 0;
        int wrongAnswer = 0;
        int soul = 4;
        Random rdn;
        public country()
        {
            InitializeComponent();
        }

        private void start_Click(object sender, EventArgs e)
        {
            letter.Enabled = true;
            start.Enabled = false;
            quest.Enabled = true;
            continent = "";
            correttAnswer = 0;
            wrongAnswer = 0;

            newcountires();

            Gamemenu.Controls.Clear();
            for (int i = 0; i < county.Length; i++)
            {
                Label countrylabel = new Label();
                countrylabel.Location = new Point(10, 10 + (i * 30));
                countrylabel.Text = county[i].ToString();
            }
        }

        private void letter_Click(object sender, EventArgs e)
        {
            bool letterFound = false;
            if (lettertxt.Text.Length != 1)
            {
                MessageBox.Show("Please enter a single letter.");
                return;
            }
            else if (lettertxt.Text.Length == 1)
            {
                for (int i = 0; i < county.Length; i++)
                {
                    if (county[i].StartsWith(lettertxt.Text, StringComparison.OrdinalIgnoreCase))
                    {
                        letterFound = true;
                        continent = county[i];
                        quest.Text = "The country starts with the letter: " + lettertxt.Text;
                        break;
                    }
                }
                if (!letterFound)
                {
                    wrongAnswer++;
                    quest.Text = "No country found starting with the letter: " + lettertxt.Text;
                }
                else
                {
                    correttAnswer++;
                    quest.Text = "Correct! The country is: " + continent;
                }
                if (!letterFound)
                {
                    wrongAnswer++;
                    correttAnswer--;
                    soul--;
                    if (soul <= 0)
                    {
                        MessageBox.Show("Game Over! You have no souls left.");
                        letter.Enabled = false;
                        start.Enabled = true;
                        quest.Text = "Game Over! Correct Answers: " + correttAnswer + ", Wrong Answers: " + wrongAnswer;
                    }
                    else
                    {
                        quest.Text += "\nYou have " + soul + " souls left.";
                    }
                }
            }
        }

        private void country_Load(object sender, EventArgs e)
        {
            letter.Enabled = false;
            start.Enabled = true;
            quest.Enabled = false;
            rdn = new Random();
            this.AcceptButton = letter;

        }
        private void newcountires()
        {
            for (int i = 0; i < county.Length; i++)
            {
                county[i] = county[rdn.Next(county.Length)];
            }
            Array.Sort(county);
        }
    }
}
