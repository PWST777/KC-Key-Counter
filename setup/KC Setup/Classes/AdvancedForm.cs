using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Classes
{
    public class AdvancedForm : Form {
        public AdvancedForm() {
            DoubleBuffered = true;

            BackColor = Theme.ColorScheme.BackColor;
            FormBorderStyle = FormBorderStyle.None;

            KeyPreview = true;

            Opacity = 0;
            WindowManager.RefocusWindow(this);
            WindowManager.AttachFocusEvent(this);
        }
    }
}
