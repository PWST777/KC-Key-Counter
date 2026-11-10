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
using static KC_Setup.Controls.CR_TextBox;
using static KC_Setup.RenameForm;
using static System.Net.Mime.MediaTypeNames;

namespace KC_Setup
{
    public partial class ColorSelectForm : AdvancedForm
    {
        
        public Color startColor;

        public Color selectedColor;

        public Color[] rainbowColors = { Color.Red, Color.Yellow, Color.Lime, Color.Aqua, Color.Blue, Color.Magenta, Color.Red };

        public List<string> toolStripHeaders = new List<string> { "File", "Edit" };

        public List<CR_ToolStrip.OptionData> File_toolStripOptions;

        public List<CR_ToolStrip.OptionData> Edit_toolStripOptions;

        public Rectangle TitleBounds = new Rectangle();
        public float TitleSizeCoef = 0.75f;

        public Color baseColor = Color.White;
        public float luminosity = 0.5f;

        public Action<Color> confirmAction;

        public struct colorState {
            public Color color;
        }

        public List<colorState> colorHistory = new List<colorState>();
        public int historyCap = 50;
        public int historySelect = 49;

        public void ManageMenuStripActions() {
            File_toolStripOptions = new List<CR_ToolStrip.OptionData> {
                new CR_ToolStrip.OptionData("Confirm", ConfirmSelection, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.None, Keys.Enter),
                new CR_ToolStrip.OptionData("Cancel", CancelSelection, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.None, Keys.Escape),
                new CR_ToolStrip.OptionData("Reset Input", ResetInput, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.R)
            };

            Edit_toolStripOptions = new List<CR_ToolStrip.OptionData> {
                new CR_ToolStrip.OptionData("Undo", UndoHistoryAction, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.Z),
                new CR_ToolStrip.OptionData("Redo", RedoHistoryAction, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.Y)
            };
        }
        
        public static class Objects_ColorSelectForm {
            public static CR_MenuStrip menuStrip;
            public static CR_FormButtons formButtons;
            public static CR_ColorWheel colorWheel;
            public static CR_Slider luminositySlider;

            public static CR_TextBox hex_TextBox;
            public static CR_Label hex_Label;

            public static CR_Label rgb_Label;
            public static CR_Line rgb_Line;

            public static CR_TextBox r_TextBox;
            public static CR_Slider r_Slider;
            public static CR_TextBox g_TextBox;
            public static CR_Slider g_Slider;
            public static CR_TextBox b_TextBox;
            public static CR_Slider b_Slider;

            public static CR_Label hsl_Label;
            public static CR_Line hsl_Line;

            public static CR_TextBox h_TextBox;
            public static CR_Slider h_Slider;
            public static CR_TextBox s_TextBox;
            public static CR_Slider s_Slider;
            public static CR_TextBox l_TextBox;
            public static CR_Slider l_Slider;

            public static CR_Line bottom_Line;

            public static CR_ColorBox colorBox;
            public static CR_Button confirmButton;
            public static CR_Button cancelButton;
        }

        public ColorSelectForm(Color start, Action<Color> _confirmAction) {
            startColor = start;
            selectedColor = start;
            confirmAction = _confirmAction;

            InitializeComponent();
            InitialFunctions();
        }

        public void InitialFunctions() {
            InitWindow(372, 315);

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
            TitleBounds = new Rectangle(0, 0,
                (int)(Resources.Titles.Color_Select.Width * TitleSizeCoef), (int)(Resources.Titles.Color_Select.Height * TitleSizeCoef));

            colorState placeholder = new colorState { color = selectedColor };
            for(int i = 0; i < historyCap; i++) { // Fill up color history with the start color
                colorHistory.Add(placeholder);
            }
        }
        
