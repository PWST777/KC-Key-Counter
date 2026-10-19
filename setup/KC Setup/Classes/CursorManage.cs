using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Classes
{
    public static class CursorManage {

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        extern static bool DestroyIcon(IntPtr handle);

        public static Point position;

        public static int cursorSize;

        // All the verticies for the cursor drawing at any scale
        #region Default Cursor Points
        public static Point[] baseShape = new Point[3];
        #endregion
        public static Bitmap defalutCursorRender;

        public static void Initial() {
            RecalculateSize();
        }

        public static void RecalculateSize() {
            cursorSize = (int)(24 * Theme.UIScale);
            RegenMouseRender();
        }

        public static void RegenMouseRender() {
            // Default state cursor
            defalutCursorRender?.Dispose();
            defalutCursorRender = new Bitmap(cursorSize, cursorSize);

            using (Graphics g = Graphics.FromImage(defalutCursorRender)) {
                g.Clear(Color.Transparent);
                g.DrawImage(Resources.Test.ConceptMouse, 0, 0);
            }
        }

        public static void MouseMove() {

        }

        public static void MouseDraw() {

        }

        public static void BMP_to_CUR() {
            // In order to convert an ICO to a CUR, all we need to do is to flip the 3rd byte from a 01 to 02
            // Notice: there is no way to set a hotspot like this

            //IntPtr Hicon = bmp.GetHicon();
            //Icon myIcon = Icon.FromHandle(Hicon);
        }

    }
}
