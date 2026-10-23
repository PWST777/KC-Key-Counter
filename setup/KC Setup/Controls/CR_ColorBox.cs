using KC_Setup.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Controls
{
    public class CR_ColorBox : CR_Control {

        public Rectangle area1;
        public Rectangle? area2;

        public Color color1;
        public Color? color2;

        public enum DisplayMode {
            SingleColor,
            Two_Colors_Vertical,
            Two_Colors_Horizontal
        }


        [DefaultValue(DisplayMode.Two_Colors_Vertical)]
        public DisplayMode mode {
            get { return _mode; }
            set {
                _mode = value;
                RecalculateRectangleArea();
            }
        }

        DisplayMode _mode;

        public CR_ColorBox() {
            DoubleBuffered = true;
            onDPIChanged += RecalculateRectangleArea;
        }

        public void SetColors(Color _color1, Color? _color2) {
            color1 = _color1; color2 = _color2 ??= _color2;
        }

        public void RecalculateRectangleArea(float DPI = 1f) {
            switch(mode) {
                case DisplayMode.SingleColor: area1 = new Rectangle(0, 0, Width, Height); area2 = null; break;
                case DisplayMode.Two_Colors_Vertical: { // 2 Colors on top of each other vertically
                    int halfHeight = Height / 2;
                    area1 = new Rectangle(0, 0, Width, halfHeight);
                    area2 = new Rectangle(0, halfHeight, Width, halfHeight); break;
                }
                case DisplayMode.Two_Colors_Horizontal: { // 2 Colors on top of each other vertically
                    int halfWidth = Width / 2;
                    area1 = new Rectangle(0, 0, halfWidth, Height);
                    area2 = new Rectangle(halfWidth, 0, halfWidth, Height); break;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Color 1
            using (SolidBrush c1_brush = new SolidBrush(color1)) {
                g.FillRectangle(c1_brush, area1);
            }

            // Color 2
            if (area2 == null) return;
            using(SolidBrush c2_brush = new SolidBrush(color2 ?? Color.White)) {
                g.FillRectangle(c2_brush, (Rectangle)area2);
            }

            // Stroke
            Rectangle strokeBounds = new Rectangle(0, 0, Width - 1, Height - 1);
            g.DrawRectangle(Theme.Graphic.forePen, strokeBounds);
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);
            RecalculateRectangleArea();
            Invalidate();
        }
            
    }
}
