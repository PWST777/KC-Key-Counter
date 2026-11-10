using KC_Setup.Classes;
using KC_Setup.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KC_Setup.Classes.Theme;
using static KC_Setup.ColorSelectForm;
using static KC_Setup.Form1;

namespace KC_Setup.Forms
{
    public partial class CustomColorSchemeSelect : AdvancedForm
    {

        public Color d_backColor;
        public Color d_foreColor;
        public Color l_backColor;
        public Color l_foreColor;

        public string stringRef = "";
        public Action<Color[]> onSubmit;

        public List<string> toolStripHeaders = new List<string> { "File", "Edit" };

        public List<CR_ToolStrip.OptionData> File_toolStripOptions;

        public List<CR_ToolStrip.OptionData> Edit_toolStripOptions;

        public Rectangle TitleBounds = new Rectangle();
        public float TitleSizeCoef = 0.75f;

        public enum ColorType {
            D_BackColor,
            D_ForeColor,
            L_BackColor,
            L_ForeColor
        }

        public struct colorState {
            public Color _DbackColor;
            public Color _DforeColor;
            public Color _LbackColor;
            public Color _LforeColor;
        }

        public List<colorState> colorHistory = new List<colorState>();
        public int historyCap = 50;
        public int historySelect = 49;

        public void ManageMenuStripActions() {
            File_toolStripOptions = new List<CR_ToolStrip.OptionData> {
                new CR_ToolStrip.OptionData("Confirm", ConfirmSelection, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.None, Keys.Enter),
                new CR_ToolStrip.OptionData("Cancel", CancelSelection, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.None, Keys.Escape)
            };

            Edit_toolStripOptions = new List<CR_ToolStrip.OptionData> {
                new CR_ToolStrip.OptionData("Undo", UndoHistoryAction, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.Z),
                new CR_ToolStrip.OptionData("Redo", RedoHistoryAction, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.Y)
            };
        }

        public static class Objects_CustomColorSchemeSelect {
            public static CR_MenuStrip menuStrip;
            public static CR_FormButtons formButtons;

            public static CR_Button confirmButton;
            public static CR_Button cancelButton;
            public static CR_TextBox inputTextBox;
            
            public static CR_Panel previewPanel;
            public static CR_DummyObject dummyDark;

            public static CR_Panel previewPanel2;
            public static CR_DummyObject dummyLight;

            public static CR_Line templateLines;

            public static CR_Label back_label;
            public static CR_Label fore_label;
            public static CR_Label dark_label;
            public static CR_Label light_label;

            public static CR_ColorButton d_backColorB;
            public static CR_ColorButton d_foreColorB;
            public static CR_ColorButton l_backColorB;
            public static CR_ColorButton l_foreColorB;
        }


        public CustomColorSchemeSelect(string startName) {
            stringRef = startName;

            InitializeComponent();
            InitialFunctions();
        }

        public void InitialFunctions() {
            InitWindow(400, 213);

            InitialFormSetup();
            ManageMenuStripActions();
            InitializeObjects();
            RefreshDPIScale();
        }

        
        public void RefreshDPIScale() {
            if (DPIScale != Theme.UIScale)
                RegenWithDPIScale();
        }


        public void InitialFormSetup() {
            d_backColor = Theme.selectedCustom.backColor_Dark.ToColor();
            d_foreColor = Theme.selectedCustom.foreColor_Dark.ToColor();
            l_backColor = Theme.selectedCustom.backColor_Light.ToColor();
            l_foreColor = Theme.selectedCustom.foreColor_Light.ToColor();

            TitleBounds = new Rectangle(0, 0,
                (int)(Resources.Titles.Color_Scheme.Width * TitleSizeCoef), (int)(Resources.Titles.Color_Scheme.Height * TitleSizeCoef));

            colorState placeholder = new colorState { _DbackColor = d_backColor, _DforeColor = d_foreColor, _LbackColor = l_backColor, _LforeColor = l_foreColor };
            for (int i = 0; i < historyCap; i++) { // Fill up color history with the start color
                colorHistory.Add(placeholder);
            }
        }