        public void InitializeObjects() {
            Objects_ColorSelectForm.menuStrip = new CR_MenuStrip(this);
            Controls.Add(Objects_ColorSelectForm.menuStrip); 
            InitializeMenuStrip();

            Objects_ColorSelectForm.formButtons = new CR_FormButtons();
            Controls.Add(Objects_ColorSelectForm.formButtons);
            InitializeFormButtons();

            Objects_ColorSelectForm.colorWheel = new CR_ColorWheel();
            Controls.Add(Objects_ColorSelectForm.colorWheel);
            InitializeColorWheel();

            Objects_ColorSelectForm.luminositySlider = new CR_Slider();
            Controls.Add(Objects_ColorSelectForm.luminositySlider);
            InitializeLuminositySlider();


            Objects_ColorSelectForm.hex_TextBox = new CR_TextBox((97816234).ToString("X"));
            Controls.Add(Objects_ColorSelectForm.hex_TextBox);
            InitializeHex_Textbox();

            Objects_ColorSelectForm.hex_Label = new CR_Label("Hex");
            Controls.Add(Objects_ColorSelectForm.hex_Label);
            InitializeHex_Label();


            Objects_ColorSelectForm.rgb_Label = new CR_Label("RGB");
            Controls.Add(Objects_ColorSelectForm.rgb_Label);

            Objects_ColorSelectForm.rgb_Line = new CR_Line();
            Controls.Add(Objects_ColorSelectForm.rgb_Line);


            Objects_ColorSelectForm.r_TextBox = new CR_TextBox("255");
            Controls.Add(Objects_ColorSelectForm.r_TextBox);

            Objects_ColorSelectForm.r_Slider = new CR_Slider();
            Controls.Add(Objects_ColorSelectForm.r_Slider);

            Objects_ColorSelectForm.g_TextBox = new CR_TextBox("255");
            Controls.Add(Objects_ColorSelectForm.g_TextBox);

            Objects_ColorSelectForm.g_Slider = new CR_Slider();
            Controls.Add(Objects_ColorSelectForm.g_Slider);

            Objects_ColorSelectForm.b_TextBox = new CR_TextBox("255");
            Controls.Add(Objects_ColorSelectForm.b_TextBox);

            Objects_ColorSelectForm.b_Slider = new CR_Slider();
            Controls.Add(Objects_ColorSelectForm.b_Slider);


            Objects_ColorSelectForm.hsl_Label = new CR_Label("HSL");
            Controls.Add(Objects_ColorSelectForm.hsl_Label);

            Objects_ColorSelectForm.hsl_Line = new CR_Line();
            Controls.Add(Objects_ColorSelectForm.hsl_Line);


            Objects_ColorSelectForm.h_TextBox = new CR_TextBox("255");
            Controls.Add(Objects_ColorSelectForm.h_TextBox);

            Objects_ColorSelectForm.h_Slider = new CR_Slider();
            Controls.Add(Objects_ColorSelectForm.h_Slider);

            Objects_ColorSelectForm.s_TextBox = new CR_TextBox("255");
            Controls.Add(Objects_ColorSelectForm.s_TextBox);

            Objects_ColorSelectForm.s_Slider = new CR_Slider();
            Controls.Add(Objects_ColorSelectForm.s_Slider);

            Objects_ColorSelectForm.l_TextBox = new CR_TextBox("255");
            Controls.Add(Objects_ColorSelectForm.l_TextBox);

            Objects_ColorSelectForm.l_Slider = new CR_Slider();
            Controls.Add(Objects_ColorSelectForm.l_Slider);


            Objects_ColorSelectForm.bottom_Line = new CR_Line();
            Controls.Add(Objects_ColorSelectForm.bottom_Line);

            Objects_ColorSelectForm.colorBox = new CR_ColorBox();
            Controls.Add(Objects_ColorSelectForm.colorBox);
            InitializeColorBox();

            ColorInitializationFunctions(); // Initialize all the stuff necessary for the color system to work

            Objects_RenameForm.confirmButton = new CR_Button();
            Controls.Add(Objects_RenameForm.confirmButton);
            InitializeButtonObject();

            Objects_RenameForm.cancelButton = new CR_Button();
            Controls.Add(Objects_RenameForm.cancelButton);
            InitializeButton2Object();
        }

        public void ColorInitializationFunctions(bool initial = true) {
            baseColor = Color.White; // Variable used to not moddify the selectedColor

            InitializeRGB_HSL_Label(initial); // Initializes the 2 { RGB HSL } text labels
            InitializeRGB_HSL_Lines(initial); // Initializes the 3 lines between the 6 sliders

            Initialize_Textboxs(initial); // For all { R G B H S L } textbox elements
            Initialize_Sliders(initial); // For all { R G B H S L } slider elements

            InitColorWheelSystem(initial); // Add the color wheel + Lum slider event listeners

            UpdateRGB_HSLObjects(UpdatePriority.Updating_All, startColor); // Update all sliders & stuff

            ChangeLuminosityGradient(selectedColor); // Function useful to make the 2nd luma slider functional
        }

