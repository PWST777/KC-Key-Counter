using KC_Setup.Classes;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KC_Setup.Controls
{
    public class CR_ColorWheel : CR_Control {

        bool mouseDown;
        public bool mouseOnElement;
        public bool currentlySelected;

        public Color selectedColor = Color.Black;
        public PathGradientBrush rainbow;

        public PointF[] hexagonPoints = new PointF[6];
        public Color[] rainbowColors = { Color.Red, Color.Yellow, Color.Lime, Color.Aqua, Color.Blue, Color.Magenta };

        public PointF[] hexagonSelection = new PointF[14];

        public PointF mouseDifference;
        public float angleinHexagon = 0f;
        public float radiusinHexagon = 0f;
        public float maxRadiusOnAngle = 0f;

        bool vertical = false;
        public float size = 0f;

        public float cursorSize = 24f;
        float idleCursorSize = 24f;
        float selectedCursorSize = 36f;

        public float cursorThickness = 2f;

        public float DPIScale = 1f;

        public Action<Color> onColorPositioned;
        public Action<Color> onColorMove;

        public CR_ColorWheel() {
            onDPIChanged += InitElement;

            // Transparent background !!!
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public void InitElement(float DPI = 1f) {
            size = Math.Min(Width, Height);

            DPIScale = DPI;
            RegenRainbowBrush();
            GetHexagonHandle(new PointF(size / 2, size / 2));
        }

        public void OnHexagonCursorMove() {
            PointF cursorPos = PointToClient(MousePosition);

            GetRadiusMousePosition(cursorPos);
            maxRadiusOnAngle = GetRadiusOnHexagon(angleinHexagon);
            GetBoundedMousePosition();

            onColorMove?.Invoke(selectedColor);

            //GetHexagonHandle();
            selectedColor = GetColor();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (size == 0) return;

            // Draw rainbow hexagon
            g.FillPolygon(rainbow, hexagonPoints);
            if (mouseOnElement) g.DrawPolygon(Theme.Graphic.forePen, hexagonPoints);
            else g.DrawPolygon(Theme.Graphic.forePen_35, hexagonPoints);

            // Draw the inner hexagon (with the selected color)
            PointF[] innerHexagon = new PointF[6];
            for (int i = 7; i < 13; i++) innerHexagon[i - 7] = hexagonSelection[i];
            using (SolidBrush brush = new SolidBrush(selectedColor))
                g.FillPolygon(brush, innerHexagon);

            // Draw the hexagon handle
            g.DrawPolygon(Theme.Graphic.forePen, hexagonSelection);
            g.FillPolygon(Theme.Graphic.backBrush, hexagonSelection);

            // g.DrawString((angleinHexagon.ToString() + "," + radiusinHexagon.ToString()), Theme.Fonts.mainFont_10, Theme.Graphic.backBrush, 20, 80);

        }

        public void GetHexagonHandle(PointF offset_point) {

            // Cursor Size with DPI scaling
            float _cursorSize = cursorSize * DPIScale;

            // Offset for size (THIS IS POST-CALCULATIONS (AKA ONLY VISUAL))
            offset_point.X -= _cursorSize / 2f;
            offset_point.Y -= _cursorSize / 2f;

            // Outer hexagon
            hexagonSelection[0] = new PointF(_cursorSize * 0.5f + offset_point.X, _cursorSize * 0.05f + offset_point.Y);
            hexagonSelection[1] = new PointF(_cursorSize * 0.95f + offset_point.X, _cursorSize * 0.275f + offset_point.Y);
            hexagonSelection[2] = new PointF(_cursorSize * 0.95f + offset_point.X, _cursorSize * 0.725f + offset_point.Y);
            hexagonSelection[3] = new PointF(_cursorSize * 0.5f + offset_point.X, _cursorSize * 0.95f + offset_point.Y);
            hexagonSelection[4] = new PointF(_cursorSize * 0.05f + offset_point.X, _cursorSize * 0.725f + offset_point.Y);
            hexagonSelection[5] = new PointF(_cursorSize * 0.05f + offset_point.X, _cursorSize * 0.275f + offset_point.Y);
            hexagonSelection[6] = new PointF(_cursorSize * 0.5f + offset_point.X, _cursorSize * 0.05f + offset_point.Y);

            // Calculate normalized size increase
            float sizeIncrease = (cursorThickness * DPIScale) / _cursorSize; // For diagonal corners
            float sizeIncrease_2 = sizeIncrease * 2; // For verical / horizontal corners

            // Inner hexagon
            hexagonSelection[7] = new PointF(_cursorSize * 0.5f + offset_point.X, _cursorSize * (0.05f + sizeIncrease_2) + offset_point.Y);
            hexagonSelection[8] = new PointF(_cursorSize * (0.95f - sizeIncrease_2) + offset_point.X, _cursorSize * (0.275f + sizeIncrease) + offset_point.Y);
            hexagonSelection[9] = new PointF(_cursorSize * (0.95f - sizeIncrease_2) + offset_point.X, _cursorSize * (0.725f - sizeIncrease) + offset_point.Y);
            hexagonSelection[10] = new PointF(_cursorSize * 0.5f + offset_point.X, _cursorSize * (0.95f - sizeIncrease_2) + offset_point.Y);
            hexagonSelection[11] = new PointF(_cursorSize * (0.05f + sizeIncrease_2) + offset_point.X, _cursorSize * (0.725f - sizeIncrease) + offset_point.Y);
            hexagonSelection[12] = new PointF(_cursorSize * (0.05f + sizeIncrease_2) + offset_point.X, _cursorSize * (0.275f + sizeIncrease) + offset_point.Y);
            hexagonSelection[13] = new PointF(_cursorSize * 0.5f + offset_point.X, _cursorSize * (0.05f + sizeIncrease_2) + offset_point.Y);
        }

        public void RegenRainbowBrush(float luminosity = 0.5f) {
            if (size == 0) return;

            GraphicsPath gPath = new GraphicsPath();

            // Regenerates hexagon path
            hexagonPoints[0] = new PointF(size * 0.5f, size * 0.05f);
            hexagonPoints[1] = new PointF(size * 0.95f, size * 0.275f);
            hexagonPoints[2] = new PointF(size * 0.95f, size * 0.725f);
            hexagonPoints[3] = new PointF(size * 0.5f, size * 0.95f);
            hexagonPoints[4] = new PointF(size * 0.05f, size * 0.725f);
            hexagonPoints[5] = new PointF(size * 0.05f, size * 0.275f);
            
            gPath.AddPolygon(hexagonPoints);

            rainbow?.Dispose();
            rainbow = new PathGradientBrush(hexagonPoints);
            rainbow.CenterColor = Color.Gray;

            Color[] surround = new Color[6];

            // Make the luminosity effect have ~50% opacity
            luminosity = (luminosity - 0.5f) / 2 + 0.5f;

            for (int i = 0; i < 6; i++) {
                surround[i] = Theme.AddLuminosity(rainbowColors[i], luminosity);
            }

            rainbow.SurroundColors = surround;

            gPath.Dispose();

            Invalidate();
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
            cursorSize = selectedCursorSize;
            OnHexagonCursorMove();
        }

        protected override void OnMouseUp(MouseEventArgs e) {
            base.OnMouseUp(e);
            mouseDown = false;
            cursorSize = idleCursorSize;
            OnHexagonCursorMove();
            onColorPositioned?.Invoke(selectedColor);
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);
            if(mouseDown && mouseOnElement) {
                OnHexagonCursorMove();
            }
        }

        public void GetRadiusMousePosition(PointF mousePosition) {
            PointF hexagonCenter = new PointF(size / 2f, size / 2f);

            // Draw 2 imaginary lines from the center of the hexagon to the mouse on the X and Y axis, their sizes are stored in positionDifference
            mouseDifference = hexagonCenter;
            mouseDifference.X -= mousePosition.X;
            mouseDifference.Y -= mousePosition.Y;

            // Imagine a circle formed from the mouse point, having the center in the hexagon center, we get the angle of which the mouse position would be on that circle
            float atan_input = mouseDifference.X / mouseDifference.Y;
            angleinHexagon = (float)Math.Atan(atan_input);

            // Get absolute angle in the circle (not just -1.5 to 1.5, goes from 0 to TAU)
            bool superiorHalf = mouseDifference.Y < 0;
            if (superiorHalf) angleinHexagon = (float)Math.PI * 1.5f + angleinHexagon; // Quadrant 1 & 2
            else if (!superiorHalf) angleinHexagon = (float)Math.PI * 0.5f + angleinHexagon; // Quadrant 3 & 4

            // Now we get the radius of said imaginary circle (Pythagoras theorem)
            radiusinHexagon = (float)Math.Sqrt(mouseDifference.X * mouseDifference.X + mouseDifference.Y * mouseDifference.Y);
        }

        public float GetRadiusOnHexagon(float hue) {
            // To explain it 10x better, go to: https://stackoverflow.com/questions/79026472/get-x-and-y-radius-of-a-hexagon-no-matter-the-angle

            bool superiorHalf = mouseDifference.Y < 0;
            float hexagonSeciton = (float)Math.PI / 3f;

            float angle_beta = hue;

            // Makes it get the angle from a single side of the hexagon (aka 60 degree section / 30 degree offset)
            angle_beta += hexagonSeciton / 2f;
            angle_beta %= hexagonSeciton;

            float coeficitent = 0.5f + 0.5f * (float)Math.Cos(angle_beta * Math.PI / (hexagonSeciton / 2f));
            float minPoint = size * (float)Math.Sqrt(3) / 2f;
            float minMaxDiff = size - minPoint;

            float final = (minPoint + minMaxDiff * coeficitent) / 2.2f;

            return final;
        }

        public void GetBoundedMousePosition() {
            PointF hexagonCenter = new PointF(size / 2f, size / 2f);

            float radius = Math.Min(radiusinHexagon, maxRadiusOnAngle);

            float cosAngle = (float)Math.Cos(angleinHexagon);
            float sinAngle = (float)Math.Sin(angleinHexagon);
            float delta_xPos = radius * cosAngle;
            float delta_YPos = radius * -sinAngle * 0.9f;

            PointF absoluteMousePos = new PointF(hexagonCenter.X + delta_xPos, hexagonCenter.Y + delta_YPos);

            GetHexagonHandle(absoluteMousePos);
        }

        public Color GetColor() {
            radiusinHexagon = Math.Min(radiusinHexagon, maxRadiusOnAngle);
            float radiusProg = radiusinHexagon / maxRadiusOnAngle;
            float angle = (float)Math.Tau - angleinHexagon + (float)(Math.PI / 2); // 90 degree offset & reversed
            return Theme.HSLToRBG(angle, radiusProg, 0.5f);
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);
            RegenRainbowBrush();
        }
    }
}
