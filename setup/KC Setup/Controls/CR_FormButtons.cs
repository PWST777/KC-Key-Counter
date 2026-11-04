using KC_Setup.Classes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace KC_Setup.Controls
{
    public class CR_FormButtons : CR_Control {
        public enum ButtonTypes {
            Close = 1,
            CloseMinimize = 2,
            CloseMaximizeMinimize = 3
        }

        public enum Action {
            Close,
            Minimize,
            Maximize
        }

        bool mouseOnElement = false;
        Form controlForm;

        public ButtonTypes buttonTypes = ButtonTypes.CloseMinimize;

        public List<Button> buttons = new List<Button>();
        public Button? hoveredElement = null;

        public int spaceWidth = 0;
        public Padding padding = new Padding(1, 1, 1, 3);

        public void InitializeButtons() {
            if(buttonTypes == ButtonTypes.Close) {
                AddButton(Action.Close);
            } else if (buttonTypes == ButtonTypes.CloseMinimize) {
                AddButton(Action.Minimize);
                AddButton(Action.Close);
            } else if (buttonTypes == ButtonTypes.CloseMaximizeMinimize) {
                AddButton(Action.Minimize);
                AddButton(Action.Maximize);
                AddButton(Action.Close);
            }
        }

        public void AddButton(Action action) {
            Button option = new Button(this, action);
            option.ButtonAdd();
            buttons.Add(option);
        }

        public void ClearButtons(bool invalidate = false) {
            buttons.Clear();
            if (invalidate) Invalidate();
        }

        public void ChangeDPIScale(float DPI = 1f) {
            ClearButtons();
            InitializeButtons();
        }

        public class Button {
            public Action Action;
            public Rectangle Area;
            int startX;
            public int WidthArea;

            private readonly CR_FormButtons parentRef;

            public Button(CR_FormButtons parent, Action action) {
                parentRef = parent;
                Action = action;
            }

            public void ButtonAdd() {
                foreach (Button button in parentRef.buttons) {
                    if (button != this) {
                        startX += button.WidthArea + parentRef.spaceWidth;
                    }
                }
                CalculateArea();
            }

            public void CalculateArea() {
                int sWidth = parentRef.Width / (int)parentRef.buttonTypes;
                Area = new Rectangle(startX, 0, sWidth + startX, parentRef.Height);
                WidthArea = sWidth;
            }
        }

        public CR_FormButtons() {
            controlForm = FindForm();

            onDPIChanged += ChangeDPIScale;
        }

        protected override void OnPaint(PaintEventArgs e) {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Background
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            g.FillRectangle(Theme.Gradients.vertical_50, rect);

            // Fore color line at the bottom
            PointF pointStart = new PointF(0, Size.Height - Theme.Graphic.outlineSize);
            PointF pointEnd = new PointF(Size.Width - 1, Size.Height - Theme.Graphic.outlineSize);
            g.DrawLine(Theme.Graphic.forePen, pointStart, pointEnd);

            // Draw the elements
            foreach (Button button in buttons) {
                Rectangle current_rect = Theme.rectangleW_Padding(button.Area, padding);

                if (button == hoveredElement) { // Hovering over element
                    g.FillRectangle(Theme.Gradients.vertical_50, current_rect);
                    g.DrawRectangle(Theme.Graphic.forePen, current_rect);
                } else { // Not hovering over element
                    g.FillRectangle(Theme.Graphic.backBrush_35, current_rect);
                    g.DrawRectangle(Theme.Graphic.forePen_35, current_rect);
                }

                // Logos
                int iconSize = Math.Min(current_rect.Width, current_rect.Height) / 2;
                int posX = current_rect.X + (current_rect.Width - iconSize + 1) / 2;
                int posY = current_rect.Y + (current_rect.Height - iconSize + 1) / 2;

                if (button.Action == Action.Close) { // X
                    PointF corner_TL = new PointF(posX, posY);
                    PointF corner_TR = new PointF(posX + iconSize, posY);
                    PointF corner_BL = new PointF(posX, posY + iconSize);
                    PointF corner_BR = new PointF(posX + iconSize, posY + iconSize);
                    g.DrawLine(Theme.Graphic.forePen, corner_TL, corner_BR);
                    g.DrawLine(Theme.Graphic.forePen, corner_TR, corner_BL);
                }
                else if (button.Action == Action.Minimize) { // -
                    PointF point1 = new PointF(posX, posY + iconSize / 2);
                    PointF point2 = new PointF(posX + iconSize, posY + iconSize / 2);
                    g.DrawLine(Theme.Graphic.forePen, point1, point2);
                }
                else if (button.Action == Action.Maximize) { // Square
                    Rectangle squareRect = new Rectangle(posX, posY, iconSize, iconSize);
                    g.DrawRectangle(Theme.Graphic.forePen, squareRect);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);

            Button? newHoveredElement = null;

            foreach (Button button in buttons) {
                Rectangle current_rect = Theme.rectangleW_Padding(button.Area, padding);
                if (current_rect.Contains(e.Location)) {
                    newHoveredElement = button;
                    break;
                }
            }

            if (newHoveredElement != hoveredElement) {
                hoveredElement = newHoveredElement;
                CursorManage.ChangeMouse(CursorManage.CursorStates.Hovering_Click);
                Invalidate();
            }

            if (hoveredElement == null) CursorManage.ChangeMouse(CursorManage.CursorStates.Default);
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

        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e);
            if(hoveredElement != null) {
                if (controlForm == null) { controlForm = FindForm(); }
                if (hoveredElement.Action == Action.Close) { WindowManager.CloseWindow(controlForm); } 
                else if (hoveredElement.Action == Action.Minimize) { WindowManager.MinimizeWindow(controlForm); }
                else if (hoveredElement.Action == Action.Maximize) { WindowManager.MaximizeWindow(controlForm); }
            }
        }
    }
}