        public void InitializeMenuStrip(bool initial = true) {
            var obj = Objects_ColorSelectForm.menuStrip; if (obj == null) return;

            Point position = new Point(TitleBounds.Width + 2, 1); // Start after the LCD Key Counter logo
            obj.CR_Location = position;

            Size size = new Size(CR_Size.Width - TitleBounds.Width - 3, 21); // Start after the LCD Key Counter logo
            obj.CR_Size = size;

            // Assign all values
            if(initial) {
                obj.ChangeOptions(toolStripHeaders);
                obj.options[0].openToolStrip.ChangeOptions(File_toolStripOptions);
                obj.options[1].openToolStrip.ChangeOptions(Edit_toolStripOptions);
            }

            obj.Invalidate();
        }

        
        public void InitializeFormButtons(bool initial = true) {
            var obj = Objects_ColorSelectForm.formButtons; if (obj == null) return;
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

        public void InitializeColorWheel(bool initial = true) {
            var obj = Objects_ColorSelectForm.colorWheel; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(5, TitleBounds.Height + 35);
            obj.CR_Location = position;

            int avaliableWidth = TitleBounds.Width - 10;
            if(!initial) { avaliableWidth = Math.Max(CR_Size.Width - Math.Max(CR_Size.Width - (Objects_ColorSelectForm.r_TextBox.Location.X + 19), 169), TitleBounds.Width - 10); }
            int avaliableHeight = CR_Size.Height - (TitleBounds.Height + 40);

            int fSize = Math.Min(avaliableWidth, avaliableHeight);
            if (fSize < 50) fSize = 50;
            Size size = new Size(fSize, fSize);
            obj.CR_Size = size;

            obj.selectedColor = startColor;
            obj.InitElement(DPIScale);

            obj.Invalidate();
        }

        public void InitializeLuminositySlider(bool initial = true) {
            var obj = Objects_ColorSelectForm.luminositySlider; if (obj == null) return;
            var obj_colorWheel = Objects_ColorSelectForm.colorWheel; if (obj_colorWheel == null) return;
            obj.BringToFront();

            Point position = new Point(6, TitleBounds.Height + 7);
            obj.CR_Location = position;

            Size size = new Size(obj_colorWheel.CR_Size.Width - 2, 28);
            obj.CR_Size = size;

            if(initial) {
                obj.colors = new Color[3] { Color.Black, startColor, Color.White };
                obj.points = new float[3] { 0f, 0.5f, 1f };

                obj.handlePosition = 0.5f;
            }

            obj.UpdateHandlePosition(false);
        }

        
        public void InitializeHex_Textbox(bool initial = true) {
            var obj = Objects_ColorSelectForm.hex_TextBox; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(TitleBounds.Width + 5, 26);
            obj.CR_Location = position;

            Size size = new Size(CR_Size.Width - TitleBounds.Width - 49, 26);
            obj.CR_Size = size;

            if(initial) {
                obj.placeholder = "######";
                obj.contentAlignment = ContentAlignment.MiddleCenter;

                obj.stringConfirm += ModdifyHexValue;
            }

            obj.Invalidate();
        }

        public void InitializeHex_Label(bool initial = true) {
            var obj = Objects_ColorSelectForm.hex_Label; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(CR_Size.Width - 43, 34);
            obj.CR_Location = position;

            obj.Invalidate();
        }

        public void InitializeRGB_HSL_Label(bool initial = true) {
            var objRGB = Objects_ColorSelectForm.rgb_Label; if (objRGB == null) return;
            var objHSL = Objects_ColorSelectForm.hsl_Label; if (objHSL == null) return;
            var obj_colorWheel = Objects_ColorSelectForm.colorWheel; if (obj_colorWheel == null) return;
            objRGB.BringToFront();
            objHSL.BringToFront();

            int xOffset = Math.Max(obj_colorWheel.CR_Size.Width + 15, TitleBounds.Width + 5);

            int objSize = Math.Clamp((CR_Size.Height - 135) / 6, 20, 54) + 2;

            Point positionRGB = new Point(xOffset, 55);
            objRGB.CR_Location = positionRGB;

            Point positionHSL = new Point(xOffset, (64 + (objSize * 3)));
            objHSL.CR_Location = positionHSL;

            if(initial) {
                objRGB.ChangeFont(Theme.Fonts.FontSelection.main_8);
                objHSL.ChangeFont(Theme.Fonts.FontSelection.main_8);
            }

            objRGB.Invalidate();
            objHSL.Invalidate();
        }

        public void InitializeRGB_HSL_Lines(bool initial = true) {
            var obj1 = Objects_ColorSelectForm.rgb_Line; if (obj1 == null) return;
            var obj2 = Objects_ColorSelectForm.hsl_Line; if (obj2 == null) return;
            var obj3 = Objects_ColorSelectForm.bottom_Line; if (obj3 == null) return;

            obj1.BringToFront();
            obj2.BringToFront();
            obj3.BringToFront();

            // Location + Points for the 1st Line
            var rgbLabel = Objects_ColorSelectForm.rgb_Label; if (rgbLabel == null) return;

            SizeF textSize = Theme.MeasureString(rgbLabel.Content, Theme.Fonts.GetFontUsingSelection(rgbLabel.font));

            int line1_startX = rgbLabel.CR_Location.X + (int)(textSize.Width / DPIScale) + 3;
            int line1_Y = rgbLabel.CR_Location.Y + 5;

            Point line1_pos = new Point(line1_startX, line1_Y);
            obj1.CR_Location = line1_pos;

            int lineLength = (CR_Size.Width - 7) - line1_startX;

            Point line1_start = new Point(0, 0);
            Point line1_end = new Point(lineLength, 0);


            // Location + Points for the 2nd Line
            var hslLabel = Objects_ColorSelectForm.hsl_Label; if (hslLabel == null) return;

            SizeF textSize2 = Theme.MeasureString(hslLabel.Content, Theme.Fonts.GetFontUsingSelection(hslLabel.font));

            int line2_startX = hslLabel.CR_Location.X + (int)(textSize2.Width / DPIScale) + 3;
            int line2_Y = hslLabel.CR_Location.Y + 5;

            Point line2_pos = new Point(line2_startX, line2_Y);
            obj2.CR_Location = line2_pos;

            int lineLength2 = (CR_Size.Width - 7) - line2_startX;

            Point line2_start = new Point(0, 0);
            Point line2_end = new Point(lineLength2, 0);


            // Location + Points for the 3rd Line
            int line3_startX = rgbLabel.CR_Location.X;
            int line3_Y = line2_Y + (line2_Y - line1_Y) - 2;

            Point line3_pos = new Point(line3_startX, line3_Y);
            obj3.CR_Location = line3_pos;

            int lineLength3 = (CR_Size.Width - 7) - line3_startX;

            Point line3_start = new Point(0, 0);
            Point line3_end = new Point(lineLength3, 0);


            obj1.ChangePoints(line1_start, line1_end);
            obj2.ChangePoints(line2_start, line2_end);
            obj3.ChangePoints(line3_start, line3_end);

            obj1.Invalidate();
            obj2.Invalidate();
            obj3.Invalidate();
        }

        public void Initialize_Textboxs(bool initial = true) {
            var objR = Objects_ColorSelectForm.r_TextBox; if (objR == null) return;
            var objG = Objects_ColorSelectForm.g_TextBox; if (objG == null) return;
            var objB = Objects_ColorSelectForm.b_TextBox; if (objB == null) return;
            var objH = Objects_ColorSelectForm.h_TextBox; if (objH == null) return;
            var objS = Objects_ColorSelectForm.s_TextBox; if (objS == null) return;
            var objL = Objects_ColorSelectForm.l_TextBox; if (objL == null) return;
            var obj_colorWheel = Objects_ColorSelectForm.colorWheel; if (obj_colorWheel == null) return;   

            objR.BringToFront();
            objG.BringToFront();
            objB.BringToFront();
            objH.BringToFront();
            objS.BringToFront();
            objL.BringToFront();

            int xOffset = Math.Max(obj_colorWheel.CR_Size.Width + 15, TitleBounds.Width + 5);

            int objSize = Math.Clamp((CR_Size.Height - 135) / 6, 20, 54);

            Point positionR = new Point(xOffset, 71);
            objR.CR_Location = positionR;

            Point positionG = new Point(xOffset, 71 + (objSize));
            objG.CR_Location = positionG;

            Point positionB = new Point(xOffset, 71 + (objSize * 2));
            objB.CR_Location = positionB;

            Point positionH = new Point(xOffset, 86 + (objSize * 3));
            objH.CR_Location = positionH;

            Point positionS = new Point(xOffset, 86 + (objSize * 4));
            objS.CR_Location = positionS;

            Point positionL = new Point(xOffset, 86 + (objSize * 5));
            objL.CR_Location = positionL;

            Size size = new Size(46, objSize - 4);
            objR.CR_Size = size;
            objG.CR_Size = size;
            objB.CR_Size = size;
            objH.CR_Size = size;
            objS.CR_Size = size;
            objL.CR_Size = size;

            if(initial) {
                objR.characterLimit = 3;
                objG.characterLimit = 3;
                objB.characterLimit = 3;
                objH.characterLimit = 3;
                objS.characterLimit = 3;
                objL.characterLimit = 3;

                objR.placeholder = "RED";
                objG.placeholder = "GREEN";
                objB.placeholder = "BLUE";
                objH.placeholder = "HUE";
                objS.placeholder = "SATURATION";
                objL.placeholder = "LUMINOSITY";

                objR.contentAlignment = ContentAlignment.MiddleCenter;
                objG.contentAlignment = ContentAlignment.MiddleCenter;
                objB.contentAlignment = ContentAlignment.MiddleCenter;
                objH.contentAlignment = ContentAlignment.MiddleCenter;
                objS.contentAlignment = ContentAlignment.MiddleCenter;
                objL.contentAlignment = ContentAlignment.MiddleCenter;

                objR.stringConfirm += SetRTextBox;
                objG.stringConfirm += SetGTextBox;
                objB.stringConfirm += SetBTextBox;
                objH.stringConfirm += SetHTextBox;
                objS.stringConfirm += SetSTextBox;
                objL.stringConfirm += SetLTextBox;
            }

            objR.Invalidate();
            objG.Invalidate();
            objB.Invalidate();
            objH.Invalidate();
            objS.Invalidate();
            objL.Invalidate();
        }

        public void Initialize_Sliders(bool initial = true) {
            var objR = Objects_ColorSelectForm.r_Slider; if (objR == null) return;
            var objG = Objects_ColorSelectForm.g_Slider; if (objG == null) return;
            var objB = Objects_ColorSelectForm.b_Slider; if (objB == null) return;
            var objH = Objects_ColorSelectForm.h_Slider; if (objH == null) return;
            var objS = Objects_ColorSelectForm.s_Slider; if (objS == null) return;
            var objL = Objects_ColorSelectForm.l_Slider; if (objL == null) return;
            var obj_colorWheel = Objects_ColorSelectForm.colorWheel; if (obj_colorWheel == null) return;

            objR.BringToFront();
            objG.BringToFront();
            objB.BringToFront();
            objH.BringToFront();
            objS.BringToFront();
            objL.BringToFront();

            int xOffset = Math.Max(obj_colorWheel.CR_Size.Width + 65, TitleBounds.Width + 55);

            int objSize = Math.Clamp((CR_Size.Height - 135) / 6, 20, 54);

            Point positionR = new Point(xOffset, 71);
            objR.CR_Location = positionR;

            Point positionG = new Point(xOffset, 71 + objSize);
            objG.CR_Location = positionG;

            Point positionB = new Point(xOffset, 71 + (objSize * 2));
            objB.CR_Location = positionB;

            Point positionH = new Point(xOffset, 86 + (objSize * 3));
            objH.CR_Location = positionH;

            Point positionS = new Point(xOffset, 86 + (objSize * 4));
            objS.CR_Location = positionS;

            Point positionL = new Point(xOffset, 86 + (objSize * 5));
            objL.CR_Location = positionL;

            Size size = new Size(CR_Size.Width - xOffset - 4, objSize - 4);
            objR.CR_Size = size;
            objG.CR_Size = size;
            objB.CR_Size = size;
            objH.CR_Size = size;
            objS.CR_Size = size;
            objL.CR_Size = size;

            if(initial) {
                objR.colors = new Color[2] { Color.Black, Color.Red };
                objG.colors = new Color[2] { Color.Black, Color.Lime };
                objB.colors = new Color[2] { Color.Black, Color.Blue };

                objH.colors = new Color[7] { Color.Red, Color.Yellow, Color.Lime, Color.Cyan, Color.Blue, Color.Magenta, Color.Red };
                objS.colors = new Color[2] { Color.Gray, Color.Red };
                objL.colors = new Color[3] { Color.Black, Color.Red, Color.White };

                float[] points = { 0f, 1f };

                objR.points = points;
                objG.points = points;
                objB.points = points;
                objS.points = points;

                float[] pointsH = { 0f, 0.166f, 0.333f, 0.5f, 0.667f, 0.833f, 1f };
                objH.points = pointsH;

                float[] pointsL = { 0f, 0.5f, 1f };
                objL.points = pointsL;

                float h, s, l;
                Theme.RGBToHSL(selectedColor, out h, out s, out l);

                objR.handlePosition = selectedColor.R / 255f;
                objG.handlePosition = selectedColor.G / 255f;
                objB.handlePosition = selectedColor.B / 255f;
                objH.handlePosition = h;
                objS.handlePosition = s;
                objL.handlePosition = l;

                objR.onSliderPositioned += SetRColorSlider;
                objG.onSliderPositioned += SetGColorSlider;
                objB.onSliderPositioned += SetBColorSlider;
                objH.onSliderPositioned += SetHColorSlider;
                objS.onSliderPositioned += SetSColorSlider;
                objL.onSliderPositioned += SetLColorSlider;

                UpdateSliderColors(h, s, l);
            }
        }

        public void InitializeColorBox(bool initial = true) {
            var obj = Objects_ColorSelectForm.colorBox; if (obj == null) return;
            var obj_colorWheel = Objects_ColorSelectForm.colorWheel; if (obj_colorWheel == null) return;
            obj.BringToFront();

            int xOffset = obj_colorWheel.CR_Size.Width + 15;

            Point position = new Point(xOffset, CR_Size.Height - 40);
            obj.CR_Location = position;
            int horizontalScale = CR_Size.Width - xOffset - 82;
            Size size = new Size(horizontalScale, 36);
            obj.CR_Size = size;

            if(initial) {
                obj.mode = CR_ColorBox.DisplayMode.Two_Colors_Horizontal;
                obj.SetColors(selectedColor, startColor);
            }

            obj.Invalidate();
        }

        public void InitializeButtonObject(bool initial = true) {
            var obj = Objects_RenameForm.confirmButton; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(CR_Size.Width - 79, CR_Size.Height - 40);
            obj.CR_Location = position;

            Size size = new Size(36, 36);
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
            var obj = Objects_RenameForm.cancelButton; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(CR_Size.Width - 40, CR_Size.Height - 40);
            obj.CR_Location = position;

            Size size = new Size(36, 36);
            obj.CR_Size = size;

            if(initial) {
                obj.type = CR_Button.ButtonType.Image;
                obj.image = Resources.Icons.CancelIcon;
                obj.tintedColor = true;

                obj.onClick += CancelSelection;
            }

            obj.Invalidate();
        }

        public void ChangeLuminosityGradient(Color intermedtiate) {
            var obj = Objects_ColorSelectForm.luminositySlider; if (obj == null) return;
            obj.colors = new Color[3] { Color.Black, intermedtiate, Color.White };
            obj.Invalidate();
        }

        public void GetFinalColor() {
            if (baseColor == Color.White) return;
            selectedColor = Theme.AddLuminosity(baseColor, luminosity);
            AddHistoryAction();

            var obj_colorBox = Objects_ColorSelectForm.colorBox; if (obj_colorBox == null) return;

            obj_colorBox?.SetColors(selectedColor, startColor);
            obj_colorBox?.Invalidate();
        }

        public void OnColorWheelPosition(Color color, bool update_color = true) {
            ChangeLuminosityGradient(color);
            if (update_color) UpdateRGB_HSLObjects(UpdatePriority.Updating_Wheel);
        }

        public void OnLumaSliderPosition(float value, bool update_color = true) {
            var obj_lumaSlider = Objects_ColorSelectForm.luminositySlider; if (obj_lumaSlider == null) return;
            obj_lumaSlider.handlePosition = value;
            obj_lumaSlider.UpdateHandlePosition(false);
            var obj_colorWheel = Objects_ColorSelectForm.colorWheel; if (obj_colorWheel == null) return;
            obj_colorWheel.RegenRainbowBrush(value);
            if(update_color) UpdateRGB_HSLObjects(UpdatePriority.Updating_Wheel);
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);

            InitializeMenuStrip(false);
            InitializeFormButtons(false);
            InitializeColorWheel(false);
            InitializeLuminositySlider(false);
            InitializeHex_Textbox(false);
            InitializeHex_Label(false);
            InitializeColorBox(false);

            ColorInitializationFunctions(false); // Initialize all the stuff necessary for the color system to work

            InitializeButtonObject(false);
            InitializeButton2Object(false);
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Theme.DrawFormBorder(e, this, Resources.Titles.Color_Select, TitleSizeCoef);
        }

