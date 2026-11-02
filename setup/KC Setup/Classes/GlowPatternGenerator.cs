using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Classes
{
    public static class GlowPatternGenerator {
        public static Rectangle[] circles = new Rectangle[10];

        public const int renderSize = 256;
        public static Bitmap render = new Bitmap(renderSize, renderSize);

        public static System.Windows.Forms.Timer tickTimer = new System.Windows.Forms.Timer();


        static GlowPatternGenerator() {
            InitializeCircles();
            tickTimer.Interval = 200;
            tickTimer.Tick += (s, e) => DrawRender();
        }

        public static void Restart() {
            tickTimer.Start();
        }

        public static void Stop() {
            tickTimer.Stop();
        }

        public static void InitializeCircles() {
            for(int c = 0; c < circles.Length; c++) {
                int Xpos = DigitalRain.rng.Next(20, renderSize - 20);
                int Ypos = DigitalRain.rng.Next(20, renderSize - 20);
                int Size = DigitalRain.rng.Next(renderSize / 12, renderSize / 6);
                circles[c] = new Rectangle(Xpos, Ypos, Size, Size);
            }
        }

        public static void DrawRender() {
            using (Graphics g = Graphics.FromImage(render)) {
                g.Clear(Theme.ColorScheme.BackColor);
                for(int c = 0; c < circles.Length; c++) {
                    g.FillEllipse(Theme.Graphic.foreBrush, circles[c]);
                }
            }
        }

        public static void ApplyBlur() {

        }

        // TODO: figure out blur n stuff

    }
}
