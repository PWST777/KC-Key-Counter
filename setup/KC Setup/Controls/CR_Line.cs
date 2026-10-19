using KC_Setup.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Controls
{
    public class CR_Line : Control {

        public Pen pen = Theme.Graphic.forePen;
        public float thickness = Theme.Graphic.forePen.Width;

        public PointF[] points = new PointF[1];
        public bool connected;

        int offset = 0;

        public CR_Line() {
            StartFunctions(); 
        }

        public CR_Line(params PointF[] _points) {
            points = _points;
            StartFunctions(); 
        }

        public void ChangePoints(params PointF[] _points) {
            points = _points;
            CalculateBounds();
            Invalidate();
        }

        public void ChangePen(Pen _pen) {
            pen = _pen;
            thickness = _pen.Width;
            CalculateBounds();
            Invalidate();
        }

        public void StartFunctions() {
            DoubleBuffered = true;
            Size = new Size(1, 1);
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            if (points.Length < 2) return;

            if(connected) { // If connected draw points as a polygon
                g.DrawPolygon(pen, points);
            } else { // If not connected draw points as lines
                try {
                    g.DrawLines(pen, points);
                } catch { // When the theme is changed, pen (being forePen) becomes invalid so this is the best backup system ig 3:
                    g.DrawLines(Theme.Graphic.forePen, points);
                }
            }
        }

        public void CalculateBounds() {
            if (points.Length < 2) return;

            float maxX = 0;
            float maxY = 0;

            for(int i = 0; i < points.Length; i++) {
                // Remove old offset
                points[i].X -= offset;
                points[i].Y -= offset;
                Location = new Point(Location.X - offset, Location.Y - offset);

                // Offset all points so they don't get clipped by insuficient space
                points[i].X += thickness;
                points[i].Y += thickness;

                // Get max size neccesary
                if (points[i].X > maxX) maxX = points[i].X;
                if (points[i].Y > maxY) maxY = points[i].Y;

                // Offset location
                Location = new Point(Location.X + offset, Location.Y + offset);
            }

            // On next draw / bound calculation - remove the previous offset for the new one
            offset = (int)Math.Ceiling(thickness);

            // New size (float with ceiling rounding )
            int sizeX = (int)Math.Ceiling(maxX) + offset;
            int sizeY = (int)Math.Ceiling(maxY) + offset;

            Size = new Size(sizeX, sizeY);
        }
    }
}