        public void InitializeObjects() {
            Objects_CustomColorSchemeSelect.menuStrip = new CR_MenuStrip(this);
            Controls.Add(Objects_CustomColorSchemeSelect.menuStrip); 
            InitializeMenuStrip();

            Objects_CustomColorSchemeSelect.formButtons = new CR_FormButtons();
            Controls.Add(Objects_CustomColorSchemeSelect.formButtons);
            InitializeFormButtons();

            Objects_CustomColorSchemeSelect.confirmButton = new CR_Button();
            Controls.Add(Objects_CustomColorSchemeSelect.confirmButton);
            InitializeButtonObject();

            Objects_CustomColorSchemeSelect.cancelButton = new CR_Button();
            Controls.Add(Objects_CustomColorSchemeSelect.cancelButton);
            InitializeButton2Object();

            Objects_CustomColorSchemeSelect.inputTextBox = new CR_TextBox(stringRef);
            Controls.Add(Objects_CustomColorSchemeSelect.inputTextBox);
            InitializeTextBox();

            Objects_CustomColorSchemeSelect.previewPanel = new CR_Panel("Dark");
            Controls.Add(Objects_CustomColorSchemeSelect.previewPanel);
            /**/ Objects_CustomColorSchemeSelect.dummyDark = new CR_DummyObject();
            /**/ Objects_CustomColorSchemeSelect.previewPanel.Controls.Add(Objects_CustomColorSchemeSelect.dummyDark);

            Objects_CustomColorSchemeSelect.previewPanel2 = new CR_Panel("Light");
            Controls.Add(Objects_CustomColorSchemeSelect.previewPanel2);
            /**/ Objects_CustomColorSchemeSelect.dummyLight = new CR_DummyObject();
            /**/ Objects_CustomColorSchemeSelect.previewPanel2.Controls.Add(Objects_CustomColorSchemeSelect.dummyLight);

            InitializePreviewPanels();

            Objects_CustomColorSchemeSelect.templateLines = new CR_Line();
            Controls.Add(Objects_CustomColorSchemeSelect.templateLines);

            Objects_CustomColorSchemeSelect.back_label = new CR_Label("Back");
            Controls.Add(Objects_CustomColorSchemeSelect.back_label);

            Objects_CustomColorSchemeSelect.fore_label = new CR_Label("Fore");
            Controls.Add(Objects_CustomColorSchemeSelect.fore_label);

            Objects_CustomColorSchemeSelect.dark_label = new CR_Label("Dark");
            Controls.Add(Objects_CustomColorSchemeSelect.dark_label);

            Objects_CustomColorSchemeSelect.light_label = new CR_Label("Light");
            Controls.Add(Objects_CustomColorSchemeSelect.light_label);

            InitializeLineTemplate();

            Objects_CustomColorSchemeSelect.d_backColorB = new CR_ColorButton();
            Controls.Add(Objects_CustomColorSchemeSelect.d_backColorB);

            Objects_CustomColorSchemeSelect.d_foreColorB = new CR_ColorButton();
            Controls.Add(Objects_CustomColorSchemeSelect.d_foreColorB);

            Objects_CustomColorSchemeSelect.l_backColorB = new CR_ColorButton();
            Controls.Add(Objects_CustomColorSchemeSelect.l_backColorB);

            Objects_CustomColorSchemeSelect.l_foreColorB = new CR_ColorButton();
            Controls.Add(Objects_CustomColorSchemeSelect.l_foreColorB);

            InitializeColorButtons();

        }

        public void InitializeMenuStrip(bool initial = true) {
            var obj = Objects_CustomColorSchemeSelect.menuStrip; if (obj == null) return;

            Point position = new Point(TitleBounds.Width + 2, 1); // Start after the LCD Key Counter logo
            LayoutCenterPosition(position, false, CenterLayoutAffection.Vertical);
            obj.CR_Location = position;

            Size size = new Size(Width - TitleBounds.Width - 3, 21); // Start after the LCD Key Counter logo
            obj.CR_Size = size;

            if(initial) {
                // Assign all values
                obj.ChangeOptions(toolStripHeaders);
                obj.options[0].openToolStrip.ChangeOptions(File_toolStripOptions);
                obj.options[1].openToolStrip.ChangeOptions(Edit_toolStripOptions);
            }

            obj.Invalidate();
        }

