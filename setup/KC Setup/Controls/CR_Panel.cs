using KC_Setup.Classes;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static KC_Setup.Classes.Theme;

namespace KC_Setup.Controls
{
    public class CR_Panel : CR_Control {

        public string label;

        public bool drawBackground = false;

        public bool UseCustomColorScheme = false;
        public Color Custom_BackColor = Color.FromArgb(20, 10, 0);
        public Color Custom_ForeColor = Color.Orange;

        public float DPIScale = 1f;

        public CR_Panel() {
            InitialFunctions();
        }

        public CR_Panel(string _label) {
            label = _label;
            InitialFunctions();
        }

        public void InitialFunctions() {
            onDPIChanged += OnDPIChanged;
        }

        public void OnDPIChanged(float DPI = 1f) {
            DPIScale = DPI;
            Invalidate();
            foreach (CR_Control control in Controls) {
                control.Invalidate();

                // Update screen DPI
                control.UpdateDPIScale();
            }
        }
        
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Draw body + outline
            float gapSize = TextRenderer.MeasureText(label, Theme.Fonts.mainFont_10).Width;
            Rectangle bounds = new Rectangle(0, 8, Width - 1, Height - 9);

            if(UseCustomColorScheme) { // Custom color scheme
                if (drawBackground) {
                    using (SolidBrush sb = new SolidBrush(Custom_BackColor))
                        g.FillRectangle(sb, new Rectangle(0, 0, Width, Height));
                }

                using (LinearGradientBrush lgb = new LinearGradientBrush(new Point(0, 0), new Point(0, 600), Custom_BackColor, Custom_ForeColor))
                    g.FillRectangle(lgb, bounds);

                using (Pen pen = new Pen(Custom_ForeColor, Theme.Graphic.outlineSize))
                    g.DrawRectangle(pen, bounds);
            } else {
                if (drawBackground) { g.FillRectangle(Theme.Graphic.foreBrush, new Rectangle(0, 0, Width, Height)); }

                g.FillRectangle(Theme.Gradients.vertical_600, bounds);
                g.DrawRectangle(Theme.Graphic.forePen, bounds);
            }

            if(!string.IsNullOrEmpty(label)) {
                // Draw the gap in the outline for the upcoming text label
                Point p1 = new Point(8, 8);
                Point p2 = new Point(12 + (int)gapSize, 8);

                if (UseCustomColorScheme) { // Custom color scheme
                    using (Pen pen = new Pen(Custom_BackColor, Theme.Graphic.outlineSize))
                        g.DrawLine(pen, p1, p2);
                } else {
                    g.DrawLine(Theme.Graphic.backPen, p1, p2);
                }

                // Draw label
                if (UseCustomColorScheme) { // Custom color scheme
                    TextRenderer.DrawText(g, label, Theme.Fonts.mainFont_10, new Point(10, 0), Custom_ForeColor);
                } else {
                    TextRenderer.DrawText(g, label, Theme.Fonts.mainFont_10, new Point(10, 0), Theme.ColorScheme.ForeColor);
                }
            }
        }

    }
}
