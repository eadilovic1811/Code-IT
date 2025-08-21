namespace PacMan
{
    partial class Form2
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
            PacMan2 = new PictureBox();
            PinkGhost2 = new PictureBox();
            RedGhost2 = new PictureBox();
            YellowGhost2 = new PictureBox();
            GameOverTimer = new System.Windows.Forms.Timer(components);
            LoseLabel = new Label();
            btnRestart = new Button();
            btnExit = new Button();
            btnNextLevel = new Button();
            WinLabel = new Label();
            ButtonMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)PacMan2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PinkGhost2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RedGhost2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)YellowGhost2).BeginInit();
            SuspendLayout();
            // 
            // PacMan2
            // 
            PacMan2.Image = Properties.Resources.right;
            PacMan2.Location = new Point(178, 35);
            PacMan2.Name = "PacMan2";
            PacMan2.Size = new Size(50, 50);
            PacMan2.SizeMode = PictureBoxSizeMode.StretchImage;
            PacMan2.TabIndex = 0;
            PacMan2.TabStop = false;
            PacMan2.Tag = "Guy";
            // 
            // PinkGhost2
            // 
            PinkGhost2.Image = Properties.Resources.pink_guy;
            PinkGhost2.Location = new Point(275, 35);
            PinkGhost2.Name = "PinkGhost2";
            PinkGhost2.Size = new Size(35, 50);
            PinkGhost2.SizeMode = PictureBoxSizeMode.StretchImage;
            PinkGhost2.TabIndex = 1;
            PinkGhost2.TabStop = false;
            PinkGhost2.Tag = "Guy";
            // 
            // RedGhost2
            // 
            RedGhost2.Image = Properties.Resources.red_guy;
            RedGhost2.Location = new Point(234, 35);
            RedGhost2.Name = "RedGhost2";
            RedGhost2.Size = new Size(35, 50);
            RedGhost2.SizeMode = PictureBoxSizeMode.StretchImage;
            RedGhost2.TabIndex = 2;
            RedGhost2.TabStop = false;
            RedGhost2.Tag = "Guy";
            // 
            // YellowGhost2
            // 
            YellowGhost2.Image = Properties.Resources.yellow_guy;
            YellowGhost2.Location = new Point(316, 35);
            YellowGhost2.Name = "YellowGhost2";
            YellowGhost2.Size = new Size(35, 50);
            YellowGhost2.SizeMode = PictureBoxSizeMode.StretchImage;
            YellowGhost2.TabIndex = 3;
            YellowGhost2.TabStop = false;
            YellowGhost2.Tag = "Guy";
            // 
            // GameOverTimer
            // 
            GameOverTimer.Enabled = true;
            GameOverTimer.Interval = 20;
            GameOverTimer.Tick += GameOverTimer_Tick;
            // 
            // LoseLabel
            // 
            LoseLabel.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point);
            LoseLabel.ForeColor = Color.FromArgb(0, 0, 192);
            LoseLabel.Location = new Point(153, 88);
            LoseLabel.Name = "LoseLabel";
            LoseLabel.Size = new Size(223, 50);
            LoseLabel.TabIndex = 4;
            LoseLabel.Text = "GAME OVER";
            LoseLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnRestart
            // 
            btnRestart.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnRestart.Location = new Point(217, 185);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(105, 38);
            btnRestart.TabIndex = 5;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += btnRestart_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnExit.Location = new Point(217, 229);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(105, 38);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnNextLevel
            // 
            btnNextLevel.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnNextLevel.Location = new Point(217, 141);
            btnNextLevel.Name = "btnNextLevel";
            btnNextLevel.Size = new Size(105, 38);
            btnNextLevel.TabIndex = 7;
            btnNextLevel.Text = "Next level";
            btnNextLevel.UseVisualStyleBackColor = true;
            btnNextLevel.Click += btnNextLevel_Click;
            // 
            // WinLabel
            // 
            WinLabel.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point);
            WinLabel.ForeColor = Color.FromArgb(0, 0, 192);
            WinLabel.Location = new Point(110, 88);
            WinLabel.Name = "WinLabel";
            WinLabel.Size = new Size(323, 50);
            WinLabel.TabIndex = 8;
            WinLabel.Text = "CONGRATULATIONS";
            WinLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ButtonMenu
            // 
            ButtonMenu.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point);
            ButtonMenu.Location = new Point(217, 273);
            ButtonMenu.Name = "ButtonMenu";
            ButtonMenu.Size = new Size(105, 56);
            ButtonMenu.TabIndex = 9;
            ButtonMenu.Text = "Back to menu";
            ButtonMenu.UseVisualStyleBackColor = true;
            ButtonMenu.Click += ButtonMenu_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(538, 340);
            Controls.Add(ButtonMenu);
            Controls.Add(btnNextLevel);
            Controls.Add(btnExit);
            Controls.Add(btnRestart);
            Controls.Add(LoseLabel);
            Controls.Add(YellowGhost2);
            Controls.Add(RedGhost2);
            Controls.Add(PinkGhost2);
            Controls.Add(PacMan2);
            Controls.Add(WinLabel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)PacMan2).EndInit();
            ((System.ComponentModel.ISupportInitialize)PinkGhost2).EndInit();
            ((System.ComponentModel.ISupportInitialize)RedGhost2).EndInit();
            ((System.ComponentModel.ISupportInitialize)YellowGhost2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox PacMan2;
        private PictureBox PinkGhost2;
        private PictureBox RedGhost2;
        private PictureBox YellowGhost2;
        private System.Windows.Forms.Timer GameOverTimer;
        private Button btnRestart;
        private Button btnExit;
        private Button ButtonMenu;
        public static Label LoseLabel;
        public static Button btnNextLevel;
        public static Label WinLabel;
    }
}