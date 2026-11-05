using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static KC_Setup.Classes.CursorManage;
using static KC_Setup.Classes.Theme.ColorScheme;

namespace KC_Setup.Classes
{
    public static class Theme {

        public static List<ColorSchemePreset> ColorPresets = new List<ColorSchemePreset> {
            Define_ColorSchemePreset("Aq Aria", 4, 17, 20,   40, 220, 250,   212, 251, 255,   15, 82, 93),
            Define_ColorSchemePreset("Gt Gato", 10, 20, 5,   150, 255, 130,   217, 255, 210,   36, 93, 19),
            Define_ColorSchemePreset("Wr Fire", 20, 8, 3,   255, 140, 50,   255, 222, 207,   80, 20, 13),
            Define_ColorSchemePreset("Cl Ash", 24, 24, 24,   180, 180, 180,   220, 220, 210,   70, 70, 70),
            Define_ColorSchemePreset("Ox Pure", 16, 16, 16,   240, 240, 240,   230, 230, 225,   40, 40, 40),
            GenerateWindowsAccentColorScheme()
        };

        public static List<float> ScalePresets = new List<float> {
            0.8f,
            1f,
            1.25f,
            1.5f,
            1.75f,
            2f,
            2.5f
        };

        public static int UIScaleOption = 1;
        public static float UIScale = 1f;

        readonly static Bitmap bitRef = new Bitmap(1, 1);
        readonly static Graphics gRef = Graphics.FromImage(bitRef);

        public static ColorSchemePreset selectedCustom = 
            Define_ColorSchemePreset("Custom Preset", 20, 5, 14,   255, 100, 180,   255, 210, 230,  104, 31, 64);

        public static int currentSelectedPreset;
        public static Mode theme;

        public static bool HighContrast;

        public static readonly int bkgTypesCount = 2; // Count of the enum below cuz idk how else I should do this 3:

        public static Background backModes = new Background();

        public static class ColorScheme {

            public enum DisplayedModes {
                System_Default,
                Dark,
                Light
            }

            public enum Mode {
                Dark,
                Light
            }

            public static DisplayedModes tMode = DisplayedModes.System_Default;
            public static Mode systemDefault = GetWindowsTheme();

            public static Mode themeMode = systemDefault;
            public static int selectedPreset = 0;

            public static Color BackColor = Color.FromArgb(4, 17, 20); // Dark: 4, 17, 20 | Light: 212, 251, 255
            public static Color ForeColor = Color.FromArgb(40, 220, 250); // Dark: 40, 220, 250 | Light: 10, 55, 62

            public static void SetThemeMode(Mode ThemeMode) {
                SetColorTheme(selectedPreset, ThemeMode);
            }

            public static void SetThemeNumber(int ThemeNumber) {
                SetColorTheme(ThemeNumber, themeMode);
            }

            public static void SetColorTheme(int ThemeNumber, Mode ThemeMode) {
                selectedPreset = ThemeNumber;
                themeMode = ThemeMode;

                // If themeNumber = -1; then we use the current custom color scheme
                if (selectedPreset >= ColorPresets.Count) return;
                ColorSchemePreset preset;
                if (selectedPreset == -1) { preset = selectedCustom; }
                else {
                    preset = ColorPresets[selectedPreset];
                }

                switch (themeMode) {
                    case Mode.Dark: BackColor = preset.backColor_Dark.ToColor(); ForeColor = preset.foreColor_Dark.ToColor(); break;
                    case Mode.Light: BackColor = preset.backColor_Light.ToColor(); ForeColor = preset.foreColor_Light.ToColor(); break;
                }

                currentSelectedPreset = ThemeNumber;
                theme = ThemeMode;

                if (HighContrast) { 
                    ApplyHighContrast(ref BackColor); 
                    ApplyHighContrast(ref ForeColor); 
                }

                ChangeBackColor(BackColor);
                ChangeForeColor(ForeColor);
                RegenerateGradients();
            }
        }

