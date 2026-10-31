using KC_Setup.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Controls
{
    public class CR_Line : CR_Control {

        public Pen pen = Theme.Graphic.forePen;
        public float thickness = Theme.Graphic.forePen.Width;

        public PointF[] points = new PointF[1];
        public PointF[] pointsDraw = new PointF[1];
        public bool connected;

        int offset = 0;

        public float DPIScale = 1f;

        public CR_Line() {
            StartFunctions(); 
        }

        public CR_Line(params PointF[] _points) {
            ChangePoints(_points);
            StartFunctions(); 
        }

        public void ChangePoints(params PointF[] _points) {
            // You need manual assignment otherwise the arrays r gonna point back to the same chunk of memory
            int length = _points.Length;
            points = new PointF[length];
            pointsDraw = new PointF[length];

            for (int i = 0; i < _points.Length; i++) {
                points[i] = _points[i];
                pointsDraw[i] = _points[i];
            }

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
            Size = new Size(1, 1);

            onDPIChanged += ChangeDPIScale;
        }

        public void ChangeDPIScale(float DPI = 1f) {
            DPIScale = DPI;
            CalculateBounds();
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            if (points.Length < 2) return;

            if(connected) { // If connected draw points as a polygon
                g.DrawPolygon(pen, pointsDraw);
            } else { // If not connected draw points as lines
                try {
                    g.DrawLines(pen, pointsDraw);
                } catch { // When the theme is changed, pen (being forePen) becomes invalid so this is the best backup system ig 3:
                    g.DrawLines(Theme.Graphic.forePen, pointsDraw);
                }
            }
        }

        public void CalculateBounds() {
            if (points.Length < 2) return;

            float maxX = 0;
            float maxY = 0;

            Location = new Point(Location.X - offset, Location.Y - offset);

            for (int i = 0; i < points.Length; i++) {

                // Add DPI Scale
                PointF current = new PointF(points[i].X * DPIScale, points[i].Y * DPIScale);

                // Remove old offset
                current.X -= offset;
                current.Y -= offset;

                // Offset all points so they don't get clipped by insuficient space
                current.X += thickness;
                current.Y += thickness;

                // Get max size neccesary
                if (current.X > maxX) maxX = current.X;
                if (current.Y > maxY) maxY = current.Y;

                pointsDraw[i] = current;
            }

            // Offset location
            Location = new Point(Location.X + offset, Location.Y + offset);

            // On next draw / bound calculation - remove the previous offset for the new one
            offset = (int)Math.Ceiling(thickness);

            // New size (float with ceiling rounding )
            int sizeX = (int)Math.Ceiling(maxX) + offset;
            int sizeY = (int)Math.Ceiling(maxY) + offset;

            Size = new Size(sizeX, sizeY);
        }
    }
}