        public void ModdifyHexValue(string value) {
            try {
                int value_int = Convert.ToInt32(value, 16);
                int r = 0, g = 0, b = 0;

                if (value.Length == 3)
                { // 3 digit hex
                    r = ((value_int / 256) % 16) * 16;
                    g = ((value_int / 16) % 16) * 16;
                    b = ((value_int) % 16) * 16;
                }
                else if (value.Length == 6)
                { // 6 digit hex
                    r = (value_int / 65536) % 256;
                    g = (value_int / 256) % 256;
                    b = (value_int) % 256;
                }

                selectedColor = Color.FromArgb(r, g, b);
                AddHistoryAction();
                UpdateRGB_HSLObjects(UpdatePriority.Updating_TextBox_RGB); // I just use this as it updates everything + the HSL color
            } catch { 
                // idk mabye ill add something to this 
            }
        }

        public void InitColorWheelSystem(bool initial = true) {
            if (!initial) return;
            var obj_colorWheel = Objects_ColorSelectForm.colorWheel;
            var obj_Lslider = Objects_ColorSelectForm.luminositySlider;

            obj_colorWheel.onColorPositioned += (color) => OnColorWheelPosition(color);
            obj_Lslider.onSliderPositioned += (value) => OnLumaSliderPosition(value);

            obj_colorWheel.onColorMove += (color) => { baseColor = color; GetFinalColor(); };
            obj_Lslider.onSliderMove += (value) => { luminosity = value; GetFinalColor(); };
        }

