using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HouseScene
{
    public partial class Form1 : Form
    {
        // the car's position and speed -- changed by the Timer, read by Paint
        int carX = -160;
        int carSpeed = 4;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;          // frames switch cleanly, no flicker
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 30;           // about 33 frames per second
            timer1.Start();
        }

        // Timer Tick -> update -> Invalidate() -> Paint draws the new frame
        private void timer1_Tick(object sender, EventArgs e)
        {
            carX += carSpeed;

            // when the car leaves on the right, it enters again from the left
            if (carX > ClientSize.Width)
                carX = -160;

            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawSky(g);
            DrawSun(g);
            DrawGround(g);
            DrawHouse(g);
            DrawTree(g);
            DrawRoad(g);
            DrawCar(g, carX, 380);
        }

        private void DrawSky(Graphics g)
        {
            g.FillRectangle(Brushes.LightSkyBlue, 0, 0, ClientSize.Width, 330);

            // a cloud: three overlapping ellipses
            g.FillEllipse(Brushes.White, 380, 50, 70, 40);
            g.FillEllipse(Brushes.White, 410, 35, 70, 50);
            g.FillEllipse(Brushes.White, 450, 50, 70, 40);
        }

        // sun -- FillEllipse + rays with DrawLine
        private void DrawSun(Graphics g)
        {
            int cx = 690, cy = 80, r = 40;

            using (Pen rayPen = new Pen(Color.Orange, 3))
            {
                for (int angle = 0; angle < 360; angle += 30)
                {
                    double rad = angle * Math.PI / 180;
                    float x1 = cx + (float)Math.Cos(rad) * (r + 8);
                    float y1 = cy + (float)Math.Sin(rad) * (r + 8);
                    float x2 = cx + (float)Math.Cos(rad) * (r + 25);
                    float y2 = cy + (float)Math.Sin(rad) * (r + 25);
                    g.DrawLine(rayPen, x1, y1, x2, y2);
                }
            }
            g.FillEllipse(Brushes.Gold, cx - r, cy - r, 2 * r, 2 * r);
        }

        // ground -- FillRectangle
        private void DrawGround(Graphics g)
        {
            g.FillRectangle(Brushes.YellowGreen, 0, 330, ClientSize.Width, ClientSize.Height - 330);
        }

        private void DrawHouse(Graphics g)
        {
            // house body -- FillRectangle + DrawRectangle (fill first, outline second)
            g.FillRectangle(Brushes.BurlyWood, 120, 200, 200, 130);
            using (Pen outline = new Pen(Color.SaddleBrown, 3))
            {
                g.DrawRectangle(outline, 120, 200, 200, 130);

                // roof -- filled triangle, then two DrawLine strokes
                Point[] roof = { new Point(105, 200), new Point(220, 120), new Point(335, 200) };
                g.FillPolygon(Brushes.Firebrick, roof);
                g.DrawLine(outline, 105, 200, 220, 120);
                g.DrawLine(outline, 220, 120, 335, 200);
            }

            // door -- FillRectangle
            g.FillRectangle(Brushes.SaddleBrown, 195, 260, 50, 70);
            g.FillEllipse(Brushes.Gold, 235, 292, 6, 6);           // door knob

            // windows -- DrawRectangle (with a light fill and a cross)
            using (Pen frame = new Pen(Color.White, 3))
            {
                DrawWindow(g, frame, 140, 225);
                DrawWindow(g, frame, 260, 225);
            }
        }

        private void DrawWindow(Graphics g, Pen frame, int x, int y)
        {
            g.FillRectangle(Brushes.LightCyan, x, y, 40, 35);
            g.DrawRectangle(frame, x, y, 40, 35);
            g.DrawLine(frame, x + 20, y, x + 20, y + 35);
            g.DrawLine(frame, x, y + 17, x + 40, y + 17);
        }

        private void DrawTree(Graphics g)
        {
            g.FillRectangle(Brushes.Sienna, 480, 250, 24, 80);       // trunk
            g.FillEllipse(Brushes.ForestGreen, 440, 170, 105, 100);  // leaves
            g.FillEllipse(Brushes.Green, 455, 150, 75, 70);
        }

        private void DrawRoad(Graphics g)
        {
            g.FillRectangle(Brushes.DimGray, 0, 370, ClientSize.Width, 80);

            // lane marking -- a dashed pen
            using (Pen lane = new Pen(Color.White, 4))
            {
                lane.DashStyle = DashStyle.Dash;
                g.DrawLine(lane, 0, 410, ClientSize.Width, 410);
            }
        }

        /// <summary>
        /// Draws the car with its top-left corner at (x, y).
        /// </summary>
        private void DrawCar(Graphics g, int x, int y)
        {
            // cabin and body
            g.FillRectangle(Brushes.Crimson, x + 30, y, 75, 28);
            g.FillRectangle(Brushes.Crimson, x, y + 25, 140, 32);

            // windows
            g.FillRectangle(Brushes.LightBlue, x + 37, y + 5, 28, 18);
            g.FillRectangle(Brushes.LightBlue, x + 70, y + 5, 28, 18);

            // head light
            g.FillEllipse(Brushes.Yellow, x + 128, y + 32, 10, 10);

            // wheels
            g.FillEllipse(Brushes.Black, x + 15, y + 45, 28, 28);
            g.FillEllipse(Brushes.Black, x + 97, y + 45, 28, 28);
            g.FillEllipse(Brushes.Silver, x + 23, y + 53, 12, 12);
            g.FillEllipse(Brushes.Silver, x + 105, y + 53, 12, 12);
        }
    }
}
