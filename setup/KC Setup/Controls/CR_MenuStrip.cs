using KC_Setup.Classes;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Controls
{
    public class CR_MenuStrip : Control
    {

        // Variables uses to drag around the window on hold and drag on this object
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern int SendMessage(
            nint hWnd,
            int Msg,
            int wParam,
            int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;


        bool mouseOnElement = false;
        public Form controlForm;

        public List<Option> options = new List<Option>();
        public Option? hoveredElement = null;

        public int spaceWidth = 0;
        public Padding padding = new Padding(1, 1, 1, 3);

        public void ChangeOptions(List<string> optionList) {
            ClearOptions();
            foreach (string option in optionList) {
                AddOption(option);
            }
        }

        public void ClearOptions() {
            options.Clear();
        }

        public void AddOption(string content, int elementLength = 200) {
            Option option = new Option(this, content);
            option.OpenToolStripLength = elementLength;
            option.OptionAdd();
            options.Add(option);
            option.InitOpenToolStrip();
        }
        
        public class Option {
            public string Content;
            public Rectangle Area;
            int startX;
            public int WidthArea;
            public PointF TextPosition;
            public CR_ToolStrip openToolStrip;
            public int OpenToolStripLength = 200;

            private readonly CR_MenuStrip parentRef;

            public Option(CR_MenuStrip parent, string content) {
                parentRef = parent;
                Content = content;
            }

            public void OptionAdd() {
                foreach(Option option in parentRef.options) {
                    if (option != this) {
                        startX += option.WidthArea + parentRef.spaceWidth;
                    }
                }
                CalculateArea();
            }

            public void CalculateArea() {
                using (Bitmap bmp = new Bitmap(1, 1)) {
                    using (Graphics g = Graphics.FromImage(bmp)) {
                        SizeF size = g.MeasureString(Content, Theme.Fonts.mainFont_10);
                        int sWidth = (int)size.Width + 6; // Add 3px of padding on each side
                        Area = new Rectangle(startX, 0, sWidth + startX, parentRef.Height);
                        WidthArea = sWidth;
                        SizeF size_padded = size;
                        size_padded.Height -= parentRef.padding.Top - parentRef.padding.Bottom; // Change height for text padding
                        TextPosition = new PointF(4, (parentRef.Height - size_padded.Height + 1) / 2f); // 3px for padding (+1 for rounding)
                    }
                }
            }

            // Make sure this is called after the element is positioned in place
            public void InitOpenToolStrip() {
                openToolStrip = new CR_ToolStrip(parentRef.controlForm);
                Classes.ToolStripManager.AddToolStrip(ref openToolStrip, parentRef.controlForm);
                parentRef.controlForm.Controls.Add(openToolStrip);
                openToolStrip.BringToFront();

                int xPos = Area.X + parentRef.Location.X;
                int yPos = Area.Y + Area.Height;

                bool fitsOnScreen = parentRef.controlForm.Width - xPos > OpenToolStripLength;

                if (!fitsOnScreen) xPos -= OpenToolStripLength - Area.Width + Area.X;

                openToolStrip.Location = new Point(xPos, yPos);

                openToolStrip.Size = new Size(OpenToolStripLength, 2);

                openToolStrip.DestroyOnHide = false;

                openToolStrip.Visible = false;
                openToolStrip.Enabled = false;
            }
        }

        public CR_MenuStrip(Form parent) {
            controlForm = parent;
            DoubleBuffered = true;
        }

        public CR_MenuStrip(Form parent, List<string> optionList) {
            controlForm = parent;
            DoubleBuffered = true;
            ChangeOptions(optionList);
        }

        protected override void OnPaint(PaintEventArgs e) {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Background
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            g.FillRectangle(Theme.Gradients.horizontal_1920, rect);

            // Fore color line at the bottom
            PointF pointStart = new PointF(0, Size.Height - Theme.Graphic.outlineSize);
            PointF pointEnd = new PointF(Size.Width - 1, Size.Height - Theme.Graphic.outlineSize);
            g.DrawLine(Theme.Graphic.forePen, pointStart, pointEnd);

            // Draw the elements
            foreach(Option option in options) {
                Rectangle current_rect = Theme.rectangleW_Padding(option.Area, padding);

                if (option == hoveredElement) { // Hovering over element
                    g.FillRectangle(Theme.Gradients.vertical_50, current_rect);
                    g.DrawRectangle(Theme.Graphic.forePen, current_rect);
                } else { // Not hovering over element
                    g.FillRectangle(Theme.Graphic.backBrush_35, current_rect);
                    g.DrawRectangle(Theme.Graphic.forePen_35, current_rect);
                }

                PointF textPositionAbsolute = new PointF(option.Area.X + option.TextPosition.X, option.TextPosition.Y);
                g.DrawString(option.Content, Theme.Fonts.mainFont_10, Theme.Graphic.foreBrush, textPositionAbsolute);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);

            Option? newHoveredElement = null;

            foreach (Option option in options) {
                Rectangle current_rect = Theme.rectangleW_Padding(option.Area, padding);
                if (current_rect.Contains(e.Location)) {
                    newHoveredElement = option;
                    break;
                }
            }

            if (newHoveredElement != hoveredElement) {
                hoveredElement = newHoveredElement;
                Invalidate();
            }
        }

        public void OpenToolStrip(Option obj) {
            obj.openToolStrip.ShowToolStrip();
        }

        protected override void OnMouseEnter(EventArgs e) {
            base.OnMouseEnter(e);
            mouseOnElement = true;
        }

        protected override void OnMouseLeave(EventArgs e) {
            base.OnMouseLeave(e);
            hoveredElement = null;
            mouseOnElement = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e) {
            base.OnMouseDown(e);

            if (e.Button != MouseButtons.Left) return;

            if (hoveredElement != null) return;

            ReleaseCapture();
            SendMessage(FindForm().Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }

        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e);
            if(hoveredElement != null) {
                OpenToolStrip(hoveredElement);
            }
        }
    }
}