        public void SetRColorSlider(float value) {
            int rValue = (int)(value * 255f);
            selectedColor = Color.FromArgb(rValue, selectedColor.G, selectedColor.B);
            AddHistoryAction();
            UpdateRGB_HSLObjects(UpdatePriority.Updating_RGB);
        }

        public void SetGColorSlider(float value) {
            int gValue = (int)(value * 255f);
            selectedColor = Color.FromArgb(selectedColor.R, gValue, selectedColor.B);
            AddHistoryAction();
            UpdateRGB_HSLObjects(UpdatePriority.Updating_RGB);
        }

        public void SetBColorSlider(float value) {
            int bValue = (int)(value * 255f);
            selectedColor = Color.FromArgb(selectedColor.R, selectedColor.G, bValue);
            AddHistoryAction();
            UpdateRGB_HSLObjects(UpdatePriority.Updating_RGB);
        }

        public void SetHColorSlider(float h_value) {
            float s_value = Objects_ColorSelectForm.s_Slider.handlePosition;
            float l_value = Objects_ColorSelectForm.l_Slider.handlePosition;
            h_value *= (float)Math.Tau;
            UpdateRGB_HSLObjects(UpdatePriority.Updating_HSL, h_value, s_value, l_value);
        }

        public void SetSColorSlider(float s_value) {
            float h_value = Objects_ColorSelectForm.h_Slider.handlePosition;
            float l_value = Objects_ColorSelectForm.l_Slider.handlePosition;
            h_value *= (float)Math.Tau;
            UpdateRGB_HSLObjects(UpdatePriority.Updating_HSL, h_value, s_value, l_value);
        }

