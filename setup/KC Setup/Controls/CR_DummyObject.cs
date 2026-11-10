using KC_Setup.Classes;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Controls
{
    public class CR_DummyObject : CR_Control {

        // This object is only used for the custom color preview, looks like a menuStrip but doesn't do anything :3
        
        public Color backColor;
        public Color foreColor;

        public float DPIScale = 1f;

        public CR_DummyObject() {
            onDPIChanged += ChangeDPIScale;
        }

        public void ChangeDPIScale(float scale) {
            DPIScale = scale;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            int unitSize = (int)(21 * DPIScale);

            // Repeated use objects
            Pen forePen = new Pen(foreColor, Theme.Graphic.outlineSize);
            Pen forePen_35 = new Pen(Color.FromArgb(100, foreColor), Theme.Graphic.outlineSize);
            SolidBrush back_35 = new SolidBrush(Color.FromArgb(100, backColor));
            LinearGradientBrush horizontal_200 = new LinearGradientBrush(new PointF(0, 0), new PointF(200 * DPIScale, 0), backColor, foreColor);
            LinearGradientBrush vertical_50 = new LinearGradientBrush(new PointF(0, 0), new PointF(0, 50 * DPIScale), backColor, foreColor);
            LinearGradientBrush vertical_200 = new LinearGradientBrush(new PointF(0, 0), new PointF(0, 200 * DPIScale), backColor, foreColor);

            // Top menu strip
            Rectangle topBounds = new Rectangle(0, 0, Width, unitSize);
            g.FillRectangle(horizontal_200, topBounds);
            g.DrawLine(forePen, new Point(0, unitSize), new Point(Width, unitSize));

            // File Button
            int stringlen = TextRenderer.MeasureText("File", Theme.Fonts.mainFont_10).Width;
            Rectangle container = new Rectangle(2, 2, stringlen + 2, (unitSize - 4));
            g.FillRectangle(vertical_50, container);
            g.DrawRectangle(forePen, container);
            TextRenderer.DrawText(g, "File", Theme.Fonts.mainFont_10, new Point(3, 3), foreColor);

            // Tool strip body
            Rectangle toolStripBounds = new Rectangle(0, unitSize, Width, Height);
            g.FillRectangle(vertical_200, toolStripBounds);
            g.DrawRectangle(forePen, toolStripBounds);

            // Tool strip options
            string[] options = { "New", "Open", "Save", "Save as" };
            int selectedOption = 1;

            for(int i = 0; i < options.Length; i++) {
                Rectangle toolStripOption = new Rectangle(2, (unitSize + 2) + (unitSize * i), Width, (unitSize - 2));
                bool selected = i == selectedOption;

                g.FillRectangle(horizontal_200, toolStripOption);

                if(selected) {
                    g.DrawRectangle(forePen, toolStripOption);
                } else {
                    g.FillRectangle(back_35, toolStripOption);
                    g.DrawRectangle(forePen_35, toolStripOption);
                }

                TextRenderer.DrawText(g, options[i], Theme.Fonts.mainFont_10, new Point(4, (unitSize + 4) + (unitSize * i)), foreColor);
            }

            // Dispose repeated use objects
            forePen.Dispose();
            forePen_35.Dispose();
            back_35.Dispose();
            horizontal_200.Dispose();
            vertical_50.Dispose();
            vertical_200.Dispose();
        }

    }
}
