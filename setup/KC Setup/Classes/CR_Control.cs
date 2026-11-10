using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Classes
{
    public class CR_Control : Control {

        [DefaultValue(0)]
        public Point CR_Location {
            get { return _cr_Point; }
            set { _cr_Point = value; SetPosition(value); }
        } // Original unscaled location
        Point _cr_Point;

        [DefaultValue(0)]
        public Size CR_Size {
            get { return _cr_Size; }
            set { _cr_Size = value; SetScale(value); }
        } // Original unscaled size
        Size _cr_Size;

        public float DPIScale = 1f;

        public Action<float> onDPIChanged;

        public CR_Control() {
            DoubleBuffered = true;
            onDPIChanged?.Invoke(Theme.UIScale);

            UpdateDPIScale();

            // Transparent background !!!
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        public void SetPosition(Point p) {
            Location = new Point((int)(p.X * DPIScale), (int)(p.Y * DPIScale));
        }

        public void SetScale(Size s) {
            Size = new Size((int)(s.Width * DPIScale), (int)(s.Height * DPIScale));
        }

        public void UpdateDPIScale() {
            DPIScale = Theme.UIScale;
            Location = new Point((int)(CR_Location.X * DPIScale), (int)(CR_Location.Y * DPIScale));
            Size = new Size((int)(CR_Size.Width * DPIScale), (int)(CR_Size.Height * DPIScale));
            onDPIChanged?.Invoke(DPIScale);
        }

        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
        }

    }
}