        public void SetLColorSlider(float l_value) {
            float s_value = Objects_ColorSelectForm.s_Slider.handlePosition;
            float h_value = Objects_ColorSelectForm.h_Slider.handlePosition;
            h_value *= (float)Math.Tau;
            UpdateRGB_HSLObjects(UpdatePriority.Updating_HSL, h_value, s_value, l_value);
        }


        public void SetRTextBox(string value) {
            int rValue = 0;
            if(int.TryParse(value, out rValue)) {
                selectedColor = Color.FromArgb(rValue, selectedColor.G, selectedColor.B);
                AddHistoryAction();
                UpdateRGB_HSLObjects(UpdatePriority.Updating_TextBox_RGB);
            }
        }

        public void SetGTextBox(string value) {
            int gValue = 0;
            if (int.TryParse(value, out gValue)) {
                selectedColor = Color.FromArgb(selectedColor.R, gValue, selectedColor.B);
                AddHistoryAction();
                UpdateRGB_HSLObjects(UpdatePriority.Updating_TextBox_RGB);
            }
        }

        public void SetBTextBox(string value) {
            int bValue = 0;
            if (int.TryParse(value, out bValue)) {
                selectedColor = Color.FromArgb(selectedColor.R, selectedColor.G, bValue);
                AddHistoryAction();
                UpdateRGB_HSLObjects(UpdatePriority.Updating_TextBox_RGB);
            }
        }

        public void SetHTextBox(string value) {
            int h_value = 0;
            if(int.TryParse(value, out h_value)) {
                float s_value = Objects_ColorSelectForm.s_Slider.handlePosition;
                float l_value = Objects_ColorSelectForm.l_Slider.handlePosition;
                float norm_h = h_value / 360f;
                UpdateRGB_HSLObjects(UpdatePriority.Updating_TextBox_HSL, norm_h, s_value, l_value);
            }
        }

        public void SetSTextBox(string value) {
            int s_value = 0;
            if(int.TryParse(value, out s_value)) {
                float h_value = Objects_ColorSelectForm.h_Slider.handlePosition;
                float l_value = Objects_ColorSelectForm.l_Slider.handlePosition;
                float norm_s = s_value / 100f;
                UpdateRGB_HSLObjects(UpdatePriority.Updating_TextBox_HSL, h_value, norm_s, l_value);
            }
        }

        public void SetLTextBox(string value) {
            int l_value = 0;
            if(int.TryParse(value, out l_value)) {
                float h_value = Objects_ColorSelectForm.h_Slider.handlePosition;
                float s_value = Objects_ColorSelectForm.s_Slider.handlePosition;
                float norm_l = l_value / 100f;
                UpdateRGB_HSLObjects(UpdatePriority.Updating_TextBox_HSL, h_value, s_value, norm_l);
            }
        }

        public enum UpdatePriority {
            Updating_HSL, // use this when updating the h, s or l value / slider
            Updating_RGB, // use this when updating the r, g or b value / slider
            Updating_Wheel, // use this when updating the values from the color wheel / 2nd luma slider / the hex textBox
            Updating_TextBox_RGB, // use this when updating the values from any RGB textBox
            Updating_TextBox_HSL, // use this when updating the values from any HSL textBox
            Updating_All // use this whenever you js wanna update everything with no strings attached (approved by pymaws)
        }

        public void UpdateRGB_HSLObjects(UpdatePriority uPriority, Color color) {
            float h, s, l;
            Theme.RGBToHSL(color, out h, out s, out l);
            UpdateRGB_HSLObjects(uPriority, h, s, l);
        }