        public static class Graphic {
            public static float outlineSize = 1f;
            public static Pen backPen = new Pen(ColorScheme.BackColor, outlineSize);
            public static SolidBrush backBrush = new SolidBrush(ColorScheme.BackColor);

            public static Pen backPen_35 = new Pen(Color.FromArgb(100, ColorScheme.BackColor), outlineSize); // Lower opacity
            public static SolidBrush backBrush_35 = new SolidBrush(Color.FromArgb(100, ColorScheme.BackColor));

            public static Pen forePen = new Pen(ColorScheme.ForeColor, outlineSize);
            public static SolidBrush foreBrush = new SolidBrush(ColorScheme.ForeColor);

            public static Pen forePen_35 = new Pen(Color.FromArgb(100 ,ColorScheme.ForeColor), outlineSize); // Lower opacity
            public static SolidBrush foreBrush_35 = new SolidBrush(Color.FromArgb(100, ColorScheme.ForeColor));
        }

        public static class Fonts {
            public static string refName = "Arial";
            public static Font mainFont_8 = new Font(refName, 8 * UIScale);
            public static Font mainFont_10 = new Font(refName, 10 * UIScale);
            public static Font mainFont_12 = new Font(refName, 12 * UIScale);

            public enum FontSelection {
                main_8,
                main_10,
                main_12
            }

            public static Font GetFontUsingSelection(FontSelection fs) {
                switch(fs) {
                    case FontSelection.main_8: return (Font)(mainFont_8.Clone());
                    case FontSelection.main_10: return (Font)(mainFont_10.Clone());
                    case FontSelection.main_12: return (Font)(mainFont_12.Clone());
                    default: return new Font("Arial", 10);
                }
            }
        }

        public static class Gradients {
            static PointF start = new PointF(0, 0);
            public static LinearGradientBrush horizontal_240 = new LinearGradientBrush(start, new PointF(240 * UIScale, 0), ColorScheme.BackColor, ColorScheme.ForeColor);
            public static LinearGradientBrush horizontal_480 = new LinearGradientBrush(start, new PointF(480 * UIScale, 0), ColorScheme.BackColor, ColorScheme.ForeColor);
            public static LinearGradientBrush horizontal_1920 = new LinearGradientBrush(start, new PointF(1920 * UIScale, 0), ColorScheme.BackColor, ColorScheme.ForeColor);

            public static LinearGradientBrush vertical_50 = new LinearGradientBrush(start, new PointF(0, 50 * UIScale), ColorScheme.BackColor, ColorScheme.ForeColor);
            public static LinearGradientBrush vertical_600 = new LinearGradientBrush(start, new PointF(0, 600 * UIScale), ColorScheme.BackColor, ColorScheme.ForeColor);
        }

        public static void ApplyHighContrast(ref Color color) {
            float h, s, l;
            RGBToHSL(color, out h, out s, out l);
            if (l >= 0.5f) l += (1f - l) / 2f;
            else if (l < 0.5f) l /= 2f;
            color = HSLToRBG(h, s, l);
        }

        public static void ChangeBackColor(Color back) {
            float outS = Graphic.outlineSize;
            ColorScheme.BackColor = back;

            Graphic.backPen?.Dispose();
            Graphic.backPen = new Pen(back, outS);

            Graphic.backBrush?.Dispose();
            Graphic.backBrush = new SolidBrush(back);

            Graphic.backPen_35 = new Pen(Color.FromArgb(100, back), outS);
            Graphic.backBrush_35 = new SolidBrush(Color.FromArgb(100, back));

            DigitalRain.RenderOpacityBrushes(back);
        }

