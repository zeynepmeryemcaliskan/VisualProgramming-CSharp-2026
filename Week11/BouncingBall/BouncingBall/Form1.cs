using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BouncingBall
{
    public partial class Form1 : Form
    {
        // fields -- position and speed
        int x = 50;
        int y = 50;
        int speedX = 5;
        int speedY = 3;
        const int BallSize = 40;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;          // flicker? stop it
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 30;           // about 33 frames per second
            trackSpeed.Value = 5;
            UpdateButtons();
        }

        // the drawing area is the client area above the control panel
        private int AreaHeight
        {
            get { return ClientSize.Height - pnlControls.Height; }
        }

        // ---------------------------------------------------------- update
        private void timer1_Tick(object sender, EventArgs e)
        {
            x += speedX;
            y += speedY;

            // left / right wall: flip the horizontal speed
            // (clamp first, so a fast ball can never tunnel through the wall)
            if (x <= 0)
            {
                x = 0;
                speedX = -speedX;
            }
            else if (x + BallSize >= ClientSize.Width)
            {
                x = ClientSize.Width - BallSize;
                speedX = -speedX;
            }

            // top / bottom wall: flip the vertical speed
            if (y <= 0)
            {
                y = 0;
                speedY = -speedY;
            }
            else if (y + BallSize >= AreaHeight)
            {
                y = AreaHeight - BallSize;
                speedY = -speedY;
            }

            Invalidate();                   // asks for a repaint -- Paint draws
        }

        // ---------------------------------------------------------- draw
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.FillRectangle(Brushes.WhiteSmoke, 0, 0, ClientSize.Width, AreaHeight);

            g.FillEllipse(Brushes.Red, x, y, BallSize, BallSize);
            g.DrawEllipse(Pens.DarkRed, x, y, BallSize, BallSize);
            g.FillEllipse(Brushes.White, x + 10, y + 8, 10, 10);    // highlight

            g.DrawString($"x = {x}   y = {y}   speedX = {speedX}   speedY = {speedY}",
                Font, Brushes.Gray, 8, 8);
        }

        // ---------------------------------------------------------- controls
        private void btnStart_Click(object sender, EventArgs e)
        {
            timer1.Start();
            UpdateButtons();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            UpdateButtons();
        }

        // change the speed: keep the direction (sign), change the magnitude
        private void trackSpeed_Scroll(object sender, EventArgs e)
        {
            int speed = trackSpeed.Value;
            speedX = Math.Sign(speedX) * speed;
            speedY = Math.Sign(speedY) * Math.Max(1, speed * 3 / 5);
            lblSpeed.Text = $"Speed: {speed}";
        }

        private void UpdateButtons()
        {
            btnStart.Enabled = !timer1.Enabled;
            btnStop.Enabled = timer1.Enabled;
        }

        // the window size can change -- keep the ball inside
        private void Form1_Resize(object sender, EventArgs e)
        {
            if (x + BallSize > ClientSize.Width) x = Math.Max(0, ClientSize.Width - BallSize);
            if (y + BallSize > AreaHeight) y = Math.Max(0, AreaHeight - BallSize);
            Invalidate();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();                  // stop cleanly
        }
    }
}
