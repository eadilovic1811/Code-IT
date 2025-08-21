using System.Windows.Forms;
using System.Threading.Tasks;
using System.Media;
using System.Diagnostics;
using System.Reflection.Emit;
using System.Timers;
using NAudio.Wave;
using System.Threading;

namespace PacMan
{
    public partial class Form1 : Form
    {

        private WaveStream stream1;
        private WaveOut PacmanDeathSound;

        private WaveStream stream2;
        private WaveOut PacmanIntermissionSound;

        private WaveStream stream3;
        private WaveOut PacmanChompSound;


        public Form1()
        {
            InitializeComponent();

            stream1 = new WaveFileReader(@"Resources\Sounds\pacman_death.wav");
            PacmanDeathSound = new();
            PacmanDeathSound.Init(stream1);

            stream2 = new LoopStream(new WaveFileReader(@"Resources\Sounds\pacman_intermission.wav"));
            PacmanIntermissionSound = new();
            PacmanIntermissionSound.Init(stream2);

            stream3 = new WaveFileReader(@"Resources\Sounds\eat_coin.wav");
            PacmanChompSound = new();
            PacmanChompSound.Init(stream3);

            PacmanIntermissionSound.Play();
        }

        public void SetLevelText(string level)
        {
            LevelLabel.Text = level;
        }

