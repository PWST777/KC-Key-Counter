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

        public static int cursorSize = 32;
        public static Point middleHotspot = new Point(cursorSize / 2, cursorSize / 2);

        public static string savePath = Path.Combine(AppContext.BaseDirectory, "data", "Cursors");

        #region Cursor positions
            // Default + Hovering mouse
            public static Point[] _baseDefault = {
                new Point(0, 0),
                new Point(0, cursorSize - 1),
                new Point((int)(cursorSize * 0.334f), cursorSize - (int)(cursorSize * 0.334f) - 1),
                new Point(cursorSize - (int)(cursorSize * 0.334f) - 1, cursorSize - (int)(cursorSize * 0.334f) - 1)
            };

            public static Point[] _glareDefault = {
                new Point(1, 3),
                new Point((int)(cursorSize * 0.334f) - 1, cursorSize - (int)(cursorSize * 0.334f) - 2),
                new Point(cursorSize - (int)(cursorSize * 0.334f) - 3, cursorSize - (int)(cursorSize * 0.334f) - 2)
            };

            // Resize Shapes
            public static Point[] _baseResizeH = {
                new Point(0, cursorSize / 2),
                new Point((cursorSize * 4 / 18) + 1, cursorSize * 5 / 18),
                new Point((cursorSize * 4 / 18) + 1, cursorSize * 7 / 18),
                new Point((cursorSize * 14 / 18) - 2, cursorSize * 7 / 18),
                new Point((cursorSize * 14 / 18) - 2, cursorSize * 5 / 18),
                new Point(cursorSize - 1, cursorSize / 2),
                new Point((cursorSize * 14 / 18) - 2, cursorSize * 13 / 18),
                new Point((cursorSize * 14 / 18) - 2, cursorSize * 11 / 18),
                new Point((cursorSize * 4 / 18) + 1, cursorSize * 11 / 18),
                new Point((cursorSize * 4 / 18) + 1, cursorSize * 13 / 18)
            };

            public static Point[] _glareResizeH = {
                new Point(cursorSize * 7 / 18, (cursorSize * 7 / 18) + 2),
                new Point(cursorSize * 14 / 18, (cursorSize * 7 / 18) + 2),
                new Point(cursorSize * 14 / 18, (cursorSize * 2 / 6) + 2),
                new Point(cursorSize - 3, cursorSize / 2),
                new Point(cursorSize * 14 / 18, (cursorSize * 4 / 6) - 2),
                new Point(cursorSize * 14 / 18, (cursorSize * 11 / 18) - 2),
                new Point(cursorSize * 11 / 18, (cursorSize * 11 / 18) - 2),
            };

            public static Point[] _baseResizeV = {
                new Point(cursorSize / 2, 0),
                new Point(cursorSize * 5 / 18, (cursorSize * 4 / 18) + 1),
                new Point(cursorSize * 7 / 18, (cursorSize * 4 / 18) + 1),
                new Point(cursorSize * 7 / 18, (cursorSize * 14 / 18) - 2),
                new Point(cursorSize * 5 / 18, (cursorSize * 14 / 18) - 2),
                new Point(cursorSize / 2, cursorSize - 1),
                new Point(cursorSize * 13 / 18, (cursorSize * 14 / 18) - 2),
                new Point(cursorSize * 11 / 18, (cursorSize * 14 / 18) - 2),
                new Point(cursorSize * 11 / 18, (cursorSize * 4 / 18) + 1),
                new Point(cursorSize * 13 / 18, (cursorSize * 4 / 18) + 1)
            };

            public static Point[] _glareResizeV = {
                new Point((cursorSize * 7 / 18) + 2, cursorSize * 7 / 18),
                new Point((cursorSize * 7 / 18) + 2, cursorSize * 14 / 18),
                new Point((cursorSize * 2 / 6) + 2, cursorSize * 14 / 18),
                new Point(cursorSize / 2, cursorSize - 3),
                new Point((cursorSize * 4 / 6) - 2, cursorSize * 14 / 18),
                new Point((cursorSize * 11 / 18) - 2, cursorSize * 14 / 18),
                new Point((cursorSize * 11 / 18) - 2, cursorSize * 11 / 18),
            };

            public static Point[] _baseResizeDiagonalLeft = {
                new Point(cursorSize * 1 / 18, cursorSize * 1 / 18),
                new Point(cursorSize * 8 / 18, cursorSize * 1 / 18),
                new Point(cursorSize * 6 / 18, cursorSize * 3 / 18),
                new Point(cursorSize * 15 / 18 - 1, cursorSize * 12 / 18 - 1),
                new Point(cursorSize * 17 / 18 - 1, cursorSize * 10 / 18 - 1),
                new Point(cursorSize * 17 / 18 - 1, cursorSize * 17 / 18 - 1),
                new Point(cursorSize * 10 / 18 - 1, cursorSize * 17 / 18 - 1),
                new Point(cursorSize * 12 / 18 - 1, cursorSize * 15 / 18 - 1),
                new Point(cursorSize * 3 / 18, (cursorSize * 6 / 18) + 1),
                new Point(cursorSize * 1 / 18, cursorSize * 8 / 18)
            };

            public static Point[] _glareResizeDiagonalLeft = {
                new Point((cursorSize * 8 / 18), cursorSize * 6 / 18 + 1),
                new Point((cursorSize * 15 / 18), cursorSize * 12 / 18 + 1),
                new Point((cursorSize * 16 / 18), cursorSize * 11 / 18 + 1),
                new Point(cursorSize * 16 / 18, cursorSize * 16 / 18),
                new Point((cursorSize * 11 / 18) + 1, cursorSize * 16 / 18),
                new Point((cursorSize * 12 / 18) + 1, cursorSize * 15 / 18),
                new Point((cursorSize * 8 / 18) + 1, cursorSize * 10 / 18),
            };

            public static Point[] _baseResizeDiagonalRight = {
                new Point(cursorSize * 17 / 18, cursorSize * 1 / 18),
                new Point(cursorSize * 10 / 18, cursorSize * 1 / 18),
                new Point(cursorSize * 12 / 18, cursorSize * 3 / 18),
                new Point(cursorSize * 3 / 18 - 1, cursorSize * 12 / 18 - 1),
                new Point(cursorSize * 1 / 18 - 1, cursorSize * 10 / 18 - 1),
                new Point(cursorSize * 1 / 18 - 1, cursorSize * 17 / 18 - 1),
                new Point(cursorSize * 8 / 18 - 1, cursorSize * 17 / 18 - 1),
                new Point(cursorSize * 6 / 18 - 1, cursorSize * 15 / 18 - 1),
                new Point(cursorSize * 15 / 18, (cursorSize * 6 / 18) + 1),
                new Point(cursorSize * 17 / 18, cursorSize * 8 / 18)
            };

            public static Point[] _glareResizeDiagonalRight = {
                new Point((cursorSize * 10 / 18), cursorSize * 6 / 18 + 1),
                new Point((cursorSize * 3 / 18), cursorSize * 12 / 18 + 1),
                new Point((cursorSize * 2 / 18), cursorSize * 11 / 18 + 1),
                new Point(cursorSize * 2 / 18, cursorSize * 16 / 18),
                new Point((cursorSize * 7 / 18) + 1, cursorSize * 16 / 18),
                new Point((cursorSize * 6 / 18) + 1, cursorSize * 15 / 18),
                new Point((cursorSize * 10 / 18) + 1, cursorSize * 10 / 18),
            };

        #endregion

        public enum CursorStates {
            Default = 0,
            Hovering_Click = 1,
            ResizeH = 2,
            ResizeH_Click = 3,
            ResizeV = 4,
            ResizeV_Click = 5,
            ResizeDiagLeft = 6,
            ResizeDiagLeft_Click = 7,
            ResizeDiagRight = 8,
            ResizeDiagRight_Click = 9
        }

        public static CursorStates currentState = CursorStates.Default;

        public class CursorData {
            public enum LayerFillMode {
                BackColor,
                Gradient,
                ForeColor
            }

            public Point[] baseShape;
            public LayerFillMode baseMode;
            public Point[] glareShape;
            public LayerFillMode glareMode;

            public Point Hotspot;
            public Cursor cursorRender;

            public CursorData() {

            }
        }

        public static CursorData[] allCursorData = new CursorData[10];

        public static void RegenCursorData() {
            allCursorData[0] = CursorDataEntry(CursorData.LayerFillMode.BackColor, CursorData.LayerFillMode.Gradient, ref _baseDefault, ref _glareDefault); // Defalut Idle cursor
            allCursorData[1] = CursorDataEntry(CursorData.LayerFillMode.Gradient, CursorData.LayerFillMode.ForeColor, ref _baseDefault, ref _glareDefault); // Clicked cursor
            allCursorData[2] = CursorDataEntry(CursorData.LayerFillMode.BackColor, CursorData.LayerFillMode.Gradient, ref _baseResizeH, ref _glareResizeH, middleHotspot); // Defalut H resize arrow
            allCursorData[3] = CursorDataEntry(CursorData.LayerFillMode.Gradient, CursorData.LayerFillMode.ForeColor, ref _baseResizeH, ref _glareResizeH, middleHotspot); // Clicked H resize arrow
            allCursorData[4] = CursorDataEntry(CursorData.LayerFillMode.BackColor, CursorData.LayerFillMode.Gradient, ref _baseResizeV, ref _glareResizeV, middleHotspot); // Defalut V resize arrow
            allCursorData[5] = CursorDataEntry(CursorData.LayerFillMode.Gradient, CursorData.LayerFillMode.ForeColor, ref _baseResizeV, ref _glareResizeV, middleHotspot); // Clicked V resize arrow
            allCursorData[6] = CursorDataEntry(CursorData.LayerFillMode.BackColor, CursorData.LayerFillMode.Gradient, ref _baseResizeDiagonalLeft, ref _glareResizeDiagonalLeft, middleHotspot); // Defalut diagonal left resize arrow
            allCursorData[7] = CursorDataEntry(CursorData.LayerFillMode.Gradient, CursorData.LayerFillMode.ForeColor, ref _baseResizeDiagonalLeft, ref _glareResizeDiagonalLeft, middleHotspot); // Clicked diagonal left resize arrow
            allCursorData[8] = CursorDataEntry(CursorData.LayerFillMode.BackColor, CursorData.LayerFillMode.Gradient, ref _baseResizeDiagonalRight, ref _glareResizeDiagonalRight, middleHotspot); // Defalut diagonal right resize arrow
            allCursorData[9] = CursorDataEntry(CursorData.LayerFillMode.Gradient, CursorData.LayerFillMode.ForeColor, ref _baseResizeDiagonalRight, ref _glareResizeDiagonalRight, middleHotspot); // Clicked diagonal right resize arrow
        }

        public static CursorData CursorDataEntry(CursorData.LayerFillMode _baseMode, CursorData.LayerFillMode _glareMode, 
            ref Point[] basePoints, ref Point[] glarePoints, Point hotspot = default) {
            int basePLen = basePoints.Length;
            int glarePLen = glarePoints.Length;

            CursorData cursor = new CursorData();
            cursor.baseMode = _baseMode;
            cursor.baseShape = new Point[basePLen];
            Array.Copy(basePoints, cursor.baseShape, basePLen);

            cursor.glareMode = _glareMode;
            cursor.glareShape = new Point[glarePLen];
            Array.Copy(glarePoints, cursor.glareShape, glarePLen);

            cursor.Hotspot = hotspot;

            return cursor;
        }

        public static void Initial() {
            InitialSetup();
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
                g.SmoothingMode = SmoothingMode.AntiAlias;
                for (int i = 0; i < allCursorData.Length; i++) {
                    g.Clear(Color.Transparent);
                    CursorData cursorData = allCursorData[i];

                    // Draw base cursor shape
                    switch(cursorData.baseMode) {
                        case CursorData.LayerFillMode.BackColor: g.FillPolygon(Theme.Graphic.backBrush, cursorData.baseShape); break;
                        case CursorData.LayerFillMode.Gradient: g.FillPolygon(Theme.Gradients.vertical_50, cursorData.baseShape); break;
                        case CursorData.LayerFillMode.ForeColor: g.FillPolygon(Theme.Graphic.foreBrush, cursorData.baseShape); break;
                    }
                    g.DrawPolygon(Theme.Graphic.forePen, cursorData.baseShape);

                    // Draw cursor glare
                    switch (cursorData.glareMode) {
                        case CursorData.LayerFillMode.BackColor: g.FillPolygon(Theme.Graphic.backBrush, cursorData.glareShape); break;
                        case CursorData.LayerFillMode.Gradient: g.FillPolygon(Theme.Gradients.vertical_50, cursorData.glareShape); break;
                        case CursorData.LayerFillMode.ForeColor: g.FillPolygon(Theme.Graphic.foreBrush, cursorData.glareShape); break;
                    }

                    Save_BMP_to_CUR(renderBitmap, cursorData.Hotspot, i);
                }
            }
        }

        public static void ChangeMouse(CursorStates cState) {
            ChangeMouse((int)cState);
            currentState = cState;
        }

        public static void ChangeMouse(int index) {
            CursorData current = allCursorData[index];

            foreach(Form f in Application.OpenForms)
                f.Cursor = current.cursorRender;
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
