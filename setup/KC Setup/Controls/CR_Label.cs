using KC_Setup.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Controls
{
    public class CR_Label : CR_Control {

        string _content;
        public Action ContentChanged;

        [DefaultValue("")]
        public string Content {
            get => _content;
            set {
                _content = value;
                Invalidate();
            }
        }

        public bool useCustomStyle = false;

        public Color textColor = Theme.ColorScheme.ForeColor;
        public Theme.Fonts.FontSelection font = Theme.Fonts.FontSelection.main_12;

        public bool autoSize = true;

        public CR_Label() {
            StartFunctions();
        }

        public CR_Label(string text) {
            Content = text;
            StartFunctions();
        }

        public void StartFunctions() {
            Size = new Size(1, 1);
            ContentChanged += Invalidate;

            onDPIChanged += OnDPIChanged;

            // Transparent background !!!
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public void OnDPIChanged(float DPI) {
            Size = new Size(1, 1);
            Invalidate();
        }

        public void ChangeFont(Theme.Fonts.FontSelection _font) {
            font = _font; Invalidate();
        }

        public void ChangeColor(Color _color) {
            textColor = _color; Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Point stringPoint = new Point(0, 0);
            using (Font _font = Theme.Fonts.GetFontUsingSelection(font)) {
                if (!useCustomStyle) { g.DrawString(Content, _font, Theme.Graphic.foreBrush, stringPoint); } // Actual string drawing
                else {
                    using (SolidBrush sb = new SolidBrush(textColor)) {
                        g.DrawString(Content, _font, Theme.Graphic.foreBrush, stringPoint);
                    }
                }

                SizeF stringSize = g.MeasureString(Content, _font);
                ResizeElement(stringSize); // Auto-size
            }
        }

        public void ResizeElement(SizeF size) {
            Size = new Size((int)size.Width, (int)size.Height);
        }
    }
}