        int Speed = 8;
        bool Desno = false, Lijevo = false, Gore = false, Dole = false;
        bool GameOver = false;
        int Score = 0;
        public static int Zivoti = 3;
        bool pause = false;
        bool resume = true;
        bool MoveGhost = true;
        private TimeSpan LevelTime = TimeSpan.FromMinutes(3);
        private Stopwatch stopwatch = new Stopwatch();


        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                Desno = true;
            }
            if (e.KeyCode == Keys.Left)
            {
                Lijevo = true;
            }
            if (e.KeyCode == Keys.Down)
            {
                Dole = true;
            }
            if (e.KeyCode == Keys.Up)
            {
                Gore = true;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                Desno = false;
            }
            if (e.KeyCode == Keys.Left)
            {
                Lijevo = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                Dole = false;
            }
            if (e.KeyCode == Keys.Up)
            {
                Gore = false;
            }
        }



        private void timer1_TickAsync(object sender, EventArgs e)
        {

            TimeLabel.Text = (LevelTime - stopwatch.Elapsed).ToString();
            if (!pause)
                stopwatch.Start();
            if (pause)
                stopwatch.Stop();


            bool collidedWithWall = false;

            Rectangle nextBounds = PacMan.Bounds;

            if (Gore)
            {
                nextBounds.Y -= Speed;
            }
            else if (Dole)
            {
                nextBounds.Y += Speed;
            }
            else if (Lijevo)
            {
                nextBounds.X -= Speed;
            }
            else if (Desno)
            {
                nextBounds.X += Speed;
            }

            // Check for collisions with the new bounds
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox && (String)c.Tag == "Wall" && nextBounds.IntersectsWith(c.Bounds))
                {
                    collidedWithWall = true;
                    break;
                }
            }

            // Move Pacman only if there was no collision
            if (!collidedWithWall && !pause)
            {
                MovePacman();
            }




            foreach (Control c in this.Controls)
            {
                if (c != null)
                {
                    if (c is PictureBox x && (String)x.Tag == "Coin")
                    {
                        if (PacMan.Bounds.IntersectsWith(x.Bounds) && x.Visible == true)
                        {
                            x.Visible = false;
                            Score++;
                            ScoreTextbox.Text = Score.ToString();
                            if (Score == 37)
                                x.Visible = true;
                            stream3.CurrentTime = new TimeSpan(0L);
                            PacmanChompSound.Play();
                        }
                    }
                    if (c is PictureBox && (String)c.Tag == "Coin")
                    {
                        if (Score % 37 == 0)
                            c.Visible = true;
                    }


                    if (c is PictureBox && (String)c.Tag == "Ghost")

                    {
                        Rectangle nextBounds1 = c.Bounds;
                        bool Sudar = false;
                        foreach (Control c1 in this.Controls)
                        {
                            if (c1 is PictureBox && (String)c1.Tag == "Wall" && nextBounds1.IntersectsWith(c1.Bounds))
                            {
                                Sudar = true;
                                break;
                            }
                        }


                        // Determine direction based on Pacman's relative position
                        if (c.Left > PacMan.Left && (PacMan.Left != 12 || PacMan.Top != 57) && MoveGhost)
                        {
                            nextBounds1.X -= (Speed / 2); // Move ghost to the left
                            if (Sudar)
                            {
                                nextBounds1.X += 10;
                                if (c.Top < PacMan.Top)
                                    nextBounds1.Y -= Speed;
                                else if (c.Top > PacMan.Top)
                                    nextBounds1.Y += Speed;
                            }
                        }
                        else if (c.Left < PacMan.Left && (PacMan.Left != 12 || PacMan.Top != 57) && MoveGhost)
                        {
                            nextBounds1.X += (Speed / 2); // Move ghost to the right
                            if (Sudar)
                            {
                                nextBounds1.X -= 10;
                                if (c.Top < PacMan.Top)
                                    nextBounds1.Y -= Speed;
                                else if (c.Top > PacMan.Top)
                                    nextBounds1.Y += Speed;
                            }
                        }

                        if (c.Top > PacMan.Top && (PacMan.Left != 12 || PacMan.Top != 57) && MoveGhost)
                        {
                            nextBounds1.Y -= (Speed / 2); // Move ghost up
                            if (Sudar)
                            {
                                nextBounds1.Y += 10;
                                if (c.Left > PacMan.Left)
                                    nextBounds1.X -= Speed;
                                else if (c.Left < PacMan.Left)
                                    nextBounds1.X += Speed;
                                else
                                    nextBounds1.X -= Speed;
                            }

                        }
                        else if (c.Top < PacMan.Top && (PacMan.Left != 12 || PacMan.Top != 57) && MoveGhost)
                        {
                            nextBounds1.Y += (Speed / 2); // Move ghost down
                            if (Sudar)
                            {
                                nextBounds1.Y -= 10;

                                if (c.Left > PacMan.Left)
                                    nextBounds1.X -= Speed;
                                else if (c.Left < PacMan.Left)
                                    nextBounds1.X += Speed;
                                else
                                    nextBounds1.X += Speed;
                            }
                        }

                        c.Bounds = nextBounds1;

                    }
                }
            }




            foreach (Control x in this.Controls)
            {
                if ((string)x.Tag == "Ghost")
                {

                    int offset = 7;

                    // Calculate the center and radius of PacMan, subtracting the offset from the radius
                    Point PacManCenter = new Point(PacMan.Left + PacMan.Width / 2, PacMan.Top + PacMan.Height / 2);
                    double PacManRadius = PacMan.Width / 2.0 - offset;  // Subtract the offset here


                    if (IsColliding(PacManCenter, PacManRadius, x.Bounds))
                    {
                        PacMan.Left = 12;
                        PacMan.Top = 57;

                        RedGhost.Left = 848;
                        RedGhost.Top = 528;

                        PinkGhost.Left = 12;
                        PinkGhost.Top = 528;

                        YellowGhost.Left = 848;
                        YellowGhost.Top = 57;

                        PacMan.Image = Properties.Resources.right;


                        Zivoti--;
                        if (Zivoti == 2)
                        {
                            Zivot3.Image = Properties.Resources.ProvidnoSrce;
                        }
                        else if (Zivoti == 1)
                        {
                            Zivot3.Image = Properties.Resources.ProvidnoSrce;
                            Zivot2.Image = Properties.Resources.ProvidnoSrce;
                        }
                        else if (Zivoti == 0)
                        {
                            Zivot3.Image = Properties.Resources.ProvidnoSrce;
                            Zivot2.Image = Properties.Resources.ProvidnoSrce;
                            Zivot1.Image = Properties.Resources.ProvidnoSrce;

                            Score = 0;
                            ScoreTextbox.Text = 0.ToString();
                            pause = true;

                            GameOver = true;

                            if (PacmanIntermissionSound.PlaybackState == PlaybackState.Playing)
                            {
                                PacmanIntermissionSound.Stop();
                            }
                            if (PacmanChompSound.PlaybackState == PlaybackState.Playing)
                            {
                                PacmanChompSound.Stop();
                            }

                            Form2 frm2 = new Form2();
                            frm2.Show();

                            Form2.WinLabel.Visible = false;
                            Form2.btnNextLevel.Enabled = false;

                        }

                    }

                }
            }



            if (Form3.easy == true)
            {
                if (Zivoti > 0 && stopwatch.Elapsed <= TimeSpan.FromMinutes(3) && Score == 37)
                {
                    if (PacmanIntermissionSound.PlaybackState == PlaybackState.Playing)
                    {
                        PacmanIntermissionSound.Stop();
                    }
                    if (PacmanChompSound.PlaybackState == PlaybackState.Playing)
                    {
                        PacmanChompSound.Stop();
                    }
                    if (PacmanDeathSound.PlaybackState == PlaybackState.Playing)
                    {
                        PacmanDeathSound.Stop();
                    }

                    stopwatch.Stop();
                    GameTimer.Stop();

                    Form2 form2 = new Form2();
                    form2.Show();

                    Form2.WinLabel.Visible = true;
                    Form2.btnNextLevel.Enabled = true;
                    Form2.LoseLabel.Visible = false;


                }
            }

            else if (Form3.medium == true)
            {
                if (Zivoti > 0 && stopwatch.Elapsed <= TimeSpan.FromMinutes(3) && Score == 2 * 37)
                {
                    if (PacmanIntermissionSound.PlaybackState == PlaybackState.Playing)
                    {
                        PacmanIntermissionSound.Stop();
                    }
                    if (PacmanChompSound.PlaybackState == PlaybackState.Playing)
                    {
                        PacmanChompSound.Stop();
                    }
                    if (PacmanDeathSound.PlaybackState == PlaybackState.Playing)
                    {
                        PacmanDeathSound.Stop();
                    }

                    stopwatch.Stop();
                    GameTimer.Stop();

                    Form2 form2 = new Form2();
                    form2.Show();

                    Form2.WinLabel.Visible = true;
                    Form2.btnNextLevel.Enabled = true;
                    Form2.LoseLabel.Visible = false;


                }
            }

            else if (Form3.hard == true)
            {
                if (Zivoti > 0 && stopwatch.Elapsed <= TimeSpan.FromMinutes(3) && Score == 3 * 37)
                {
                    if (PacmanIntermissionSound.PlaybackState == PlaybackState.Playing)
                    {
                        PacmanIntermissionSound.Stop();
                    }
                    if (PacmanChompSound.PlaybackState == PlaybackState.Playing)
                    {
                        PacmanChompSound.Stop();
                    }
                    if (PacmanDeathSound.PlaybackState == PlaybackState.Playing)
                    {
                        PacmanDeathSound.Stop();
                    }

                    stopwatch.Stop();
                    GameTimer.Stop();

                    Form2 form2 = new Form2();
                    form2.Show();

                    Form2.WinLabel.Visible = true;
                    Form2.btnNextLevel.Enabled = false;
                    Form2.LoseLabel.Visible = false;

                }
            }
        }


        private void MovePacman()
        {
            if (Gore)
            {
                if (PacMan.Top > 0)
                    PacMan.Top -= Speed;
                else
                    PacMan.Top = this.Height;
                PacMan.Image = Properties.Resources.Up;
            }
            if (Dole)
            {
                if (PacMan.Top < 570)
                    PacMan.Top += Speed;
                else
                    PacMan.Top = 0;
                PacMan.Image = Properties.Resources.down;
            }
            if (Lijevo)
            {
                if (PacMan.Left > 0)
                    PacMan.Left -= Speed;
                else
                    PacMan.Left = this.Width;
                PacMan.Image = Properties.Resources.left;
            }
            if (Desno)
            {
                if (PacMan.Left < 900)
                    PacMan.Left += Speed;
                else
                    PacMan.Left = 0;
                PacMan.Image = Properties.Resources.right;
            }
        }



        private bool IsColliding(Point circleCenter, double circleRadius, Rectangle rectangle)
        {
            // Find the vertical and horizontal (squared) distances between the circle's center and the rectangle's center
            double dx = Math.Abs(circleCenter.X - (rectangle.X + rectangle.Width / 2));
            double dy = Math.Abs(circleCenter.Y - (rectangle.Y + rectangle.Height / 2));

            // Case 1: If the center of the circle is inside the rectangle
            if (dx <= rectangle.Width / 2 && dy <= rectangle.Height / 2)
                return true;

            // Case 2: If the circle is to the side of the rectangle
            if (dx > rectangle.Width / 2 + circleRadius || dy > rectangle.Height / 2 + circleRadius)
                return false;

            // Case 3: If the circle is near the corner of the rectangle, check the corner distance
            if (dx <= rectangle.Width / 2 && dy <= rectangle.Height / 2 + circleRadius)
                return true;
            if (dy <= rectangle.Height / 2 && dx <= rectangle.Width / 2 + circleRadius)
                return true;

            // Case 4: Else, check for collision with rectangle corner
            return Math.Pow(dx - rectangle.Width / 2, 2) + Math.Pow(dy - rectangle.Height / 2, 2) <= Math.Pow(circleRadius, 2);
        }

        private void PacMan_Paint(object sender, PaintEventArgs e)
        {
            //int offset = 15;

            //// Calculate the center and radius of the collision circle
            //Point PacManCenter = new Point(PacMan.Width / 2, PacMan.Height / 2);
            //int PacManRadius = PacMan.Width / 2 - offset;

            //// Create a new pen to draw the circle
            //using (Pen pen = new Pen(Color.Red, 2))  // Red color, 2 pixels wide
            //{
            //    // Draw the collision circle
            //    e.Graphics.DrawEllipse(pen, new Rectangle(PacManCenter.X - PacManRadius, PacManCenter.Y - PacManRadius, PacManRadius * 2, PacManRadius * 2));
            //}
        }

        private void Pause(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 'p')
            {
                if (!pause)
                {
                    pause = true;
                    MoveGhost = false;
                }
                else if (pause)
                {
                    pause = false;
                    MoveGhost = true;
                }
            }

            if (e.KeyChar == ' ')
            {
                this.Close();

                if (PacmanIntermissionSound.PlaybackState == PlaybackState.Playing)
                {
                    PacmanIntermissionSound.Stop();
                }
                if (PacmanChompSound.PlaybackState == PlaybackState.Playing)
                {
                    PacmanChompSound.Stop();
                }
                if (PacmanDeathSound.PlaybackState == PlaybackState.Playing)
                {
                    PacmanDeathSound.Stop();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Focus();
        }

    }
}