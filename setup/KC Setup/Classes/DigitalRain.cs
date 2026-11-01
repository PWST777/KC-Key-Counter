using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Classes
{
    public static class DigitalRain {

        public static List<Bitmap> CharacterRenders = new List<Bitmap>();
        public static string characters = Resources.Misc.digitalRainCharacters;
        public static int char_count = Resources.Misc.digitalRainCharacters.Length;

        public static List<SolidBrush> OpacityRenders = new List<SolidBrush>();

        public static Color lastUsedBackColor;
        public static Color lastUsedForeColor;

        public static Random rng = new Random();

        public static short RandomChar() {
            int randomNr = rng.Next(char_count);
            return (short)randomNr;
        }
        
        public static void RenderCharacters(Color fore) {
            CharacterRenders?.Clear();

            for(int i = 0; i < char_count; i++) {
                char c = characters[i];
                SizeF charSize = TextRenderer.MeasureText(c.ToString(), Theme.Fonts.mainFont_12);

                Bitmap charRender = new Bitmap((int)charSize.Width + 3, (int)charSize.Height + 3);
                Point rendPoint = new Point(1, 1);

                using (Graphics g = Graphics.FromImage(charRender)) {
                    g.Clear(Color.Transparent);
                    TextRenderer.DrawText(g, c.ToString(), Theme.Fonts.mainFont_12, rendPoint, fore);
                }

                CharacterRenders.Add(charRender);
            }

            lastUsedForeColor = fore;
        }

        public static int GetBestOpacityBrushIndex(float opacity) {
            return (int)(opacity * 20f);
        }

        public static void RenderOpacityBrushes(Color back) {
            OpacityRenders.Clear();

            // To prevent constant creation of brushes for transparency, 20 different levels are made once instead
            for(int i = 0; i < 20; i++) {
                SolidBrush sb = new SolidBrush(Color.FromArgb(255 - (i * 13), back));
                OpacityRenders.Add(sb);
            }
        }
    }
}
