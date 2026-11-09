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
    public class CR_MenuStrip : CR_Control {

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
        public AdvancedForm controlForm;

        public List<Option> options = new List<Option>();
        public Option? hoveredElement = null;

        public int spaceWidth = 0;
        public Padding padding = new Padding(1, 1, 1, 3);

        public float DPIScale = 1f;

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
            option._DPIScale = DPIScale;
            option.OptionAdd();
            options.Add(option);
            option.InitOpenToolStrip();
        }
        
        public class Option {
            public string Content;
            public Rectangle Area;
            public int startX;
            public int WidthArea;
            public PointF TextPosition;
            public CR_ToolStrip openToolStrip;
            public int OpenToolStripLength = 200;

            public int ID_in_list;
            public float _DPIScale = 1f;

            private readonly CR_MenuStrip parentRef;

            public Option(CR_MenuStrip parent, string content) {
                parentRef = parent;
                Content = content;
            }

            public void OptionAdd() {
                foreach(Option option in parentRef.options) {
                    if (option != this) {
                        ID_in_list++; // Get index of the order of the elements
                    }
                }
                CalculateStartX();
                CalculateArea();
            }

            public void CalculateStartX() {
                startX = 0;
                for (int i = 0; i < ID_in_list; i++) {
                    startX += parentRef.options[i].WidthArea + parentRef.spaceWidth;
                }
            }

            public void CalculateArea() {
                using (Bitmap bmp = new Bitmap(1, 1)) {
                    using (Graphics g = Graphics.FromImage(bmp)) {
                        SizeF size = g.MeasureString(Content, Theme.Fonts.mainFont_10);

                        int xPadding = (int)(6 * _DPIScale) - 3;

                        int sWidth = (int)size.Width + (xPadding * 2); // Add 3px of padding on each side
                        Area = new Rectangle(startX, 0, sWidth + startX, parentRef.Height);
                        WidthArea = sWidth;
                        SizeF size_padded = size;
                        size_padded.Height -= parentRef.padding.Top - parentRef.padding.Bottom; // Change height for text padding
                        TextPosition = new PointF(xPadding + 1, (parentRef.Height - size_padded.Height + 1) / 2f); // 3px for padding (+1 for rounding)
                    }
                }
            }

            // Make sure this is called after the element is positioned in place
            public void InitOpenToolStrip() {
                openToolStrip = new CR_ToolStrip(parentRef.controlForm);
                Classes.ToolStripManager.AddToolStrip(ref openToolStrip, parentRef.controlForm);
                parentRef.controlForm.Controls.Add(openToolStrip);
                openToolStrip.BringToFront();

                CalculateExpandSectionParams();

                openToolStrip.Visible = false;
                openToolStrip.Enabled = false;
            }

            public void CalculateExpandSectionParams() {
                if (openToolStrip == null) return;

                int xPos = (int)(Area.X / _DPIScale) + parentRef.CR_Location.X;
                int yPos = (int)(Area.Height / _DPIScale);

                // OpenToolStripLength with DPI scaling
                int _OpenToolStripLength = (int)(OpenToolStripLength * _DPIScale);

                bool fitsOnScreen = parentRef.controlForm.CR_Size.Width - xPos > _OpenToolStripLength;

                if (!fitsOnScreen) xPos -= _OpenToolStripLength - Area.Width + Area.X;

                openToolStrip.CR_Location = new Point(xPos, yPos);

                openToolStrip.CR_Size = new Size(OpenToolStripLength, openToolStrip.CR_Size.Height);

                openToolStrip.BasicAreaLength = OpenToolStripLength;

                openToolStrip.DestroyOnHide = false;

                openToolStrip.OnDPIChanged(_DPIScale);
            }
        }

        public CR_MenuStrip(AdvancedForm parent) {
            controlForm = parent;
            InitialFunctions();
        }

        public CR_MenuStrip(AdvancedForm parent, List<string> optionList) {
            controlForm = parent;
            InitialFunctions();
            ChangeOptions(optionList);
        }

        public void InitialFunctions() {
            onDPIChanged += OnDPIChanged;
        }

        public void OnDPIChanged(float DPI = 1f) {
            DPIScale = DPI;
            foreach(Option op in options) {
                op._DPIScale = DPIScale;
                op.CalculateStartX();
                op.CalculateArea();
                op.CalculateExpandSectionParams();
            }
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
                CursorManage.ChangeMouse(CursorManage.CursorStates.Hovering_Click);
                Invalidate();
            }

            if (newHoveredElement == null) CursorManage.ChangeMouse(CursorManage.CursorStates.Default);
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
            CursorManage.ChangeMouse(CursorManage.CursorStates.Default);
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