        public static void ChangeForeColor(Color fore) {
            float outS = Graphic.outlineSize;
            ColorScheme.ForeColor = fore;

            Graphic.forePen?.Dispose();
            Graphic.forePen = new Pen(fore, outS);

            Graphic.foreBrush?.Dispose();
            Graphic.foreBrush = new SolidBrush(fore);

            Graphic.forePen_35 = new Pen(Color.FromArgb(100, fore), outS);
            Graphic.foreBrush_35 = new SolidBrush(Color.FromArgb(100, fore));

            DigitalRain.RenderCharacters(fore);
        }

        public static void UpdateFonts(string reference) {
            Fonts.mainFont_8 = new Font(reference, 8 * UIScale);
            Fonts.mainFont_10 = new Font(reference, 10 * UIScale);
            Fonts.mainFont_12 = new Font(reference, 12 * UIScale);
        }

        public static Mode DisplayedMode_toMode(DisplayedModes theme) {
            switch(theme) {
                case DisplayedModes.Dark: return Mode.Dark;
                case DisplayedModes.Light: return Mode.Light;
                default: return systemDefault;
            }
        }

        public static void ChangeThemeMode(Mode themeMode) {
            SetThemeMode(themeMode);
            InvalidateGraphic();
            PushToMainSave(SaveDataPushType.Theme_LightMode);
        }

        public static void ChangeThemeMode(DisplayedModes themeMode) {
            tMode = themeMode;
            ChangeThemeMode(DisplayedMode_toMode(themeMode));
        }

        public static void ChangeThemeIndex(int index) {
            SetThemeNumber(index);
            InvalidateGraphic();
            PushToMainSave(SaveDataPushType.Theme_LightMode);
        }

        public enum ExtraInvalidationActions {
            None = 0,
            ScaleUI = 1
        }

        public static void InvalidateGraphic(ExtraInvalidationActions action = ExtraInvalidationActions.None) {
            // Define actions
            bool rescaleDPI = (action == ExtraInvalidationActions.ScaleUI);

            // Theme actions
            if (rescaleDPI) UpdateDPIScale();

            // Regenerate all cursor renders
            CursorManage.RegenMouseRender();

            // Update all backgrounds
            UpdateAllBackgrounds();

            // Update form cursor
            CursorManage.ChangeMouse(CursorStates.Default);

            // Invalidate all forms and controls
            foreach (AdvancedForm form in Application.OpenForms) {
                form.Invalidate();
                form.BackColor = ColorScheme.BackColor;

                // Update screen DPI
                if (rescaleDPI) form.UpdateDPIScale();

                foreach (CR_Control control in form.Controls) {
                    control.Invalidate();

                    // Update screen DPI
                    if (rescaleDPI) control.UpdateDPIScale();
                }
            }
        }

        public static void UpdateAllBackgrounds() {
            // Invalidate all forms and controls
            foreach (AdvancedForm form in Application.OpenForms) {
                form.OnBackgroundChanged();
                form.BackColor = ColorScheme.BackColor;
            }

            if (backModes.Fog_Glow_Background) GlowPatternGenerator.DrawRender();
        }

        public static void SetOutlineSize() {
            float finalOutSize = UIScale;
            if (HighContrast) { finalOutSize *= 1.25f; finalOutSize++; }
            Graphic.outlineSize = finalOutSize;
        }

        public static void UpdateDPIScale() {
            UIScale = ScalePresets[UIScaleOption];

            UpdateFonts(Fonts.refName);
            SetOutlineSize();
            SetThemeNumber(selectedPreset);

            PushToMainSave(SaveDataPushType.UIScale);
        }

        public static void UpdateHighContrastMode() {
            InvalidateGraphic(ExtraInvalidationActions.ScaleUI);
            PushToMainSave(SaveDataPushType.HighContrast);
        }

