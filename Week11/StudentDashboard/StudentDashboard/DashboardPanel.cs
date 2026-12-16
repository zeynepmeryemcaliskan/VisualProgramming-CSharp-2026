using System.Windows.Forms;

namespace StudentDashboard
{
    /// <summary>
    /// A Panel used as a drawing surface. DoubleBuffered is protected in Panel,
    /// so it is switched on here: frames switch cleanly, without flicker.
    /// </summary>
    public class DashboardPanel : Panel
    {
        public DashboardPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;     // repaint the whole panel when its size changes
        }
    }
}
