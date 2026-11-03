using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging.Effects;

namespace KC_Setup.Classes
{
    public static class GlowPatternGenerator {

        public static float[] SinValues = { 4.5f, 2.1f, 7.2f, 2.3f, 9.7f, 1.2f, 0.4f, 8.4f, 1.2f, 4.4f, 9.56f, 1.2f, 0.4f, 8.2f, 1.4f, 4.6f, 2.3f, 9.5f, 1.2f, 0.4f };
        public static float[] CSinValues = { 2.2f, 9.1f, 1.2f, 0.4f, 8.3f, 1.5f, 4.7f, 4.4f, 2.23f, 7.51f, .2f, 0.4f, 8.7f, 1.3f, 4.9f, 9.22f, 1.2f, 0.4f, 8f, 1f };

        public static Rectangle[] circles = new Rectangle[20];
        public static PointF[] circleDirectionBias = new PointF[20];
        public static float targetAnglePosition = 0.9f;

        public const int renderSize = 256;
        public static Bitmap render = new Bitmap(renderSize, renderSize);
        public static Bitmap fRender = new Bitmap(renderSize, renderSize);
        public static float inbetweenPhase = 0f;

        public static System.Windows.Forms.Timer tickTimer = new System.Windows.Forms.Timer();

        public static Action onTick;

        static GlowPatternGenerator() {
            InitializeCircles();
            tickTimer.Interval = 100;
            tickTimer.Tick += (s, e) => TimerTick();
        }

        public static void Restart() {
            tickTimer.Start();
        }

        public static void Stop() {
            tickTimer.Stop();
        }

        public static PointF GetTargetAnglePosition(int index) {
            return new PointF(((float)Math.Sin(targetAnglePosition * SinValues[index]) + 1f) / 2f, ((float)Math.Cos(targetAnglePosition * CSinValues[index]) + 1f) / 2f);
        }

        public static void TimerTick() {
            RefCircles();
            DrawRender();
            onTick?.Invoke();
        }

        public static void InitializeCircles() {
            for(int c = 0; c < circles.Length; c++) {
                PointF AnglePosition = GetTargetAnglePosition(c);
                int Xpos = (int)(renderSize * AnglePosition.X);
                int Ypos = (int)(renderSize * AnglePosition.Y);
                int Size = DigitalRain.rng.Next(renderSize / 8, renderSize / 4);
                circles[c] = new Rectangle(Xpos, Ypos, Size, Size);
            }
        }

        public static void RefCircles() {
            for (int c = 0; c < circles.Length; c++) {
                PointF AnglePosition = GetTargetAnglePosition(c);
                int Xpos = (int)(renderSize * AnglePosition.X);
                int Ypos = (int)(renderSize * AnglePosition.Y);

                int Size = circles[c].Width;
                circles[c] = new Rectangle(Xpos, Ypos, Size, Size);
            }
            targetAnglePosition += 0.001f;
        }

        public static void DrawRender() {
            using (Graphics g = Graphics.FromImage(render)) {
                g.Clear(Color.Transparent);
                for (int c = 0; c < circles.Length; c++) {
                    g.FillEllipse(Theme.Graphic.foreBrush, circles[c]); 
                }
            }
            BlurEffect blur = new BlurEffect(55, false);
            render.ApplyEffect(blur);
        }
    }
}
