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
    public partial class Form3 : Form
    {

        //SoundPlayerThread soundPlayerThread = new SoundPlayerThread(@"C:\Users\KORISNIK\Desktop\PacMan_Sounds\pacman_intermission.wav");

        private WaveStream stream1;
        private WaveOut out1;

        public Form3()
        {
            InitializeComponent();
            //soundPlayerThread.Start();

            stream1 = new LoopStream(new WaveFileReader(@"Resources\Sounds\pacman_beginning.wav"));
            out1 = new();
            out1.Init(stream1);
            out1.Play();
        }

        int Speed = 10;
        int direction = 1;

        private void button1_Click(object sender, EventArgs e)
        {
            if (easy || medium || hard)
            {
                //soundPlayerThread.Stop();
                if (out1.PlaybackState == PlaybackState.Playing)
                {
                    out1.Stop();
                }
                this.Hide();
                Form1 form1 = new Form1();
                form1.Show();
                if (easy)
                {
                    form1.SetLevelText("Level 1");
                }
                else if (medium)
                {
                    Form1.LevelLabel.Text = "Level2";
                }
                else if (hard)
                {
                    Form1.LevelLabel.Text = "Level3";
                }
            }
        }

        private void StartTimer_Tick(object sender, EventArgs e)
        {
            //StartTimer.Start();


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
                PacMan1.Image = Properties.Resources.left;
            }
            if (direction == 1)
            {
                PacMan1.Image = Properties.Resources.right;
            }

            foreach (PictureBox guy in guys)
            {
                guy.Left += direction * Speed;
            }
        }

        public static bool easy = false;
        public static bool medium = false;
        public static bool hard = false;


        public void btnEasy_Click(object sender, EventArgs e)
        {
            easy = true;
            medium = false;
            hard = false;
        }

        public void btnMedium_Click(object sender, EventArgs e)
        {
            medium = true;
            easy = false;
            hard = false;
        }

        public void btnHard_Click(object sender, EventArgs e)
        {
            hard = true;
            easy = false;
            medium = false;
        }

        private void Form3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
            {
                this.Close();

                if (out1.PlaybackState == PlaybackState.Playing)
                {
                    out1.Stop();
                }
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            this.Focus();
        }
    }
}