        public void InitializeFormButtons(bool initial = true) {
            var obj = Objects_CustomColorSchemeSelect.formButtons; if (obj == null) return;
            obj.BringToFront();

            int WidthSize = 40;

            Point position = new Point(CR_Size.Width - WidthSize - 1, 1); // Top right corner
            obj.CR_Location = position;

            Size size = new Size(WidthSize, 31);
            obj.CR_Size = size;

            if(initial) {
                obj.buttonTypes = CR_FormButtons.ButtonTypes.Close;
                obj.InitializeButtons();
            }

            obj.Invalidate();
        }

        public void InitializeButtonObject(bool initial = true) {
            var obj = Objects_CustomColorSchemeSelect.confirmButton; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(CR_Size.Width - 75, 36); // Bottom-right corner before the 2nd button
            LayoutCenterPosition(position);
            obj.CR_Location = position;

            Size size = new Size(34, 34);
            obj.CR_Size = size;

            if(initial) {
                obj.type = CR_Button.ButtonType.Image;
                obj.image = Resources.Icons.ConfirmIcon;
                obj.tintedColor = true;

                obj.onClick += ConfirmSelection;
            }

            obj.Invalidate();
        }

        public void InitializeButton2Object(bool initial = true) {
            var obj = Objects_CustomColorSchemeSelect.cancelButton; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(CR_Size.Width - 38, 36); // Bottom-right corner before the 2nd button
            LayoutCenterPosition(position);
            obj.CR_Location = position;

            Size size = new Size(34, 34);
            obj.CR_Size = size;
            
            if(initial) {
                obj.type = CR_Button.ButtonType.Image;
                obj.image = Resources.Icons.CancelIcon;
                obj.tintedColor = true;

                obj.onClick += CancelSelection;
            }

            obj.Invalidate();
        }

        public void InitializeTextBox(bool initial = true) {
            var obj = Objects_CustomColorSchemeSelect.inputTextBox; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(TitleBounds.Width + 5, 36);
            obj.CR_Location = position;

            Size size = new Size(CR_Size.Width - TitleBounds.Width - 83, 34);
            obj.CR_Size = size;

            if(initial) {
                obj.placeholder = "Enter name...";
                obj.contentAlignment = ContentAlignment.MiddleLeft;
            }

            obj.Invalidate();
        }

        public void InitializeLineTemplate(bool initial = true) {
            // Line template design or whatever this wants to be ;-;
            var obj = Objects_CustomColorSchemeSelect.templateLines; if (obj == null) return;

            obj.BringToFront();

            int s_offset = (int)(UIScale + 0.5f);

            Point position = new Point(TitleBounds.Width + s_offset + 3, 73);
            obj.CR_Location = position;

            Size size = new Size(CR_Size.Width - TitleBounds.Width - 10, CR_Size.Height - 78);
            obj.CR_Size = size;

            PointF[] linePoints = new PointF[] {
                new PointF(54, 25),
                new PointF(78, size.Height / 2),
                new PointF(90, size.Height / 2),
                new PointF(78, size.Height / 2),
                new PointF(54, size.Height - 25),

                new PointF(size.Width - 54, 25),
                new PointF(size.Width - 78, size.Height / 2),
                new PointF(size.Width - 90, size.Height / 2),
                new PointF(size.Width - 78, size.Height / 2),
                new PointF(size.Width - 54, size.Height - 25),
                new PointF(54, 25)
            };
            obj.ChangePoints(linePoints);

            obj.Invalidate();

            // Back, fore, dark and light text objects
            var text1 = Objects_CustomColorSchemeSelect.back_label; if (text1 == null) return;
            var text2 = Objects_CustomColorSchemeSelect.fore_label; if (text2 == null) return;
            var text3 = Objects_CustomColorSchemeSelect.dark_label; if (text3 == null) return;
            var text4 = Objects_CustomColorSchemeSelect.light_label; if (text4 == null) return;

            text1.BringToFront();
            text2.BringToFront();
            text3.BringToFront();
            text4.BringToFront();

            Point position_text1 = new Point(TitleBounds.Width + size.Width / 2 - 18, 85);
            text1.CR_Location = position_text1;

            Point position_text2 = new Point(TitleBounds.Width + size.Width / 2 - 16, CR_Size.Height - 35);
            text2.CR_Location = position_text2;

            Point position_text3 = new Point(TitleBounds.Width + 20, 64 + (size.Height / 2));
            text3.CR_Location = position_text3;

            Point position_text4 = new Point(TitleBounds.Width + size.Width - 50, 64 + (size.Height / 2));
            text4.CR_Location = position_text4;

            text1.Invalidate();
            text2.Invalidate();
            text3.Invalidate();
            text4.Invalidate();
        }