        public static ColorSchemePreset GenerateWindowsAccentColorScheme() {
            Color baseColor = GetWindowsAccentColor();

            float h, s, l;
            RGBToHSL(baseColor, out h, out s, out l);

            ColorSchemePreset csp = new ColorSchemePreset();
            csp.backColor_Dark = new ColorSchemePreset.ColorS(HSLToRBG(h, s, 0.04f));
            csp.foreColor_Dark = new ColorSchemePreset.ColorS(HSLToRBG(h, s, 0.54f));
            csp.backColor_Light = new ColorSchemePreset.ColorS(HSLToRBG(h, s, 0.90f));
            csp.foreColor_Light = new ColorSchemePreset.ColorS(HSLToRBG(h, s, 0.23f));
            csp.name = "Windows Accent Colors";

            return csp;
        }

        public static Color GetWindowsAccentColor() {
            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240)) {
                try {
                    using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM");
                    if (key?.GetValue("AccentColor") is int dword) {
                        return Color.FromArgb(
                            (byte)(dword & 0xFF),
                            (byte)((dword >> 8) & 0xFF),
                            (byte)((dword >> 16) & 0xFF));
                    }
                } catch { /* do not crash */ }
            }
            return Color.FromArgb(0, 120, 215);
        }

        public static Mode GetWindowsTheme() {
            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 10240)) {
                try {
                    using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
                    if (key?.GetValue("AppsUseLightTheme") is int value)
                        return value == 0 ? Mode.Dark : Mode.Light;
                }
                catch { /* do not crash */ }
            }

            return Mode.Dark;
        }


        public static void DrawFormBorder(PaintEventArgs e, Form form, Image? cornerLogo, float sizeCoef = 1f) {
            Graphics g = e.Graphics;
            Rectangle rectBorder = new Rectangle(0, 0, form.Width - 1, form.Height - 1);
            g.DrawRectangle(Graphic.forePen_35, rectBorder); // Paint window border
            if (cornerLogo == null) return;

            float _UIScale = UIScale * sizeCoef;

            Rectangle Img_Bounds = new Rectangle(0, 0,
                (int)(cornerLogo.Width * _UIScale), (int)(cornerLogo.Height * _UIScale));

            g.DrawImage(cornerLogo, Img_Bounds);
            PointF corner1_logo = new PointF(Img_Bounds.Width + 1, 0);
            PointF corner2_logo = new PointF(Img_Bounds.Width + 1, Img_Bounds.Height + 1);
            PointF corner3_logo = new PointF(0, Img_Bounds.Height + 1);
            g.DrawLines(Graphic.forePen_35, corner1_logo, corner2_logo, corner3_logo); // Paint border around the title image

            float RectSize = UIScale * 4;
            for(int i = 0; i < 6; i++) {
                int xPoint = i % 3, yPoint = i / 3;
                if (i == 5) { xPoint = 0; yPoint = 2; }
                float drawPointX = rectBorder.Width - (RectSize * 1.5f * (xPoint + 1));
                float drawPointY = rectBorder.Height - (RectSize * 1.5f * (yPoint + 1));
                g.FillRectangle(Theme.Graphic.foreBrush, drawPointX, drawPointY, RectSize, RectSize);
            }
        }

        public static void ChangeCustomPresetName(Action<string> action = null) {
            WindowManager.OpenRenameForm(selectedCustom.name, action);
        }

        public static void RegenerateGradients() {
            PointF start = new PointF(0, 0);

            Gradients.horizontal_240?.Dispose();
            Gradients.horizontal_240 = new LinearGradientBrush(start, new PointF(240 * UIScale, 0), ColorScheme.BackColor, ColorScheme.ForeColor);
            Gradients.horizontal_480?.Dispose();
            Gradients.horizontal_480 = new LinearGradientBrush(start, new PointF(480 * UIScale, 0), ColorScheme.BackColor, ColorScheme.ForeColor);
            Gradients.horizontal_1920?.Dispose();
            Gradients.horizontal_1920 = new LinearGradientBrush(start, new PointF(1920 * UIScale, 0), ColorScheme.BackColor, ColorScheme.ForeColor);

            Gradients.vertical_50?.Dispose();
            Gradients.vertical_50 = new LinearGradientBrush(start, new PointF(0, 50 * UIScale), ColorScheme.BackColor, ColorScheme.ForeColor);
            Gradients.vertical_600?.Dispose();
            Gradients.vertical_600 = new LinearGradientBrush(start, new PointF(0, 500 * UIScale), ColorScheme.BackColor, ColorScheme.ForeColor);
        }

        public static Rectangle rectangleW_Padding(Rectangle rect, Padding padding) {
            int posX = rect.X + padding.Left;
            int posY = rect.Y + padding.Top;
            int sizeX = rect.Width - posX - padding.Right;
            int sizeY = rect.Height - posY - padding.Bottom;
            return new Rectangle(posX, posY, sizeX, sizeY);
        }

        public static Image ColorTint(Image img, Color clr) {
            ImageAttributes imageAttributes = new ImageAttributes();
            int width = img.Width;
            int height = img.Height;

            Bitmap bmp = new Bitmap(width, height);

            float colorR = clr.R / 255f;
            float colorG = clr.G / 255f;
            float colorB = clr.B / 255f;
            float colorA = clr.A / 255f;

            float[][] matrix = {
                new float[] { colorR, 0, 0, 0, 0 },
                new float[] { 0, colorG, 0, 0, 0 },
                new float[] { 0, 0, colorB, 0, 0 },
                new float[] { 0, 0, 0, colorA, 0 },
                new float[] { 0, 0, 0, 0, 1 }
            };

            ColorMatrix colorMatrix = new ColorMatrix(matrix);
            imageAttributes.SetColorMatrix( colorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

            using (Graphics g = Graphics.FromImage(bmp)) {
                Rectangle destination = new Rectangle(0, 0, width, height);

                g.DrawImage(img, destination);
                g.DrawImage(img, destination, 0, 0, width, height, GraphicsUnit.Pixel, imageAttributes);
            }

            return bmp;

        }

        /// <summary>Turns a HSL color into RBG (Hue must be in radians [0, 2pi])</summary>
        public static Color HSLToRBG(float hue, float saturation, float luminosity) {
            // Clamp hue to [0, 2pi]
            hue %= (float)Math.Tau;

            // Initial hue calculation
            float colorR = 0, colorG = 0, colorB = 0;

            float sectionLength = (float)Math.PI / 3.0f;
            int section = (int)(hue / sectionLength);
            float sectionProgress = (hue - section * sectionLength) / sectionLength;

            switch(section) {
                case 0: colorR = 1; colorG = sectionProgress; colorB = 0; break; // Going from Red to Yellow
                case 1: colorR = 1 - sectionProgress; colorG = 1; colorB = 0; break; // Going from Yellow to Green
                case 2: colorR = 0; colorG = 1; colorB = sectionProgress; break; // Going from Green to Aqua
                case 3: colorR = 0; colorG = 1 -sectionProgress; colorB = 1; break; // Going from Aqua to Blue
                case 4: colorR = sectionProgress; colorG = 0; colorB = 1; break; // Going from Blue to Magenta
                case 5: colorR = 1; colorG = 0; colorB = 1 - sectionProgress; break; // Going from Magenta to Red
            }

            // Manage saturation (max: rainbow color | min: 50% gray)
            float sat_differenceR = 0.5f - colorR;
            float sat_differenceG = 0.5f - colorG;
            float sat_differenceB = 0.5f - colorB;

            saturation = 1f - saturation;

            colorR += sat_differenceR * saturation;
            colorG += sat_differenceG * saturation;
            colorB += sat_differenceB * saturation;

            // Manage luminosity & return
            return AddLuminosity(colorR, colorG, colorB, luminosity);
        }

        public static Color AddLuminosity(Color _base, float luminosity) {
            float colorR = _base.R / 255f;
            float colorG = _base.G / 255f;
            float colorB = _base.B / 255f;

            return AddLuminosity(colorR, colorG, colorB, luminosity);
        }

        public static Color AddLuminosity(float colorR, float colorG, float colorB, float luminosity) {
            // Manage luminosity
            if(luminosity >= 0.5f) {
                float globalCoef = (luminosity - 0.5f) * 2f;
                float Rcoef = 1f - colorR; colorR += globalCoef * Rcoef;
                float Gcoef = 1f - colorG; colorG += globalCoef * Gcoef;
                float Bcoef = 1f - colorB; colorB += globalCoef * Bcoef;
            } else if (luminosity <= 0.5f) {
                float globalCoef = (0.5f - luminosity) * 2f;
                float Rcoef = colorR; colorR -= globalCoef * Rcoef;
                float Gcoef = colorG; colorG -= globalCoef * Gcoef;
                float Bcoef = colorB; colorB -= globalCoef * Bcoef;
            }

            // Clamp 0 -> 1
            if (colorR < 0f) colorR = 0f; else if (colorR > 1f) colorR = 1f;
            if (colorG < 0f) colorG = 0f; else if (colorG > 1f) colorG = 1f;
            if (colorB < 0f) colorB = 0f; else if (colorB > 1f) colorB = 1f;

            byte byte_R = (byte)(colorR * 255);
            byte byte_G = (byte)(colorG * 255);
            byte byte_B = (byte)(colorB * 255);

            return Color.FromArgb(byte_R, byte_G, byte_B);
        }

        public static void RGBToHSL(Color color, out float H, out float S, out float L) {
            // Normalized values
            float rVal = color.R / 255f;
            float gVal = color.G / 255f;
            float bVal = color.B / 255f;

            RGBToHSL(rVal, gVal, bVal, out H, out S, out L);
        }

        enum ColorChannels { // Helper enum
            r, g, b
        }

        public static void RGBToHSL(float r, float g, float b, out float H, out float S, out float L) {
            // To explain it 10x better, go to: https://en.wikipedia.org/wiki/HSL_and_HSV#Formal_derivation

            // Get the color channel with the biggest value
            float maxValue = r;
            ColorChannels maxChannel = ColorChannels.r;
            if (g > maxValue) { maxValue = g; maxChannel = ColorChannels.g; }
            if (b > maxValue) { maxValue = b; maxChannel = ColorChannels.b; }

            // Get the color channel with the biggest value
            float minValue = r;
            if (g < minValue) minValue = g;
            if (b < minValue) minValue = b;

            // Calculate lightness [0, 1]
            float lightness = (maxValue + minValue) / 2f;

            // Calculate saturation
            float coeficient = 1f - Math.Abs(0.5f - lightness) * 2f;
            float chroma = maxValue - minValue;

            float saturation = chroma;
            if (coeficient == 0f) { saturation = 0.5f; } // If 100% black or 100% white, set saturation to 50% (arbitrary)
            else { saturation /= coeficient; } // (if lightness is not perfectly 50% we need a coeficient to scale up saturation)
            /* Ex:
             * lightness = 0.50 ; r = 255, g = 128, b = 0  , we do 255 - 0   => 255 => 1.0f | since COEF: 1 - (Abs(0.5 - 0.50) * 2) = 1.0 | => 1.0 / 1.0 = Saturation: 1
             * lightness = 0.75 ; r = 255, g = 192, b = 128, we do 255 - 128 => 127 => ~.5f | since COEF: 1 - (Abs(0.5 - 0.75) * 2) = 0.5 | => ~.5 / 0.5 = Saturation: 1
             * lightness = 0.50 ; r = 192, g = 128, b = 64 , we do 192 - 64  => 127 => ~.5f | since COEF: 1 - (Abs(0.5 - 0.50) * 2) = 0.5 | => ~.5 / 1.0 = Saturation: 0.5
             */

            // Calculate hue
            float hue = 0;

            if (chroma != 0f) {
                switch (maxChannel) {
                    case ColorChannels.r: hue = ((g - b) / chroma + 6f) % 6f; break;
                    case ColorChannels.g: hue = (b - r) / chroma + 2f; break;
                    case ColorChannels.b: hue = (r - g) / chroma + 4f; break;
                }
            }

            hue *= (float)Math.PI * 0.3334f;

            // Final return
            H = hue;
            S = saturation;
            L = lightness;
        }

        public static SizeF MeasureString(string text, Font font) {
            return gRef.MeasureString(text, font);
        }

        public enum SaveDataPushType {
            Theme_LightMode, // For the theme number / Light mode
            CurrentCustomPreset, // For the current custom
            AllCustomPresets, // For all of the custom
            UIScale, // Selected UI Scale option
            Background, // Background changed
            HighContrast // High contrast option was changed
        }

        public static void PushToMainSave(SaveDataPushType dataType) {
            switch(dataType) {
                case SaveDataPushType.Theme_LightMode: {
                    SaveManage.settings.selectedSkinIndex = Theme.currentSelectedPreset;
                    SaveManage.settings.themeMode = (int)tMode;
                    break;
                }
                case SaveDataPushType.CurrentCustomPreset: {
                    SaveManage.settings.currentCustomPreset = selectedCustom;
                    break;
                }
                case SaveDataPushType.AllCustomPresets: {
                    // Code for all the custom presets
                    break;
                }
                case SaveDataPushType.UIScale: {
                    SaveManage.settings.selectedUIScaleIndex = UIScaleOption;
                    break;
                }
                case SaveDataPushType.Background: {
                    SaveManage.settings.backgroundMode = backModes;
                    break;
                }
                case SaveDataPushType.HighContrast: {
                    SaveManage.settings.highContrast = HighContrast;
                    break;
                }
            }

            SaveManage.SaveSettings();
        }

        public static ColorSchemePreset Define_ColorSchemePreset(string _name, byte r1, byte g1, byte b1, byte r2, byte g2, byte b2, byte r3, byte g3, byte b3, byte r4, byte g4, byte b4) {
            return new ColorSchemePreset { name = _name, backColor_Dark = new ColorSchemePreset.ColorS(r1, g1, b1), foreColor_Dark = new ColorSchemePreset.ColorS(r2, g2, b2), 
                backColor_Light = new ColorSchemePreset.ColorS(r3, g3, b3), foreColor_Light = new ColorSchemePreset.ColorS(r4, g4, b4) };
        }

    }

    public class ColorSchemePreset {

        // JSON serializable Color class
        public class ColorS {
            [JsonPropertyName("R")] public byte R { get; set; }
            [JsonPropertyName("G")] public byte G { get; set; }
            [JsonPropertyName("B")] public byte B { get; set; }

            public ColorS() { }

            public ColorS(Color c) {
                R = c.R; G = c.G; B = c.B;
            }

            public ColorS(byte _R, byte _G, byte _B) {
                R = _R; G = _G; B = _B;
            }

            public Color ToColor() {
                return Color.FromArgb(R, G, B);
            }
        }

        public ColorSchemePreset() { }

        [JsonPropertyName("skinName")] public string name { get; set; }

        [JsonPropertyName("backClr_D")] public ColorS backColor_Dark { get; set; }
        [JsonPropertyName("foreClr_D")] public ColorS foreColor_Dark { get; set; }

        [JsonPropertyName("backClr_L")] public ColorS backColor_Light { get; set; }
        [JsonPropertyName("foreClr_L")] public ColorS foreColor_Light { get; set; }
    }

    public class Background {
        [JsonPropertyName("Fog-Glow")] public bool Fog_Glow_Background { get; set; } = false;
        [JsonPropertyName("Digital-Rain")] public bool Digital_Rain_Background { get; set; } = false;

        public Background() { }
    }
}
