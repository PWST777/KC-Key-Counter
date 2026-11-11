using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KC_Setup.Classes.CursorManage;
using static KC_Setup.Classes.Theme;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace KC_Setup.Classes
{
    public class AdvancedForm : Form {

        public class DigitalRainSetup {
            public int columns;
            public int maxCharacters;
            public List<DigitalRainColumn> columnObjects = new List<DigitalRainColumn>();
            public AdvancedForm thisForm;

            public System.Windows.Forms.Timer tickTimer;

            public void Restart() {
                tickTimer.Start();
            }

            public void Stop() {
                tickTimer.Stop();
            }

            public DigitalRainSetup(Size form_size, SizeF characterBounds, AdvancedForm sender) {
                thisForm = sender;
                OnMainFormResize(form_size, characterBounds);

                tickTimer = new System.Windows.Forms.Timer();
                tickTimer.Interval = 100;
                tickTimer.Tick += (s, e) => OnTimerTick();
            }

            public void OnMainFormResize(Size form_size, SizeF characterBounds) {
                columns = (int)(form_size.Width / characterBounds.Width) + 1;

                columnObjects.Clear();

                maxCharacters = (int)(form_size.Height / characterBounds.Height) + 1;
                for (int i = 0; i < columns; i++) {
                    DigitalRainColumn obj_ref = new DigitalRainColumn(maxCharacters);
                    columnObjects.Add(obj_ref);
                }
            }

            public void OnTimerTick() {
                foreach(DigitalRainColumn drc in columnObjects) {
                    drc.OnTimerTick();
                }

                thisForm.QueToUpdate();
            }

        }

        public class DigitalRainColumn {
            public int maxCharacters;

            public List<short> allCharacters;
            public List<float> characterFadeLevel; // 1 - fore color <-...-> 0 - totally transparent

            public int ticksTillNewBeam = 0;
            public int currentBeamPosition = 0;

            public DigitalRainColumn(int mCharacters) {
                maxCharacters = mCharacters;

                allCharacters = new List<short>();
                characterFadeLevel = new List<float>();

                for (int i = 0; i < maxCharacters; i++) {
                    allCharacters.Add(0);
                    characterFadeLevel.Add(0);
                }
            }

            public void OnTimerTick() {
                ticksTillNewBeam--;
                if(ticksTillNewBeam <= 0) { // On beam reset
                    ticksTillNewBeam = DigitalRain.rng.Next(maxCharacters, maxCharacters * 2);
                    currentBeamPosition = 0;
                }

                currentBeamPosition++;
                for(int i = 0; i < maxCharacters; i++) {
                    if (i == currentBeamPosition) { // If at beam, make it 100% opaque and generate a new random character
                        allCharacters[i] = DigitalRain.RandomChar();
                        characterFadeLevel[i] = 1f;
                    } else { // If not, slowly get more transparent
                        if (characterFadeLevel[i] > 0f) characterFadeLevel[i] -= 0.05f;
                        else characterFadeLevel[i] = 0f;
                    }
                }
            }
        }

        public AdvancedForm dockParent;
        public bool Docked = false;

        public Action<float> opacityChanged;

        public Size CR_Size;

        public float DPIScale = 1f;

        public System.Windows.Forms.Timer rateTimer;
        public bool updateQ = false;

        public const int cGrip = 16;

        public Size defaultSizeH;

        public SizeF characterRef_Size;
        public DigitalRainSetup rain;

        public AdvancedForm() {
            DoubleBuffered = true;

            BackColor = Theme.ColorScheme.BackColor;
            FormBorderStyle = FormBorderStyle.None;

            KeyPreview = true;

            ChangeOpacity(0);
            WindowManager.RefocusWindow(this);
            WindowManager.AttachFocusEvent(this);

            rateTimer = new System.Windows.Forms.Timer();
            rateTimer.Interval = 100;
            rateTimer.Tick += (s, e) => TryInvalidation();
            rateTimer.Start();

            CursorManage.ChangeMouse(CursorStates.Default);
        }
        public void InitWindow(int w, int h) {
            CR_Size = new Size(w + 8, h + 8);
            defaultSizeH = new Size(w, h);
            Size = CR_Size;
        }

        public void ChangeOpacity(float opac) {
            Opacity = opac;
            opacityChanged?.Invoke(opac);
        }

        public void UpdateDPIScale() {
            DPIScale = Theme.UIScale;
            Size = new Size((int)(CR_Size.Width * DPIScale), (int)(CR_Size.Height * DPIScale));
            GetReferenceCharacterSize();
        }

        public void GetReferenceCharacterSize() {
            characterRef_Size = TextRenderer.MeasureText(DigitalRain.characters[50].ToString(), Theme.Fonts.mainFont_12);
            rain?.OnMainFormResize(Size, characterRef_Size);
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

            CR_Size = new Size((int)(Width / DPIScale), (int)(Height / DPIScale));

            // Fade window in if minimized & faded out
            if (Opacity <= 0 && WindowState == FormWindowState.Normal) {
                WindowManager.RefocusWindow(this);
            }

            if(Width != 0) {
                InitBackgrounds();
            }
        }

        public void InitBackgrounds() {
            // Initialize digital rain system
            GetReferenceCharacterSize();
            rain = new DigitalRainSetup(Size, characterRef_Size, this);
            OnBackgroundChanged();

            GlowPatternGenerator.onTick += QueToUpdate;
        }

        public void OnBackgroundChanged() {
            if (Theme.backModes.Fog_Glow_Background) GlowPatternGenerator.Restart(); else GlowPatternGenerator.Stop();
            if (Theme.backModes.Digital_Rain_Background) rain.Restart(); else rain.Stop();
            Invalidate();
        }

        public void QueToUpdate() {
            updateQ = true;
        }

        public void TryInvalidation() {
            if (updateQ) Invalidate();
            updateQ = false;
        }

        // Scales the form when the mouse is within the right bottom corner and a specific range
        // Code from: https://stackoverflow.com/questions/2575216/how-to-move-and-resize-a-form-without-a-border
        // Expanded upon from: https://stackoverflow.com/questions/80015216/how-to-set-a-custom-cursor-shape-when-handling-wm-nchittest

        const int HTBOTTOMRIGHT = 17;
        const int WM_SETCURSOR = 0x0020;
        const int WM_NCHITTEST = 0x0084;

        protected override void DefWndProc(ref Message m) {
            switch (m.Msg) {
                case WM_SETCURSOR:
                    if (m.WParam == Handle && (short)m.LParam.ToInt32() == HTBOTTOMRIGHT) {
                        m.Result = (IntPtr)1;
                        CursorManage.ChangeMouse(CursorStates.ResizeDiagLeft);
                        return;
                    }
                    break;
                case WM_NCHITTEST:
                    var pos = PointToClient(new Point(m.LParam.ToInt32()));
                    int _cGrip = (int)(cGrip * DPIScale);
                    if (pos.X >= ClientSize.Width - _cGrip && pos.Y >= ClientSize.Height - _cGrip) {
                        m.Result = (IntPtr)HTBOTTOMRIGHT;
                        return;
                    } else {
                        m.Result = (IntPtr)1;
                        CursorManage.ChangeMouse(CursorStates.Default);
                        return;
                    }
                    break;
            }
            base.DefWndProc(ref m);
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            if (Theme.backModes.Digital_Rain_Background) { // Digital rain drawing system
                using (Font fMain = Theme.Fonts.GetFontUsingSelection(Theme.Fonts.FontSelection.main_12)) {
                    Color back = Theme.ColorScheme.BackColor;

                    for (int col = 0; col < rain.columns; col++) {
                        DigitalRainColumn refr = rain.columnObjects[col];

                        for (int row = 0; row < rain.maxCharacters; row++) {
                            float fadeLevel = refr.characterFadeLevel[row];
                            if (fadeLevel <= 0f) continue;

                            Point drawPoint = new Point((int)(characterRef_Size.Width * col), (int)(characterRef_Size.Height * row));

                            // Draw character
                            g.DrawImage(DigitalRain.CharacterRenders[refr.allCharacters[row]], drawPoint);

                            // Draw opacity effect
                            if (fadeLevel != 1f) {
                                Rectangle bounds = new Rectangle(drawPoint.X, drawPoint.Y, (int)characterRef_Size.Width, (int)characterRef_Size.Height);
                                Color fadeColor = Color.FromArgb(255 - (byte)(255 * fadeLevel), back);

                                int IdealBrush = DigitalRain.GetBestOpacityBrushIndex(fadeLevel);
                                g.FillRectangle(DigitalRain.OpacityRenders[IdealBrush], bounds);
                            }
                        }
                    }
                }
            }
            if (Theme.backModes.Fog_Glow_Background) // Fog glow drawing system
                e.Graphics.DrawImage(GlowPatternGenerator.render, 0, 0, Width + 5, Height + 5);
        }

        public enum CenterLayoutAffection {
            Horizontal,
            Vertical,
            Both
        }

        public Point LayoutCenterPosition(Point pos, bool affectedByDPI = false, CenterLayoutAffection axisAffect = CenterLayoutAffection.Both) {
            float _DPIScale = (affectedByDPI) ? DPIScale : 1f;
            switch(axisAffect) {
                case CenterLayoutAffection.Horizontal: pos.X -= (int)((defaultSizeH.Width / 2) * _DPIScale); pos += new Size((int)(CR_Size.Width / 2 * _DPIScale), 0); break;
                case CenterLayoutAffection.Vertical: pos.Y -= (int)((defaultSizeH.Height / 2) * _DPIScale); pos += new Size(0, (int)(CR_Size.Height / 2 * _DPIScale)); break;
                case CenterLayoutAffection.Both: pos -= new Size((int)((defaultSizeH.Width / 2) * _DPIScale), (int)((defaultSizeH.Height / 2) * _DPIScale)); 
                    pos += new Size((int)(Width / (2 * DPIScale)), (int)(Height / (2 * DPIScale))); break;
            }
            return pos;
        }
    }
}
