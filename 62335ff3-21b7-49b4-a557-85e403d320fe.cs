using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsDrawingApp
{
    public partial class MainForm : Form
    {
        private Bitmap canvas;
        private Graphics graphics;
        private bool drawing = false;
        private Point startPoint;
        private Pen currentPen = new Pen(Color.Black, 2);
        private string currentTool = "Çizgi";

        public MainForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            canvas = new Bitmap(600, 300);
            graphics = Graphics.FromImage(canvas);
            graphics.Clear(Color.White);
            pictureBox.Image = canvas;
        }

        private void pictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                drawing = true;
                startPoint = e.Location;
            }
        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (drawing && currentTool == "Çizgi")
            {
                graphics.DrawLine(currentPen, startPoint, e.Location);
                startPoint = e.Location;
                pictureBox.Invalidate();
            }
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (drawing)
            {
                if (currentTool == "Dörtgen")
                {
                    Rectangle rect = new Rectangle(
                        Math.Min(startPoint.X, e.X),
                        Math.Min(startPoint.Y, e.Y),
                        Math.Abs(startPoint.X - e.X),
                        Math.Abs(startPoint.Y - e.Y));
                    graphics.DrawRectangle(currentPen, rect);
                }
                // Diğer şekiller eklenecek
                drawing = false;
                pictureBox.Invalidate();
            }
        }
    }
}
