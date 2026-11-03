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

        [DefaultValue(0)]
        public Size CR_Size
        {
            get { return _cr_Size; }
            set { _cr_Size = value; SetScale(); }
        } // Original unscaled size
        Size _cr_Size;

        public float DPIScale = 1f;

        public System.Windows.Forms.Timer rateTimer;
        public bool updateQ = false;

        public void SetScale() {
            Size = CR_Size;
        }

        public SizeF characterRef_Size;
        public DigitalRainSetup rain;

        public AdvancedForm() {
            DoubleBuffered = true;

            BackColor = Theme.ColorScheme.BackColor;
            FormBorderStyle = FormBorderStyle.None;

            KeyPreview = true;

            Opacity = 0;
            WindowManager.RefocusWindow(this);
            WindowManager.AttachFocusEvent(this);

            CursorManage.ChangeMouse(CursorStates.Default, this);

            rateTimer = new System.Windows.Forms.Timer();
            rateTimer.Interval = 100;
            rateTimer.Tick += (s, e) => TryInvalidation();
            rateTimer.Start();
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

            // Fade window in if minimized & faded out
            if (Opacity <= 0 && WindowState == FormWindowState.Normal) {
                WindowManager.RefocusWindow(this);
            }

            if(Size.Width != 0) {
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
    }
}