        public void UpdateRGB_HSLObjects(UpdatePriority uPriority, float _h = 0, float _s = 0, float _l = 0) {

            // Only update functions that need updating based on what we're changing
            float h = _h, s = _s, l = _l;

            if(uPriority == UpdatePriority.Updating_RGB) {
                Theme.RGBToHSL(selectedColor, out h, out s, out l);
                UpdateHSLObjects(h, s, l, true);
            } else if(uPriority == UpdatePriority.Updating_HSL) {
                UpdateRGBObjects(h, s, l);
                selectedColor = Theme.HSLToRBG(h, s, l);
                AddHistoryAction();
            } else if(uPriority == UpdatePriority.Updating_Wheel || uPriority == UpdatePriority.Updating_TextBox_RGB) {
                Theme.RGBToHSL(selectedColor, out h, out s, out l);
                UpdateHSLObjects(h, s, l, true);
                UpdateRGBObjects(h, s, l);
            } else if(uPriority == UpdatePriority.Updating_TextBox_HSL) {
                UpdateHSLObjects(h, s, l);
                UpdateRGBObjects(h, s, l);
                h *= (float)Math.Tau;
                selectedColor = Theme.HSLToRBG(h, s, l);
                AddHistoryAction();
            } else if(uPriority == UpdatePriority.Updating_All) {
                UpdateHSLObjects(h, s, l, true);
                UpdateRGBObjects(h, s, l);
            }

            UpdateSliderColors(h, s, l);
            if(uPriority != UpdatePriority.Updating_Wheel) 
                UpdateColorWheel_LumaSlider(h, s, l);
        }

        public void UpdateHSLObjects(float h, float s, float l, bool fagmode = false) {
            if(fagmode) h /= (float)Math.Tau;
            var obj_hSlider = Objects_ColorSelectForm.h_Slider; if (obj_hSlider == null) return;
            obj_hSlider.handlePosition = h;

            var obj_sSlider = Objects_ColorSelectForm.s_Slider; if (obj_sSlider == null) return;
            obj_sSlider.handlePosition = s;

            var obj_lSlider = Objects_ColorSelectForm.l_Slider; if (obj_lSlider == null) return;
            obj_lSlider.handlePosition = l;
        }

        public void UpdateRGBObjects(float h, float s, float l) {
            Color _selectedColor = Theme.HSLToRBG(h, s, l);

            var obj_rSlider = Objects_ColorSelectForm.r_Slider; if (obj_rSlider == null) return;
            obj_rSlider.handlePosition = (_selectedColor.R / 255f);

            var obj_gSlider = Objects_ColorSelectForm.g_Slider; if (obj_gSlider == null) return;
            obj_gSlider.handlePosition = (_selectedColor.G / 255f);

            var obj_bSlider = Objects_ColorSelectForm.b_Slider; if (obj_bSlider == null) return;
            obj_bSlider.handlePosition = (_selectedColor.B / 255f);
        }

        public void UpdateSliderColors() {
            float h, s, l;
            Theme.RGBToHSL(selectedColor, out h, out s, out l);
            UpdateSliderColors(h, s, l);
        }

        public void UpdateColorWheel_LumaSlider(float hue, float sat, float lum) {
            var obj_colorWheel = Objects_ColorSelectForm.colorWheel; if (obj_colorWheel == null) return;
            var obj_Lslider = Objects_ColorSelectForm.luminositySlider; if (obj_Lslider == null) return;

            obj_Lslider.handlePosition = lum;

            // Offset the hue in the hexagon by 90 degrees
            float hue_offset = hue + (float)Math.PI * 1.5f;
            hue_offset %= (float)Math.Tau;

            // Calculate point on hexagon based on h and s
            float maxRadius = obj_colorWheel.GetRadiusOnHexagon(hue_offset);
            float finalRadius = sat * maxRadius;
            float center = obj_colorWheel.size / 2;

            PointF finalPoint = new PointF((float)Math.Cos(hue_offset) * finalRadius, (float)Math.Sin(hue_offset) * finalRadius);
            finalPoint.X += center;
            finalPoint.Y += center;

            obj_colorWheel.GetHexagonHandle(finalPoint);

            // Update elements
            Color intermediate = Theme.HSLToRBG(hue, sat, 0.5f);

            // Functions are not allowed to moddify the color once more as their values are being driven by the sliders
            OnLumaSliderPosition(lum, false);

            baseColor = intermediate;
            obj_colorWheel.selectedColor = intermediate;
            OnColorWheelPosition(intermediate, false);
        }