        public void InitializePreviewPanels(bool initial = true) {
            var obj = Objects_CustomColorSchemeSelect.previewPanel; if (obj == null) return;
            var obj2 = Objects_CustomColorSchemeSelect.previewPanel2; if (obj2 == null) return;

            obj.BringToFront();
            obj2.BringToFront();

            Point position = new Point(6, TitleBounds.Height + 5);
            obj.CR_Location = position;

            Point position2 = new Point((TitleBounds.Width / 2) + 6, TitleBounds.Height + 5);
            obj2.CR_Location = position2;

            Size size = new Size((TitleBounds.Width / 2) - 7, Math.Min(CR_Size.Height - TitleBounds.Height - 10, 131));
            obj.CR_Size = size;

            Size size2 = new Size((TitleBounds.Width / 2) - 7, Math.Min(CR_Size.Height - TitleBounds.Height - 10, 131));
            obj2.CR_Size = size2;

            if(initial) {
                obj.UseCustomColorScheme = true;
                obj.drawBackground = true;
                obj.Custom_BackColor = d_backColor;
                obj.Custom_ForeColor = d_foreColor;

                obj2.UseCustomColorScheme = true;
                obj2.drawBackground = true;
                obj2.Custom_BackColor = l_backColor;
                obj2.Custom_ForeColor = l_foreColor;
            }

            obj.Invalidate();
            obj2.Invalidate();

            var obj_dummy = Objects_CustomColorSchemeSelect.dummyDark; if (obj_dummy == null) return;
            var obj_dummy2 = Objects_CustomColorSchemeSelect.dummyLight; if (obj_dummy2 == null) return;

            Point position3 = new Point(5, 18);
            obj_dummy.CR_Location = position3;
            obj_dummy2.CR_Location = position3;

            Size objSize = new Size(obj.CR_Size.Width - 10, obj.CR_Size.Height - 23);
            obj_dummy.CR_Size = objSize;

            Size obj2Size = new Size(obj2.CR_Size.Width - 10, obj2.CR_Size.Height - 23);
            obj_dummy2.CR_Size = obj2Size;

            if(initial) {
                obj_dummy.backColor = d_backColor;
                obj_dummy.foreColor = d_foreColor;

                obj_dummy2.backColor = l_backColor;
                obj_dummy2.foreColor = l_foreColor;
            }
        }

