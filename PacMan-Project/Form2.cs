using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PacMan
{
    public partial class Form2 : Form
    {

        private WaveStream stream1;
        private WaveOut PacmanBeginningSound;

        private WaveStream stream2;
        private WaveOut PacmanDeathSound;

        bool PlayDeath;

        public Form2()
        {
            InitializeComponent();

            stream2 = new WaveFileReader(@"Resources\Sounds\pacman_death.wav");
            PacmanDeathSound = new();
            PacmanDeathSound.Init(stream2);

            stream1 = new WaveFileReader(@"Resources\Sounds\pacman_beginning.wav");
            PacmanBeginningSound = new();
            PacmanBeginningSound.Init(stream1);

            if (PacmanDeathSound.PlaybackState == PlaybackState.Playing)
            {
                PlayDeath = true;
            }
            else
            {
                PlayDeath = false;
            }

            if (Form1.Zivoti == 0)
            {
                PacmanDeathSound.Play();
            }
            if (!PlayDeath)
            {
                PacmanBeginningSound.Play();
            }
        }

        int Speed = 10;
        int direction = 1;
        private void GameOverTimer_Tick(object sender, EventArgs e)
        {

            // Extract all picture boxes and sort them by their Left property
            List<PictureBox> guys = this.Controls.OfType<PictureBox>().Where(c => (string)c.Tag == "Guy").OrderBy(c => c.Left).ToList();

            // If there are no picture boxes, return
            if (guys.Count == 0) return;

            // Check if the leftmost or rightmost picture box is at the edge of the form
            if (guys.First().Left <= 0 || guys.Last().Left >= this.Width - guys.Last().Width)
            {
                direction *= -1;
            }

            if (direction == -1)
            {
                PacMan2.Image = Properties.Resources.left;
            }
            if (direction == 1)
            {
                PacMan2.Image = Properties.Resources.right;
            }

            foreach (PictureBox guy in guys)
            {
                guy.Left += direction * Speed;
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.Focus();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (PacmanBeginningSound.PlaybackState == PlaybackState.Playing)
            {
                PacmanBeginningSound.Stop();
            }
            Form1 form1 = Application.OpenForms["Form1"] as Form1;
            Form2 form2 = Application.OpenForms["Form2"] as Form2;
            Form3 form3 = Application.OpenForms["Form3"] as Form3;

            if (form1 != null)
                form1.Close();
            if (form2 != null)
                form2.Close();
            if (form3 != null)
                form3.Close();

            if (PacmanDeathSound.PlaybackState == PlaybackState.Playing)
            {
                PacmanDeathSound.Stop();
            }
            if (PacmanBeginningSound.PlaybackState == PlaybackState.Playing)
            {
                PacmanBeginningSound.Stop();
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            if (PacmanBeginningSound.PlaybackState == PlaybackState.Playing)
            {
                PacmanBeginningSound.Stop();
            }

            this.Close();

            Form1 form1 = Application.OpenForms["Form1"] as Form1;
            if (form1 != null)
                form1.Close();

            Form1 frm1 = new Form1();
            frm1.ShowDialog();
            frm1.Focus();

            if (Form3.easy == true)
                Form1.LevelLabel.Text = "Level1";
            else if (Form3.medium == true)
                Form1.LevelLabel.Text = "Level2";
            else if (Form3.hard == true)
                Form1.LevelLabel.Text = "Level3";

            PacMan.Form1 pcm = new PacMan.Form1();
            pcm.Left = 12;
            pcm.Top = 57;

            Form2 form2 = Application.OpenForms["Form2"] as Form2;
            if (form2 != null)
                form2.Close();
        }

        private void ButtonMenu_Click(object sender, EventArgs e)
        {
            if (PacmanBeginningSound.PlaybackState == PlaybackState.Playing)
            {
                PacmanBeginningSound.Stop();
            }
            this.Close();

            Form3 frm = new Form3();
            frm.ShowDialog();

            Form1 form1 = Application.OpenForms["Form1"] as Form1;
            if (form1 != null)
                form1.Close();
        }

        private void btnNextLevel_Click(object sender, EventArgs e)
        {
            Form1 form1 = Application.OpenForms["Form1"] as Form1;
            if (form1 != null)
                form1.Close();

            Form1 frm1 = new Form1();
            frm1.Show();

            if (PacmanBeginningSound.PlaybackState == PlaybackState.Playing)
            {
                PacmanBeginningSound.Stop();
            }

            if (Form3.easy == true)
            {
                Form3.easy = false;
                Form3.medium = true;

                Form1.LevelLabel.Text = "Level2";
            }
            else if (Form3.medium == true)
            {
                Form3.medium = false;
                Form3.hard = true;

                Form1.LevelLabel.Text = "Level3";

            }
            else if (Form3.hard == true)
            {
                Form3.hard = false;

            }

            this.Hide();

        }
    }
}
