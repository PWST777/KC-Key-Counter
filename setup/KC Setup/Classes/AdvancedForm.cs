using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KC_Setup.Classes.CursorManage;
using static KC_Setup.Classes.Theme;

namespace KC_Setup.Classes
{
    public class AdvancedForm : Form {

        [DefaultValue(0)]
        public Size CR_Size
        {
            get { return _cr_Size; }
            set { _cr_Size = value; SetScale(); }
        } // Original unscaled size
        Size _cr_Size;

        public float DPIScale = 1f;

        public void SetScale() {
            Size = CR_Size;
        }

        public AdvancedForm() {
            DoubleBuffered = true;

            BackColor = Theme.ColorScheme.BackColor;
            FormBorderStyle = FormBorderStyle.None;

            KeyPreview = true;

            Opacity = 0;
            WindowManager.RefocusWindow(this);
            WindowManager.AttachFocusEvent(this);

            CursorManage.ChangeMouse(CursorStates.Default, this);
        }

        public void UpdateDPIScale() {
            DPIScale = Theme.UIScale;
            Size = new Size((int)(CR_Size.Width * DPIScale), (int)(CR_Size.Height * DPIScale));
        }

        public void RegenWithDPIScale() {
            Invalidate();
            BackColor = ColorScheme.BackColor;

            // Update screen DPI
            UpdateDPIScale();

            foreach (CR_Control control in Controls) {
                control.Invalidate();

                // Update screen DPI
                control.UpdateDPIScale();
            }
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);

            // Fade window in if minimized & faded out
            if (Opacity <= 0 && WindowState == FormWindowState.Normal) {
                WindowManager.RefocusWindow(this);
            }
        }
    }
}