        public void InitializeColorButtons(bool initial = true) {
            var obj = Objects_CustomColorSchemeSelect.d_backColorB; if (obj == null) return;
            var obj2 = Objects_CustomColorSchemeSelect.d_foreColorB; if (obj2 == null) return;
            var obj3 = Objects_CustomColorSchemeSelect.l_backColorB; if (obj3 == null) return;
            var obj4 = Objects_CustomColorSchemeSelect.l_foreColorB; if (obj4 == null) return;

            obj.BringToFront();
            obj2.BringToFront();
            obj3.BringToFront();
            obj4.BringToFront();

            Point position = new Point(TitleBounds.Width + 5, 73);
            obj.CR_Location = position;

            Point position2 = new Point(TitleBounds.Width + 5, CR_Size.Height - 54);
            obj2.CR_Location = position2;

            Point position3 = new Point(CR_Size.Width - 54, 73);
            obj3.CR_Location = position3;

            Point position4 = new Point(CR_Size.Width - 54, CR_Size.Height - 54);
            obj4.CR_Location = position4;

            Size size = new Size(50, 50);
            obj.CR_Size = size;
            obj2.CR_Size = size;
            obj3.CR_Size = size;
            obj4.CR_Size = size;

            if(initial) {
                obj.objectColor = d_backColor;
                obj2.objectColor = d_foreColor;
                obj3.objectColor = l_backColor;
                obj4.objectColor = l_foreColor;

                obj.onClick += () => { SetColor(ColorType.D_BackColor); };
                obj2.onClick += () => { SetColor(ColorType.D_ForeColor); };
                obj3.onClick += () => { SetColor(ColorType.L_BackColor); };
                obj4.onClick += () => { SetColor(ColorType.L_ForeColor); };

                obj.Invalidate();
                obj2.Invalidate();
                obj3.Invalidate();
                obj4.Invalidate();
            }
        }

        public void SetColor(ColorType type) {
            // Send color selection action based on color needed
            Color sendColor = Color.Black;
            switch(type) {
                case ColorType.D_BackColor: sendColor = d_backColor; break;
                case ColorType.D_ForeColor: sendColor = d_foreColor; break;
                case ColorType.L_BackColor: sendColor = l_backColor; break;
                case ColorType.L_ForeColor: sendColor = l_foreColor; break;
            }
            WindowManager.OpenColorSelectForm(sendColor, (color) => { GetBackColor(color, type); });
        }

        public void GetBackColor(Color returned, ColorType type) {
            // Get back value based on type requested
            var obj = Objects_CustomColorSchemeSelect.d_backColorB;
            switch (type) {
                case ColorType.D_BackColor: {
                    d_backColor = returned;
                    obj = Objects_CustomColorSchemeSelect.d_backColorB;
                    break;
                }
                case ColorType.D_ForeColor: { 
                    d_foreColor = returned;
                    obj = Objects_CustomColorSchemeSelect.d_foreColorB;
                    break;
                }
                case ColorType.L_BackColor: { 
                    l_backColor = returned;
                    obj = Objects_CustomColorSchemeSelect.l_backColorB;
                    break; 
                }
                case ColorType.L_ForeColor: { 
                    l_foreColor = returned;
                    obj = Objects_CustomColorSchemeSelect.l_foreColorB;
                    break; 
                }
            }

            // Invalidate colorButton
            obj.objectColor = returned;
            obj.Invalidate();

            // Invalidate the previews & add to history
            InvalidatePreviews();
            AddHistoryAction();
        }

        public void InvalidateColorButtons() {
            var obj = Objects_CustomColorSchemeSelect.d_backColorB;
            var obj2 = Objects_CustomColorSchemeSelect.d_foreColorB;
            var obj3 = Objects_CustomColorSchemeSelect.l_backColorB;
            var obj4 = Objects_CustomColorSchemeSelect.l_foreColorB;

            obj.objectColor = d_backColor;
            obj2.objectColor = d_foreColor;
            obj3.objectColor = l_backColor;
            obj4.objectColor = l_foreColor;

            obj.Invalidate();
            obj2.Invalidate();
            obj3.Invalidate();
            obj4.Invalidate();
        }

        public void InvalidatePreviews() {
            var prev1 = Objects_CustomColorSchemeSelect.previewPanel;
            var prev2 = Objects_CustomColorSchemeSelect.previewPanel2;

            var prevW1 = Objects_CustomColorSchemeSelect.dummyDark;
            var prevW2 = Objects_CustomColorSchemeSelect.dummyLight;

            prev1.Custom_BackColor = d_backColor;
            prev1.Custom_ForeColor = d_foreColor;

            prevW1.backColor = d_backColor;
            prevW1.foreColor = d_foreColor;

            prev2.Custom_BackColor = l_backColor;
            prev2.Custom_ForeColor = l_foreColor;

            prevW2.backColor = l_backColor;
            prevW2.foreColor = l_foreColor;

            prev1.Invalidate();
            prev2.Invalidate();

            prevW1.Invalidate();
            prevW2.Invalidate();

            // Invalidate the object background
            Invalidate();
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);

