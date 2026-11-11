using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KC_Setup.Classes;

namespace KC_Setup.Controls
{
    public class CR_DockContainer : CR_Control
    {

        public Form parentForm;
        
        public enum DockType {
            PinnedLeft,
            PinnedTop,
            PinnedRight,
            PinnedBottom,
            NoPin_Horizontal,
            NoPin_Vertical
        }

        public DockType dockType = DockType.PinnedLeft;

        public List<AdvancedForm> docked = new List<AdvancedForm>();
        public List<int> occupiedSpace = new List<int>();
        public List<int> minSizes = new List<int>();
        public int scaleBarSize = 8;

        public List<Rectangle> windowRects = new List<Rectangle>();

        public Padding padding = new Padding(3);

        public CR_DockContainer(Form parent, DockType _dockType = DockType.PinnedLeft) {
            parentForm = parent;
            dockType = _dockType;
            InitialFunctions();
        }

        public CR_DockContainer(Form parent, List<AdvancedForm> _docked, DockType _dockType = DockType.PinnedLeft) {
            parentForm = parent;
            dockType = _dockType;
            docked = new List<AdvancedForm>(_docked);
            InitialFunctions();
        }

        public void InitialFunctions() {
            onDPIChanged += OnDPIChanged;

            Invalidate();
        }

        public void LayoutInsert(int insertIndex, AdvancedForm form, int minSize = 0) {
            docked.Insert(insertIndex, form);

            int usableSpace = CR_Size.Height - (padding.Top + padding.Bottom);
            int insertSize = Math.Max(usableSpace / docked.Count, minSize);

            int compensationLeft = (occupiedSpace.Count != 0) ? insertSize : 0;
            for(int i = 0; i < occupiedSpace.Count; i++) {
                int maxWilling = Math.Max(occupiedSpace[i] - minSizes[i], 0);
                int reduce = Math.Min(compensationLeft / (occupiedSpace.Count - i), maxWilling);
                occupiedSpace[i] -= reduce;
                compensationLeft -= reduce;
            }

            occupiedSpace.Insert(insertIndex, insertSize - compensationLeft);
            minSizes.Insert(insertIndex, minSize);

            LayoutCreate();
            UpdateForms();
            Invalidate();
        }

        public void LayoutCreate() {
            windowRects.Clear();

            switch (dockType) {
                case DockType.PinnedLeft: case DockType.PinnedRight: case DockType.NoPin_Vertical: {
                    int width = CR_Size.Width - (padding.Left + padding.Right) - 1;
                    int occupiedSoFar = 0;
                    foreach (int size in occupiedSpace) {
                        Rectangle rect = new Rectangle(padding.Left, padding.Top + occupiedSoFar, width, size - scaleBarSize);
                        windowRects.Add(rect);
                        occupiedSoFar += size;
                    }
                    break;
                }
                case DockType.PinnedTop: case DockType.PinnedBottom: case DockType.NoPin_Horizontal: {
                    int height = CR_Size.Height - (padding.Top + padding.Bottom) - 1;
                    int occupiedSoFar = 0;
                    foreach (int size in occupiedSpace) {
                        Rectangle rect = new Rectangle(padding.Left + occupiedSoFar, padding.Top, size - scaleBarSize, height);
                        windowRects.Add(rect);
                        occupiedSoFar += size;
                    }
                    break;
                }
            }
            
        }

        public void UpdateForms() {
            int uOffsetX = parentForm.Location.X + Location.X;
            int uOffsetY = parentForm.Location.Y + Location.Y;
            for(int f = 0; f < docked.Count; f++) {
                // 18px of upper positioning are added to the form as when it's opened, it's animation pushes it down aprox. that amount downward
                docked[f].Location = new Point(uOffsetX + windowRects[f].X, uOffsetY + windowRects[f].Y - 18);
                docked[f].Size = new Size(windowRects[f].Width, windowRects[f].Height);
            }
        }

        public void OnDPIChanged(float DPI = 1f) {

        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Draw base shape
            Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);

            g.FillRectangle(Theme.Gradients.vertical_600, bounds);
            g.DrawRectangle(Theme.Graphic.forePen, bounds);

            // Draw rectangle cut-outs
            foreach(Rectangle rect in windowRects) {
                //MessageBox.Show(rect.ToString());
                g.FillRectangle(Theme.Graphic.backBrush, rect);
                g.DrawRectangle(Theme.Graphic.forePen, rect);
            }
        }

    }
}
