namespace PacMan
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnStart = new Button();
            btnEasy = new Button();
            btnMedium = new Button();
            btnHard = new Button();
            YellowGhost1 = new PictureBox();
            RedGhost1 = new PictureBox();
            PinkGhost1 = new PictureBox();
            PacMan1 = new PictureBox();
            StartTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)YellowGhost1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RedGhost1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PinkGhost1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PacMan1).BeginInit();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            btnStart.Location = new Point(345, 307);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(104, 34);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += button1_Click;
            // 
            // btnEasy
            // 
            btnEasy.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            btnEasy.Location = new Point(235, 263);
            btnEasy.Name = "btnEasy";
            btnEasy.Size = new Size(104, 38);
            btnEasy.TabIndex = 2;
            btnEasy.Text = "Easy";
            btnEasy.UseVisualStyleBackColor = true;
            btnEasy.Click += btnEasy_Click;
            // 
            // btnMedium
            // 
            btnMedium.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            btnMedium.Location = new Point(345, 263);
            btnMedium.Name = "btnMedium";
            btnMedium.Size = new Size(104, 38);
            btnMedium.TabIndex = 3;
            btnMedium.Text = "Medium";
            btnMedium.UseVisualStyleBackColor = true;
            btnMedium.Click += btnMedium_Click;
            // 
            // btnHard
            // 
            btnHard.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point);
            btnHard.Location = new Point(455, 263);
            btnHard.Name = "btnHard";
            btnHard.Size = new Size(104, 38);
            btnHard.TabIndex = 4;
            btnHard.Text = "Hard";
            btnHard.UseVisualStyleBackColor = true;
            btnHard.Click += btnHard_Click;
            // 
            // YellowGhost1
            // 
            YellowGhost1.Image = Properties.Resources.yellow_guy;
            YellowGhost1.Location = new Point(450, 124);
            YellowGhost1.Name = "YellowGhost1";
            YellowGhost1.Size = new Size(35, 50);
            YellowGhost1.SizeMode = PictureBoxSizeMode.StretchImage;
            YellowGhost1.TabIndex = 8;
            YellowGhost1.TabStop = false;
            YellowGhost1.Tag = "Guy";
            // 
            // RedGhost1
            // 
            RedGhost1.Image = Properties.Resources.red_guy;
            RedGhost1.Location = new Point(368, 124);
            RedGhost1.Name = "RedGhost1";
            RedGhost1.Size = new Size(35, 50);
            RedGhost1.SizeMode = PictureBoxSizeMode.StretchImage;
            RedGhost1.TabIndex = 7;
            RedGhost1.TabStop = false;
            RedGhost1.Tag = "Guy";
            // 
            // PinkGhost1
            // 
            PinkGhost1.Image = Properties.Resources.pink_guy;
            PinkGhost1.Location = new Point(409, 124);
            PinkGhost1.Name = "PinkGhost1";
            PinkGhost1.Size = new Size(35, 50);
            PinkGhost1.SizeMode = PictureBoxSizeMode.StretchImage;
            PinkGhost1.TabIndex = 6;
            PinkGhost1.TabStop = false;
            PinkGhost1.Tag = "Guy";
            // 
            // PacMan1
            // 
            PacMan1.Image = Properties.Resources.right;
            PacMan1.Location = new Point(312, 124);
            PacMan1.Name = "PacMan1";
            PacMan1.Size = new Size(50, 50);
            PacMan1.SizeMode = PictureBoxSizeMode.StretchImage;
            PacMan1.TabIndex = 5;
            PacMan1.TabStop = false;
            PacMan1.Tag = "Guy";
            // 
            // StartTimer
            // 
            StartTimer.Enabled = true;
            StartTimer.Interval = 20;
            StartTimer.Tick += StartTimer_Tick;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(YellowGhost1);
            Controls.Add(RedGhost1);
            Controls.Add(PinkGhost1);
            Controls.Add(PacMan1);
            Controls.Add(btnHard);
            Controls.Add(btnMedium);
            Controls.Add(btnEasy);
            Controls.Add(btnStart);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3";
            Load += Form3_Load;
            KeyPress += Form3_KeyPress;
            ((System.ComponentModel.ISupportInitialize)YellowGhost1).EndInit();
            ((System.ComponentModel.ISupportInitialize)RedGhost1).EndInit();
            ((System.ComponentModel.ISupportInitialize)PinkGhost1).EndInit();
            ((System.ComponentModel.ISupportInitialize)PacMan1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnStart;
        private Button btnEasy;
        private Button btnMedium;
        private Button btnHard;
        private PictureBox YellowGhost1;
        private PictureBox RedGhost1;
        private PictureBox PinkGhost1;
        private PictureBox PacMan1;
        private System.Windows.Forms.Timer StartTimer;
    }
}