        public void UpdateSliderColors(float hue, float sat, float lum) {
            // R Slider
            var obj_rSlider = Objects_ColorSelectForm.r_Slider; if (obj_rSlider == null) return;
            Color r_colorMin = Color.FromArgb(0, selectedColor.G, selectedColor.B);
            Color r_colorMax = Color.FromArgb(255, selectedColor.G, selectedColor.B);
            obj_rSlider.colors = new Color[2] { r_colorMin, r_colorMax };
            obj_rSlider.UpdateHandlePosition(false);

            // G Slider
            var obj_gSlider = Objects_ColorSelectForm.g_Slider; if (obj_gSlider == null) return;
            Color g_colorMin = Color.FromArgb(selectedColor.R, 0, selectedColor.B);
            Color g_colorMax = Color.FromArgb(selectedColor.R, 255, selectedColor.B);
            obj_gSlider.colors = new Color[2] { g_colorMin, g_colorMax };
            obj_gSlider.UpdateHandlePosition(false);

            // B Slider
            var obj_bSlider = Objects_ColorSelectForm.b_Slider; if (obj_bSlider == null) return;
            Color b_colorMin = Color.FromArgb(selectedColor.R, selectedColor.G, 0);
            Color b_colorMax = Color.FromArgb(selectedColor.R, selectedColor.G, 255);
            obj_bSlider.colors = new Color[2] { b_colorMin, b_colorMax };
            obj_bSlider.UpdateHandlePosition(false);

            // H Slider
            var obj_hSlider = Objects_ColorSelectForm.h_Slider; if (obj_hSlider == null) return;
            Color[] surround = new Color[7];

            // Make the luminosity effect have ~50% opacity
            float luminosity = (lum - 0.5f) / 2 + 0.5f;

            for (int i = 0; i < 7; i++) {
                surround[i] = Theme.AddLuminosity(rainbowColors[i], luminosity);
            }

            obj_hSlider.colors = surround;
            obj_hSlider.UpdateHandlePosition(false);

            // S Slider
            var obj_sSlider = Objects_ColorSelectForm.s_Slider; if (obj_sSlider == null) return;
            Color s_colorMin = Color.FromArgb(128, 128, 128);
            Color s_colorMax = Theme.HSLToRBG(hue, 1, (0.5f + lum) / 2f); // Luminosity effect is at 50% opacity
            obj_sSlider.colors = new Color[2] { s_colorMin, s_colorMax };
            obj_sSlider.UpdateHandlePosition(false);

            // L Slider
            var obj_lSlider = Objects_ColorSelectForm.l_Slider; if (obj_lSlider == null) return;
            Color l_colorMid = Theme.HSLToRBG(hue, (1f + sat) / 2f, 0.5f); // Saturation effect is at 50% opacity
            obj_lSlider.colors = new Color[3] { Color.Black, l_colorMid, Color.White };
            obj_lSlider.UpdateHandlePosition(false);

            var obj_colorBox = Objects_ColorSelectForm.colorBox; if (obj_colorBox == null) return;
            obj_colorBox.SetColors(selectedColor, startColor);
            obj_colorBox.Invalidate();


            // R Textbox
            var obj_rTextBox = Objects_ColorSelectForm.r_TextBox; if (obj_rTextBox == null) return;
            obj_rTextBox.text = selectedColor.R + "";
            obj_rTextBox.Invalidate();

            // G Textbox
            var obj_gTextBox = Objects_ColorSelectForm.g_TextBox; if (obj_gTextBox == null) return;
            obj_gTextBox.text = selectedColor.G + "";
            obj_gTextBox.Invalidate();

            // B Textbox
            var obj_bTextBox = Objects_ColorSelectForm.b_TextBox; if (obj_bTextBox == null) return;
            obj_bTextBox.text = selectedColor.B + "";
            obj_bTextBox.Invalidate();

            // H Textbox
            var obj_hTextBox = Objects_ColorSelectForm.h_TextBox; if (obj_hTextBox == null) return;
            obj_hTextBox.text = (int)(hue * 57.296f) + "";
            obj_hTextBox.Invalidate();

            // S Textbox
            var obj_sTextBox = Objects_ColorSelectForm.s_TextBox; if (obj_sTextBox == null) return;
            obj_sTextBox.text = (int)(sat * 100) + "";
            obj_sTextBox.Invalidate();

            // L Textbox
            var obj_lTextBox = Objects_ColorSelectForm.l_TextBox; if (obj_lTextBox == null) return;
            obj_lTextBox.text = (int)(lum * 100) + "";
            obj_lTextBox.Invalidate();

            // Hex Textbox
            var obj_hexTextbox = Objects_ColorSelectForm.hex_TextBox; if (obj_hexTextbox == null) return;
            obj_hexTextbox.text = selectedColor.R.ToString("X2") + selectedColor.G.ToString("X2") + selectedColor.B.ToString("X2");
            obj_hexTextbox.Invalidate();
        }

        public void ConfirmSelection() {
            confirmAction?.Invoke(selectedColor);
            WindowManager.CloseWindow(this);
        }

        public void CancelSelection() {
            WindowManager.CloseWindow(this);
        }

        public void ResetInput() {
            selectedColor = startColor;
            AddHistoryAction();
            ColorInitializationFunctions();
        }

        public void AddHistoryAction() {
            if (colorHistory.Count == 0) return;

            colorState newState = new colorState() { color = selectedColor };

            int lastElem = historyCap - 1;

            for (int i = 0; i < lastElem; i++) {
                colorHistory[i] = colorHistory[i + 1];
            }
            colorHistory[lastElem] = newState;

            historySelect = historyCap - 1;
        }

        public void SetHistoryAction(int index) {
            selectedColor = colorHistory[index].color;
            float h, s, l;
            Theme.RGBToHSL(selectedColor, out h, out s, out l);
            UpdateRGB_HSLObjects(UpdatePriority.Updating_All, h, s, l);
        }

        public void UndoHistoryAction() {
            historySelect = Math.Max(historySelect - 1, 0);
            SetHistoryAction(historySelect);
        }

        public void RedoHistoryAction() {
            historySelect = Math.Min(historySelect + 1, historyCap - 1);
            SetHistoryAction(historySelect);
        }
    }

    // TODO LIST:
    // make the color system save the preset in memory ad also be able to add it onto the list
    // MAKT THE FUCKING HUE SYSTEM / SLIDER MAX VALUE BE NORMALIZED FOR FUCKS SAKE
}