            InitializeMenuStrip(false);
            InitializeFormButtons(false);
            InitializeButtonObject(false);
            InitializeButton2Object(false);

            InitializeTextBox(false);

            InitializePreviewPanels(false);

            InitializeLineTemplate(false);

            InitializeColorButtons(false);

        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Draw background for the preview panels
            Rectangle _TitleBounds = new Rectangle((int)(TitleBounds.X * DPIScale), (int)(TitleBounds.Y * DPIScale),
                (int)(TitleBounds.Width * DPIScale), (int)(TitleBounds.Height * DPIScale));

            Rectangle dark_area = new Rectangle(4, _TitleBounds.Height + 5, (_TitleBounds.Width / 2) - 3, Math.Min(Height - _TitleBounds.Height - 8, (int)(133 * DPIScale)));
            using (SolidBrush sb = new SolidBrush(d_backColor))
                g.FillRectangle(sb, dark_area);

            Rectangle light_area = new Rectangle((_TitleBounds.Width / 2) + 4, _TitleBounds.Height + 5, (_TitleBounds.Width / 2) - 3, Math.Min(Height - _TitleBounds.Height - 8, (int)(133 * DPIScale)));
            using (SolidBrush sb2 = new SolidBrush(l_backColor))
                g.FillRectangle(sb2, light_area);

            Theme.DrawFormBorder(e, this, Resources.Titles.Color_Scheme, TitleSizeCoef);
        }

        public void AddHistoryAction() {
            if (colorHistory.Count == 0) return;

            colorState newState = new colorState { 
                _DbackColor = d_backColor,
                _DforeColor = d_foreColor,
                _LbackColor = l_backColor,
                _LforeColor = l_foreColor,
            };

            int lastElem = historyCap - 1;

            for (int i = 0; i < lastElem; i++) {
                colorHistory[i] = colorHistory[i + 1];
            }
            colorHistory[lastElem] = newState;

            historySelect = historyCap - 1;
        }

        public void SetHistoryAction(int index) {
            colorState selected = colorHistory[index];
            d_backColor = selected._DbackColor;
            d_foreColor = selected._DforeColor;
            l_backColor = selected._LbackColor;
            l_foreColor = selected._LforeColor;

            InvalidateColorButtons();
            InvalidatePreviews();
        }

        public void UndoHistoryAction() {
            historySelect = Math.Max(historySelect - 1, 0);
            SetHistoryAction(historySelect);
        }

        public void RedoHistoryAction() {
            historySelect = Math.Min(historySelect + 1, historyCap - 1);
            SetHistoryAction(historySelect);
        }

        public void ConfirmSelection() {
            // Update the custom name & the Form1 object that holds it
            string newName = Objects_CustomColorSchemeSelect.inputTextBox.text;
            Objects_Form1.menuStrip.options[4].openToolStrip.options[1].expandSection.options[Theme.ColorPresets.Count].expandSection.options[0].Content = newName;

            byte r1 = d_backColor.R; byte g1 = d_backColor.G; byte b1 = d_backColor.B;
            byte r2 = d_foreColor.R; byte g2 = d_foreColor.G; byte b2 = d_foreColor.B;
            byte r3 = l_backColor.R; byte g3 = l_backColor.G; byte b3 = l_backColor.B;
            byte r4 = l_foreColor.R; byte g4 = l_foreColor.G; byte b4 = l_foreColor.B;

            Theme.selectedCustom = Define_ColorSchemePreset(newName, r1, g1, b1, r2, g2, b2, r3, g3, b3, r4, g4, b4);

            PushToMainSave(Theme.SaveDataPushType.CurrentCustomPreset);

            if (Theme.currentSelectedPreset == -1) Theme.ChangeThemeIndex(-1);
            WindowManager.CloseWindow(this);
        }

        public void CancelSelection() {
            WindowManager.CloseWindow(this);
        }

    }
}
