using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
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

        public static string savePath = Path.Combine(AppContext.BaseDirectory, "data", "Cursors");

        public enum CursorStates {
            Default = 0
        }

        public static CursorStates currentState = CursorStates.Default;

        public class CursorData {
            public Point[] baseShape;
            public Point[] glareShape;

            public Point Hotspot;
            public Cursor cursorRender;

            public CursorData() {

            }
        }

        public static CursorData[] allCursorData = new CursorData[1] { new CursorData() };

        public static void RecalculateSize() {
            cursorSize = (int)(32 * Theme.UIScale);
        }

        public static void RegenCursorData() {
            CursorData baseCursor = allCursorData[0]; // Defalut Idle cursor
            baseCursor.baseShape = new Point[4] {
                new Point(0, 0),
                new Point(0, cursorSize - 1),
                new Point((int)(cursorSize * 0.334f), cursorSize - (int)(cursorSize * 0.334f) - 1),
                new Point(cursorSize - (int)(cursorSize * 0.334f) - 1, cursorSize - (int)(cursorSize * 0.334f) - 1)
            };

            baseCursor.glareShape = new Point[3] {
                new Point(1, 3),
                new Point((int)(cursorSize * 0.334f) - 1, cursorSize - (int)(cursorSize * 0.334f) - 2),
                new Point(cursorSize - (int)(cursorSize * 0.334f) - 3, cursorSize - (int)(cursorSize * 0.334f) - 2)
            };
        }

        public static void Initial() {
            InitialSetup();
            RecalculateSize();
            RegenCursorData();
            RegenMouseRender();
        }

        public static void InitialSetup() {
            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);
        }

        public static void RegenMouseRender() {

            Bitmap renderBitmap = new Bitmap(cursorSize, cursorSize);

            // Generate Cursor icons for all cursors loaded in 
            using (Graphics g = Graphics.FromImage(renderBitmap)) {
                for (int i = 0; i < allCursorData.Length; i++) {
                    g.Clear(Color.Transparent);
                    CursorData cursorData = allCursorData[i];

                    // Draw base cursor shape
                    g.FillPolygon(Theme.Graphic.backBrush, cursorData.baseShape);
                    g.DrawPolygon(Theme.Graphic.forePen, cursorData.baseShape);

                    // Draw cursor glare
                    using (LinearGradientBrush lgb = new LinearGradientBrush(
                        new Point(0, 0), new Point(0, cursorSize - 1), Theme.ColorScheme.BackColor, Theme.ColorScheme.ForeColor))
                        g.FillPolygon(lgb, cursorData.glareShape);

                    Save_BMP_to_CUR(renderBitmap, new Point(0, 0), i);
                }
            }
        }

        public static void ChangeMouse(CursorStates cState, Form sender) {
            ChangeMouse((int)cState, sender);
            currentState = cState;
        }

        public static void ChangeMouse(int index, Form sender) {
            CursorData current = allCursorData[index];

            sender.Cursor = current.cursorRender;
        }

        public static void Save_BMP_to_CUR(Bitmap bmp, Point cursorOffset, int index) {
            string currentSavePath = Path.Combine(savePath, "cursor" + index + ".cur");

            using (FileStream fs = new FileStream(currentSavePath, FileMode.Create)) {
                // Convert the bitmap to CUR

                CurManager.Convert(bmp, fs, cursorOffset, cursorSize);
                fs.Close();
            }

            // Load the cursor into our saved array
            allCursorData[index].cursorRender = CurManager.LoadCustomCursor(currentSavePath);
        }

    }

    public static class CurManager {

        // Code obtained from the following stack overflow post: https://gist.github.com/darkfall/1656050?permalink_comment_id=4796137
        // & also moddified to be able to directly convert to a cur file instead of an ico

        // We assumme all byte positions start from 0 (byte 00, byte 01, ...)
        // In order to convert an ICO to a CUR, all we need to do is to flip the byte 02-03 from a 01 to 02
        // To change hotspot position, we must moddify bytes 0A-0B (xPos little-endian) and 0C-0D (yPos little-endian)

        /* input image with width = height is suggested to get the best result */
        /* png support in icon was introduced in Windows Vista */
        public static bool Convert(Bitmap input_bit, Stream output_stream, Point cursorOffset, int size, bool keep_aspect_ratio = false) {
            if (input_bit != null)
            {
                int width, height;
                if (keep_aspect_ratio) {
                    width = size;
                    height = input_bit.Height / input_bit.Width * size;
                } else {
                    width = height = size;
                }
                Bitmap new_bit = new Bitmap(input_bit, new Size(width, height));
                if (new_bit != null)
                {
                    // save the resized png into a memory stream for future use
                    MemoryStream mem_data = new MemoryStream();
                    new_bit.Save(mem_data, System.Drawing.Imaging.ImageFormat.Png);

                    BinaryWriter icon_writer = new BinaryWriter(output_stream);
                    if (output_stream != null && icon_writer != null) {
                        // 0-1 reserved, 0
                        icon_writer.Write((byte)0);
                        icon_writer.Write((byte)0);

                        // 2-3 image type, 1 = icon, 2 = cursor
                        icon_writer.Write((short)2);

                        // 4-5 number of images
                        icon_writer.Write((short)1);

                        // image entry 1
                        // 0 image width
                        icon_writer.Write((byte)width);
                        // 1 image height
                        icon_writer.Write((byte)height);

                        // 2 number of colors
                        icon_writer.Write((byte)0);

                        // 3 reserved
                        icon_writer.Write((byte)0);

                        // 4-5 xHotspot
                        icon_writer.Write((short)cursorOffset.X);

                        // 6-7 yHotspot
                        icon_writer.Write((short)cursorOffset.Y);

                        // 8-11 size of image data
                        icon_writer.Write((int)mem_data.Length);

                        // 12-15 offset of image data
                        icon_writer.Write((int)(6 + 16));

                        // write image data
                        // png data must contain the whole png data file
                        icon_writer.Write(mem_data.ToArray());

                        icon_writer.Flush();

                        return true;
                    }
                }
                return false;
            }
            return false;
        }

        public static Cursor LoadCustomCursor(string path) {
            IntPtr hCurs = LoadCursorFromFile(path);
            if (hCurs == IntPtr.Zero) throw new Win32Exception();
            var curs = new Cursor(hCurs);
            // Note: force the cursor to own the handle so it gets released properly
            var fi = typeof(Cursor).GetField("_freeHandle", BindingFlags.NonPublic | BindingFlags.Instance);
            fi.SetValue(curs, true);
            return curs;
        }
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr LoadCursorFromFile(string path);
    }
}
