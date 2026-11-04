using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using KC_Setup.Classes;

namespace KC_Setup.Controls
{
    public class CR_Button : CR_Control
    {

        public bool mouseOnElement;

        public enum ButtonType {
            Text,
            Image,
            ImageWithText
        }

        public ButtonType type = ButtonType.Text;

        public ContentAlignment contentAlignment = ContentAlignment.MiddleCenter;
        public Padding contentPadding = new Padding(1);

        public enum ImageDrawingMode {
            Unscaled,
            Stretch
        }

        public ImageDrawingMode imageDrawingMode = ImageDrawingMode.Unscaled;

        string _text;
        public Action ContentChanged;

        [DefaultValue("")]
        public string text {
            get => _text;
            set {
                _text = value;
                Invalidate();
            }
        }
        public Font text_font = Theme.Fonts.mainFont_10;

        public Image image;
        public bool tintedColor;

        public Action onClick;

        public CR_Button() {
            //
        }

        protected override void OnPaint(PaintEventArgs e) {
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

            // Draw details
            bool drawText = type == ButtonType.Text || type == ButtonType.ImageWithText;
            bool drawImage = type == ButtonType.Image || type == ButtonType.ImageWithText;

            if(drawImage) {
                Size imgSize = new Size((int)(image.Width * DPIScale), (int)(image.Height * DPIScale));
                PointF absoluteDrawPosition = GetDrawPoint(imgSize, contentAlignment);

                RectangleF drawArea = new RectangleF(absoluteDrawPosition, imgSize);

                if (tintedColor) {
                    Image tintImage = image;
                    tintImage = Theme.ColorTint(image, Theme.ColorScheme.ForeColor);
                    g.DrawImage(tintImage, drawArea);
                } else {
                    g.DrawImage(image, drawArea);
                }
            }

            if(drawText) {
                SizeF textSize = g.MeasureString(text, text_font);
                PointF absoluteDrawPosition = GetDrawPoint(textSize, contentAlignment);

                g.DrawString(text, Theme.Fonts.mainFont_10, Theme.Graphic.foreBrush, absoluteDrawPosition);
            }
        }

        public PointF GetDrawPoint(SizeF size, ContentAlignment allignment) {
            float horizontalDifference = Width - size.Width - contentPadding.Left - contentPadding.Right + 2;
            float verticalDifference = Height - size.Height - contentPadding.Top - contentPadding.Bottom + 2;
            PointF absoluteDrawPosition = new PointF();
            switch (contentAlignment) {
                case ContentAlignment.TopLeft: absoluteDrawPosition = new PointF(contentPadding.Left, contentPadding.Top); break;
                case ContentAlignment.TopCenter: absoluteDrawPosition = new PointF(horizontalDifference / 2, contentPadding.Top); break;
                case ContentAlignment.TopRight: absoluteDrawPosition = new PointF(horizontalDifference, contentPadding.Top); break;
                case ContentAlignment.MiddleLeft: absoluteDrawPosition = new PointF(contentPadding.Left, verticalDifference / 2); break;
                case ContentAlignment.MiddleCenter: absoluteDrawPosition = new PointF(horizontalDifference / 2, verticalDifference / 2); break;
                case ContentAlignment.MiddleRight: absoluteDrawPosition = new PointF(horizontalDifference, verticalDifference / 2); break;
                case ContentAlignment.BottomLeft: absoluteDrawPosition = new PointF(contentPadding.Left, verticalDifference); break;
                case ContentAlignment.BottomCenter: absoluteDrawPosition = new PointF(horizontalDifference / 2, verticalDifference); break;
                case ContentAlignment.BottomRight: absoluteDrawPosition = new PointF(horizontalDifference, verticalDifference); break;
            }
            return absoluteDrawPosition;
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
