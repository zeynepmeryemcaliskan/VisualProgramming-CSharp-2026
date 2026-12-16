using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudentDashboard
{
    /// <summary>
    /// GRAPHICS MODULE -- everything on panelDashboard is drawn with GDI+
    /// in the Paint event. timer1 is the heartbeat of the animations.
    /// </summary>
    public partial class Form1
    {
        // ---- state that Paint reads ----
        private decimal selectedGpa = 0;        // set by the bridge (SelectionChanged)
        private string selectedName = "";
        private float shownGpa = 0;             // animated value: moves toward selectedGpa

        private int totalStudents = 0;
        private decimal averageGpa = 0;
        private decimal topGpa = 0;
        private Dictionary<string, decimal> deptAverages = new Dictionary<string, decimal>();

        private int loadingTicks = 0;           // > 0 while the loading indicator spins
        private int spinnerAngle = 0;

        private int ballX = 20;                 // the moving graphical element
        private int ballSpeed = 4;
        private const int BallSize = 12;

        private void StartAnimation()
        {
            timer1.Interval = 30;               // about 33 frames per second
            timer1.Start();
        }

        /// <summary>
        /// Called after every READ: computes the statistics that Paint draws
        /// and starts the loading indicator.
        /// </summary>
        private void UpdateStatistics(DataTable dt)
        {
            totalStudents = dt.Rows.Count;
            decimal sum = 0;
            topGpa = 0;
            Dictionary<string, decimal> sums = new Dictionary<string, decimal>();
            Dictionary<string, int> counts = new Dictionary<string, int>();

            foreach (DataRow row in dt.Rows)
            {
                decimal gpa = row["GPA"] == DBNull.Value ? 0 : (decimal)row["GPA"];
                string dept = row["Department"] == DBNull.Value ? "-" : row["Department"].ToString();

                sum += gpa;
                if (gpa > topGpa) topGpa = gpa;

                if (!sums.ContainsKey(dept))
                {
                    sums[dept] = 0;
                    counts[dept] = 0;
                }
                sums[dept] += gpa;
                counts[dept]++;
            }

            averageGpa = totalStudents == 0 ? 0 : sum / totalStudents;

            deptAverages.Clear();
            foreach (string dept in sums.Keys)
            {
                deptAverages[dept] = sums[dept] / counts[dept];
            }

            loadingTicks = 30;                   // spin for about one second
            panelDashboard.Invalidate();
        }

        // =====================================================================
        //  TIMER -- update the positions, then ask for a repaint
        // =====================================================================
        private void timer1_Tick(object sender, EventArgs e)
        {
            // 1. moving element: bounce between the left and right walls
            ballX += ballSpeed;
            if (ballX <= 0 || ballX + BallSize >= panelDashboard.Width)
                ballSpeed = -ballSpeed;

            // 2. loading indicator
            if (loadingTicks > 0)
            {
                loadingTicks--;
                spinnerAngle = (spinnerAngle + 15) % 360;
            }

            // 3. progress bar fills smoothly toward the selected GPA
            float target = (float)selectedGpa;
            if (Math.Abs(shownGpa - target) < 0.02f)
                shownGpa = target;
            else
                shownGpa += (target - shownGpa) * 0.15f;

            panelDashboard.Invalidate();        // Invalidate does not draw -- Paint does
        }

        // =====================================================================
        //  PAINT -- draw the whole dashboard
        // =====================================================================
        private void panelDashboard_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = panelDashboard.Width;
            int h = panelDashboard.Height;

            DrawBackground(g, w, h);
            DrawStatCard(g, 20, 80, "Students", totalStudents.ToString());
            DrawStatCard(g, 180, 80, "Average GPA", averageGpa.ToString("0.00"));
            DrawStatCard(g, 340, 80, "Top GPA", topGpa.ToString("0.00"));
            DrawDepartmentChart(g, 540, 20, 330, 150);
            DrawProgressBar(g, 20, 172);
            DrawLoadingIndicator(g, 480, 168);

            // the moving element runs along the bottom strip
            using (SolidBrush ballBrush = new SolidBrush(Color.Gold))
            {
                g.FillEllipse(ballBrush, ballX, h - BallSize - 6, BallSize, BallSize);
            }
        }

        private void DrawBackground(Graphics g, int w, int h)
        {
            Rectangle area = new Rectangle(0, 0, w, h);
            using (LinearGradientBrush bg = new LinearGradientBrush(area,
                       Color.FromArgb(25, 42, 86), Color.FromArgb(20, 110, 130), LinearGradientMode.Horizontal))
            {
                g.FillRectangle(bg, area);
            }

            using (Font titleFont = new Font("Segoe UI", 16, FontStyle.Bold))
            {
                g.DrawString("Student Dashboard", titleFont, Brushes.White, 16, 10);
            }

            // bottom strip where the moving element travels
            using (SolidBrush strip = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
            {
                g.FillRectangle(strip, 0, h - BallSize - 10, w, BallSize + 8);
            }
        }

        private void DrawStatCard(Graphics g, int x, int y, string caption, string value)
        {
            using (SolidBrush card = new SolidBrush(Color.FromArgb(45, 255, 255, 255)))
            using (Pen border = new Pen(Color.FromArgb(90, 255, 255, 255)))
            using (Font captionFont = new Font("Segoe UI", 9))
            using (Font valueFont = new Font("Segoe UI", 18, FontStyle.Bold))
            {
                g.FillRectangle(card, x, y, 145, 70);
                g.DrawRectangle(border, x, y, 145, 70);
                g.DrawString(caption, captionFont, Brushes.Gainsboro, x + 10, y + 8);
                g.DrawString(value, valueFont, Brushes.White, x + 10, y + 28);
            }
        }

        /// <summary>
        /// Student statistics: average GPA per department as horizontal bars.
        /// </summary>
        private void DrawDepartmentChart(Graphics g, int x, int y, int width, int height)
        {
            using (Font titleFont = new Font("Segoe UI", 9, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 8))
            {
                g.DrawString("Average GPA by Department", titleFont, Brushes.White, x, y);

                int rowY = y + 24;
                int barMax = width - 150;
                foreach (KeyValuePair<string, decimal> d in deptAverages)
                {
                    if (rowY + 18 > y + height) break;

                    int barW = (int)(barMax * (float)(d.Value / 4.0m));
                    g.DrawString(d.Key, labelFont, Brushes.Gainsboro, x, rowY + 2);
                    g.FillRectangle(Brushes.SteelBlue, x + 110, rowY + 2, barMax, 14);
                    g.FillRectangle(d.Value < 2.0m ? Brushes.IndianRed : Brushes.MediumSeaGreen,
                        x + 110, rowY + 2, barW, 14);
                    g.DrawString(d.Value.ToString("0.00"), labelFont, Brushes.White, x + 115 + barMax, rowY + 2);
                    rowY += 22;
                }
            }
        }

        /// <summary>
        /// Graphical progress indicator: percentage in, pixels out.
        /// GPA (0-4) -> bar width in pixels; red under 2.00.
        /// </summary>
        private void DrawProgressBar(Graphics g, int x, int y)
        {
            float ratio = shownGpa / 4.0f;
            int barW = (int)(300 * ratio);

            using (Font font = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                string caption = selectedName == "" ? "Select a student" : selectedName;
                g.DrawString(caption, font, Brushes.White, x, y - 2);

                g.FillRectangle(Brushes.Gainsboro, x, y + 18, 300, 20);              // track
                g.FillRectangle(selectedGpa < 2.0m ? Brushes.IndianRed : Brushes.MediumSeaGreen,
                    x, y + 18, barW, 20);                                              // value
                g.DrawString($"GPA {shownGpa:0.00} / 4.0", font, Brushes.White, x + 310, y + 19);
            }
        }

        /// <summary>
        /// Loading indicator: a rotating arc while data is (re)loading.
        /// </summary>
        private void DrawLoadingIndicator(Graphics g, int x, int y)
        {
            using (Font font = new Font("Segoe UI", 8))
            {
                if (loadingTicks > 0)
                {
                    using (Pen track = new Pen(Color.FromArgb(70, 255, 255, 255), 4))
                    using (Pen arc = new Pen(Color.Gold, 4))
                    {
                        g.DrawEllipse(track, x, y + 14, 24, 24);
                        g.DrawArc(arc, x, y + 14, 24, 24, spinnerAngle, 100);
                    }
                    g.DrawString("Loading...", font, Brushes.White, x + 32, y + 20);
                }
                else
                {
                    g.DrawString("✓ Up to date", font, Brushes.LightGreen, x, y + 20);
                }
            }
        }
    }
}
