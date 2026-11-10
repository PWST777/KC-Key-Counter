using KC_Setup.Classes;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Controls
{
    public class CR_Slider : CR_Control {

        bool mouseDown;
        public bool mouseOnElement;
        public bool currentlySelected;

        public Color[] colors = { Color.Black, Color.White };
        public float[] points = { 0f, 1f };

        public float handlePosition = 0f;

        public int handleSize = 20;
        public int handleThickness = 3;

        public Point[] handlePoints = new Point[10];

        public float DPIScale = 1f;

        public Action<float> onSliderPositioned;
        public Action<float> onSliderMove;

        public enum ValueMode {
            ValueSelect,
            ColorSelect
        }

        public ValueMode valueMode = ValueMode.ColorSelect;

        public enum Orientation {
            Horizontal,
            Vertical
        }

        public Orientation orientation = Orientation.Horizontal;

        public CR_Slider() {
            onDPIChanged += OnDPIChanged;
        }

        public void OnDPIChanged(float DPI = 1f) {
            DPIScale = DPI;
            GetHandle(false);
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle objRectangle = new Rectangle(0, 0, Math.Max(Width - 1, 1), Math.Max(Height - 1, 1));

            // Draw Gradients
            if (valueMode == ValueMode.ColorSelect) {
                LinearGradientBrush lgb = new LinearGradientBrush(objRectangle, colors[0], colors[1], orientation == Orientation.Horizontal ? 0 : 90);

                ColorBlend cblend = new ColorBlend(colors.Length);
                cblend.Colors = colors;
                cblend.Positions = points;

                lgb.InterpolationColors = cblend;
                g.FillRectangle(lgb, objRectangle);

                lgb.Dispose();
            }

            // Draw handle
            g.DrawPolygon(Theme.Graphic.forePen, handlePoints);
            g.FillPolygon(Theme.Graphic.backBrush, handlePoints);

            // Draw border
            if(mouseOnElement) g.DrawRectangle(Theme.Graphic.forePen, objRectangle);
            else g.DrawRectangle(Theme.Graphic.forePen_35, objRectangle);
        }

        public void GetHandle(bool getMousePosition = true) {
            if (IsDisposed) return; // <- THIS NEEDS TO BE REINFORCED
            Point mousePos = GetMousePosition();
            bool horizontal = orientation == Orientation.Horizontal;

            // Handle size scaled with DPI
            int _handleSize = (int)(handleSize * DPIScale);

            int minPosition = _handleSize / 2;
            int maxPosition = (horizontal ? Width : Height) - _handleSize / 2;
            int totalSpace = maxPosition - minPosition;

            // Get position based on orientation
            int absoultePosition;
            if (getMousePosition) { absoultePosition = horizontal ? mousePos.X : mousePos.Y; }
            else { absoultePosition = (int)(handlePosition * (totalSpace + _handleSize));  }

            // Clamp
            if (absoultePosition < minPosition) absoultePosition = minPosition;
            else if (absoultePosition > maxPosition) absoultePosition = maxPosition;

            // Get handle rectangle
            Point handle_cornerPosition;
            Size handle_size;

            if (horizontal) { handle_cornerPosition = new Point(absoultePosition - _handleSize / 2, 0); handle_size = new Size(_handleSize, Height); }
            else { handle_cornerPosition = new Point(0, absoultePosition - _handleSize / 2); handle_size = new Size(Width, _handleSize); }

            // Outer points
            handlePoints[0] = handle_cornerPosition; // Top left
            handlePoints[1] = new Point(handle_cornerPosition.X + handle_size.Width - 1, handle_cornerPosition.Y); // Top right
            handlePoints[2] = new Point(handle_cornerPosition.X + handle_size.Width - 1, handle_cornerPosition.Y + handle_size.Height - 1); // Bottom right
            handlePoints[3] = new Point(handle_cornerPosition.X, handle_cornerPosition.Y + handle_size.Height - 1); // Bottom left
            handlePoints[4] = handle_cornerPosition; // Top left (again)

            // Handle thickness scaled with DPI
            int _handleThickness = (int)(handleThickness * (DPIScale + 0.17f));

            // Inner points
            handlePoints[5] = new Point(handle_cornerPosition.X + _handleThickness, handle_cornerPosition.Y + _handleThickness); // Top left
            handlePoints[6] = new Point(handle_cornerPosition.X + handle_size.Width - _handleThickness - 1, handle_cornerPosition.Y + _handleThickness); // Top right
            handlePoints[7] = new Point(handle_cornerPosition.X + handle_size.Width - _handleThickness - 1, handle_cornerPosition.Y + handle_size.Height - _handleThickness - 1); // Bottom right
            handlePoints[8] = new Point(handle_cornerPosition.X + _handleThickness, handle_cornerPosition.Y + handle_size.Height - _handleThickness - 1); // Bottom left
            handlePoints[9] = new Point(handle_cornerPosition.X + _handleThickness, handle_cornerPosition.Y + _handleThickness); // Top left (again)

            // Get the normalized value
            if (getMousePosition) {
                if(horizontal) handlePosition = (float)handle_cornerPosition.X / totalSpace;
                else handlePosition = (float)handle_cornerPosition.Y / totalSpace;
            }

            if(getMousePosition) onSliderMove?.Invoke(handlePosition);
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
            mouseDown = false;
            CursorManage.ChangeMouse(CursorManage.CursorStates.Default);
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e) {
            base.OnMouseDown(e);
            mouseDown = true;
        }

        protected override void OnMouseUp(MouseEventArgs e) {
            base.OnMouseUp(e);
            mouseDown = false;
            if(mouseOnElement) UpdateHandlePosition();
            onSliderPositioned?.Invoke(handlePosition);
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);
            if(mouseOnElement && mouseDown) {
                UpdateHandlePosition();
            }
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);
            UpdateHandlePosition(false);
        }

        public Point GetMousePosition() {
            return PointToClient(Cursor.Position); // <- ISSUE
        }

        public void UpdateHandlePosition(bool fromMousePosition = true) {
            GetHandle(fromMousePosition);
            Invalidate();
        }

        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
        }
    }
}
