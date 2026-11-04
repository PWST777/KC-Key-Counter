using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Text;
using System.Threading.Tasks;
using KC_Setup.Classes;

namespace KC_Setup.Controls
{
    public class CR_ColorButton : CR_Control {

        public bool mouseOnElement;

        public Color objectColor = Color.Pink;

        public Padding contentPadding = new Padding(4);

        public Action onClick;

        public CR_ColorButton() {
            //
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw Button body
            Rectangle current_rect = new Rectangle(0, 0, Width - 1, Height - 1);

            if (mouseOnElement) { // Hovering over element
                g.FillRectangle(Theme.Gradients.vertical_50, current_rect);
                g.DrawRectangle(Theme.Graphic.forePen, current_rect);
            } else { // Not hovering over element
                g.FillRectangle(Theme.Gradients.vertical_50, current_rect);
                g.FillRectangle(Theme.Graphic.backBrush_35, current_rect);
                g.DrawRectangle(Theme.Graphic.forePen_35, current_rect);
            }

            // Draw color section
            Rectangle color_rect = Theme.rectangleW_Padding(current_rect, contentPadding);

            using (SolidBrush objFill = new SolidBrush(objectColor))
                g.FillRectangle(objFill, color_rect);

            g.DrawRectangle(Theme.Graphic.forePen, color_rect);
        }

        protected override void OnMouseEnter(EventArgs e) {
            base.OnMouseEnter(e);
            mouseOnElement = true;
            CursorManage.ChangeMouse(CursorManage.CursorStates.Hovering_Click);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e) {
            base.OnMouseLeave(e);
            mouseOnElement = false;
            CursorManage.ChangeMouse(CursorManage.CursorStates.Default);
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e);
            onClick?.Invoke();
        }


    }
}
