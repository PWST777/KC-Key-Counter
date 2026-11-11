using KC_Setup.Classes;
using KC_Setup.Controls;
using System.Windows.Forms;
using static KC_Setup.RenameForm;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace KC_Setup
{
    public partial class Form1 : AdvancedForm
    {
        
        public List<string> menuStripOptions = new List<string> { "File", "Edit", "Window", "Preferences", "Theme", "Help" };

        public List<CR_ToolStrip.OptionData> File_toolStripOptions;
        public List<CR_ToolStrip.OptionData> Edit_toolStripOptions;
        public List<CR_ToolStrip.OptionData> Theme_toolStripOptions;
        /**/ public List<CR_ToolStrip.OptionData> Theme_Themes_toolStripOptions;
        /*    */ public List<CR_ToolStrip.OptionData> Theme_Custom_toolStripOptions;
        /**/ public List<CR_ToolStrip.OptionData> Theme_UIScale_toolStripOptions;
        /**/ public List<CR_ToolStrip.OptionData> Theme_Background_toolStripOptions;

        public void ManageMenuStripActions() {
            File_toolStripOptions = new List<CR_ToolStrip.OptionData> {
                new CR_ToolStrip.OptionData("Exit", ExitApp, CR_ToolStrip.Option.OptionType.Normal)
            };

            Edit_toolStripOptions = new List<CR_ToolStrip.OptionData> {
                new CR_ToolStrip.OptionData("Undo", null, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.Z),
                new CR_ToolStrip.OptionData("Redo", null, CR_ToolStrip.Option.OptionType.Expand, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.Y)
            };

            GenerateTheme_ToolStrip();

            GenerateCustomSkinNames_ToolStrip();
            GenerateUIScale_ToolStrip();
            GenerateBackgroundTypes_ToolStrip();
        }

        public void GenerateTheme_ToolStrip() {
            Theme_toolStripOptions = new List<CR_ToolStrip.OptionData>();

            // Theme mode name
            string modeName = (Theme.ColorScheme.tMode == Theme.ColorScheme.DisplayedModes.Dark) ? "Mode: Dark" :
                (Theme.ColorScheme.tMode == Theme.ColorScheme.DisplayedModes.Light) ? "Mode: Light" : "Mode: System";
            Theme_toolStripOptions.Add(new CR_ToolStrip.OptionData(modeName, ChangeThemeMode, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.CtrlShift, Keys.T));

            Theme_toolStripOptions.Add(new CR_ToolStrip.OptionData("Themes", null, CR_ToolStrip.Option.OptionType.Expand));
            Theme_toolStripOptions.Add(new CR_ToolStrip.OptionData("UI Scale", null, CR_ToolStrip.Option.OptionType.Expand));
            Theme_toolStripOptions.Add(new CR_ToolStrip.OptionData("Background", null, CR_ToolStrip.Option.OptionType.Expand));

            // High contrast mode
            CR_ToolStrip.Option.OptionType hc_option = Theme.HighContrast ? CR_ToolStrip.Option.OptionType.CheckboxChecked : CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
            Theme_toolStripOptions.Add(new CR_ToolStrip.OptionData("High Contrast", ToggleHighContrast, hc_option));
        }

        public void GenerateCustomSkinNames_ToolStrip() {

            Theme_Themes_toolStripOptions = new List<CR_ToolStrip.OptionData>();

            // Generate all avaliable Color presets into the toolStrip
            int selectedIndex = Theme.currentSelectedPreset;
            for (int i = 0; i < Theme.ColorPresets.Count; i++) {
                bool selected = (i == selectedIndex);
                CR_ToolStrip.Option.OptionType selectedType = (selected) ? CR_ToolStrip.Option.OptionType.CheckboxChecked : CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
                string presetName = Theme.ColorPresets[i].name;
                int def_i = i;
                Theme_Themes_toolStripOptions.Add(new CR_ToolStrip.OptionData(presetName, () => { ChangeThemeNumber(def_i); }, selectedType));
            }

            // Add the final expand option going to the custom preset
            Theme_Themes_toolStripOptions.Add(new CR_ToolStrip.OptionData("Custom", null, CR_ToolStrip.Option.OptionType.Expand));

            // Define the custom color preset settings & give the preset it's name / checked status
            bool customSelected = (selectedIndex == -1);
            CR_ToolStrip.Option.OptionType customSelectedType = (customSelected) ? CR_ToolStrip.Option.OptionType.CheckboxChecked : CR_ToolStrip.Option.OptionType.CheckboxNotChecked;

            Theme_Custom_toolStripOptions = new List<CR_ToolStrip.OptionData> {
                new CR_ToolStrip.OptionData(Theme.selectedCustom.name, RenameCustomPreset, customSelectedType),
                new CR_ToolStrip.OptionData("Set Color Scheme", SetColorScheme_CustomPreset , CR_ToolStrip.Option.OptionType.Normal),
                new CR_ToolStrip.OptionData("Add As Template", null, CR_ToolStrip.Option.OptionType.Normal),
                new CR_ToolStrip.OptionData("Remove Template", null, CR_ToolStrip.Option.OptionType.Disabled),
            };
        }

        public void GenerateUIScale_ToolStrip() {
            Theme_UIScale_toolStripOptions = new List<CR_ToolStrip.OptionData>();

            int selectedIndex = Theme.UIScaleOption;
            for (int i = 0; i < Theme.ScalePresets.Count; i++) {
                bool selected = (i == selectedIndex);
                CR_ToolStrip.Option.OptionType selectedType = (selected) ? CR_ToolStrip.Option.OptionType.CheckboxChecked : CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
                string presetName = (Theme.ScalePresets[i] * 100f).ToString("F0") + "%";
                int def_i = i;
                Theme_UIScale_toolStripOptions.Add(new CR_ToolStrip.OptionData(presetName, () => { ChangeDPIScale(def_i); }, selectedType));
            }
        }

        public void GenerateBackgroundTypes_ToolStrip() {
            Theme_Background_toolStripOptions = new List<CR_ToolStrip.OptionData>();
            CR_ToolStrip.Option.OptionType selectedType1 = (Theme.backModes.Fog_Glow_Background) ? CR_ToolStrip.Option.OptionType.CheckboxChecked : CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
            Theme_Background_toolStripOptions.Add(new CR_ToolStrip.OptionData("Fog Glow", () => { ChangeBackground(0); }, selectedType1));
            CR_ToolStrip.Option.OptionType selectedType2 = (Theme.backModes.Digital_Rain_Background) ? CR_ToolStrip.Option.OptionType.CheckboxChecked : CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
            Theme_Background_toolStripOptions.Add(new CR_ToolStrip.OptionData("Digital Rain", () => { ChangeBackground(1); }, selectedType2));
        }

        public static class Objects_Form1 {
            public static CR_MenuStrip menuStrip;
            public static CR_FormButtons formButtons;
            public static CR_DockContainer left_dockContainer;
        }

        public System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        
        public Form1() {
            InitializeComponent();

            Application.AddMessageFilter(new InputMessageFilter(this));

            InitialFormSetup();

            timer.Interval = 2000;
            timer.Start();
        }

        public void InitialFormSetup() {
            InitWindow(910, 550);

            ManageMenuStripActions();
            InitializeObjects();
            RefreshDPIScale();

            GlowPatternGenerator.Restart();
        }

        public void RefreshDPIScale() {
            if (DPIScale != Theme.UIScale)
                RegenWithDPIScale();
        }

        public void InitializeObjects() {
            Objects_Form1.menuStrip = new CR_MenuStrip(this);
            Controls.Add(Objects_Form1.menuStrip); 
            InitializeMenuStrip();

            Objects_Form1.formButtons = new CR_FormButtons();
            Controls.Add(Objects_Form1.formButtons);
            InitializeFormButtons();

            Objects_Form1.left_dockContainer = new CR_DockContainer(this, CR_DockContainer.DockType.PinnedLeft);
            Controls.Add(Objects_Form1.left_dockContainer);
            InitializeLeftDockContainer();
        }

        public void InitializeMenuStrip(bool initial = true) {
            var obj = Objects_Form1.menuStrip; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(Resources.Titles.Title.Width + 1, 1); // Start after the LCD Key Counter logo
            obj.CR_Location = position;

            Size size = new Size(CR_Size.Width - Resources.Titles.Title.Width - 2, 21); // Start after the LCD Key Counter logo
            obj.CR_Size = size;

            // Assign all values
            if(initial) {
                obj.ChangeOptions(menuStripOptions);

                obj.options[0].openToolStrip.ChangeOptions(File_toolStripOptions);
                obj.options[1].openToolStrip.ChangeOptions(Edit_toolStripOptions);
                obj.options[4].openToolStrip.ChangeOptions(Theme_toolStripOptions);
                /**/ obj.options[4].openToolStrip.options[1].expandSections = Theme_Themes_toolStripOptions;
                /**/ obj.options[4].openToolStrip.options[1].InitExpansionSection(false);
                /*    */ obj.options[4].openToolStrip.options[1].expandSection.options[Theme.ColorPresets.Count].expandSections = Theme_Custom_toolStripOptions;
                /**/ obj.options[4].openToolStrip.options[2].expandSections = Theme_UIScale_toolStripOptions;
                /**/ obj.options[4].openToolStrip.options[3].expandSections = Theme_Background_toolStripOptions;
            }

            obj.Invalidate();
        }

        public void InitializeFormButtons(bool initial = true) {
            var obj = Objects_Form1.formButtons; if (obj == null) return;
            obj.BringToFront();

            int WidthSize = 80;

            Point position = new Point(CR_Size.Width - WidthSize - 1, 1); // Top right corner
            obj.CR_Location = position;

            Size size = new Size(WidthSize, 31);
            obj.CR_Size = size;

            if (initial) {
                obj.InitializeButtons();
            }

            obj.Invalidate();
        }

        public void InitializeLeftDockContainer(bool initial = true) {
            var obj = Objects_Form1.left_dockContainer; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(2, Resources.Titles.Title.Height + 2); // Below title
            obj.CR_Location = position;

            Size size = new Size(Resources.Titles.Title.Width - 4, CR_Size.Height - Resources.Titles.Title.Height - 4);
            obj.CR_Size = size;

            if(initial) {
                timer.Tick += (s, e) => {
                    ColorSelectForm csf = new ColorSelectForm(Color.Black, null);
                    csf.Show();
                    obj.LayoutInsert(0, csf); };
            }

            obj.Invalidate();
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);

            InitializeMenuStrip(false);
            InitializeFormButtons(false);
            InitializeLeftDockContainer(false);
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Theme.DrawFormBorder(e, this, Resources.Titles.Title);
        }

        public void ExitApp() {
            WindowManager.CloseWindow(this);
        }

        public void ChangeThemeMode() {
            Theme.ColorScheme.DisplayedModes mode = Theme.ColorScheme.tMode;
            switch(mode) {
                case Theme.ColorScheme.DisplayedModes.System_Default: Theme.ChangeThemeMode(Theme.ColorScheme.DisplayedModes.Dark);
                    Objects_Form1.menuStrip.options[4].openToolStrip.options[0].Content = "Mode: Dark";
                    break;
                case Theme.ColorScheme.DisplayedModes.Dark: Theme.ChangeThemeMode(Theme.ColorScheme.DisplayedModes.Light);
                    Objects_Form1.menuStrip.options[4].openToolStrip.options[0].Content = "Mode: Light";
                    break;
                case Theme.ColorScheme.DisplayedModes.Light: Theme.ChangeThemeMode(Theme.ColorScheme.DisplayedModes.System_Default);
                    Objects_Form1.menuStrip.options[4].openToolStrip.options[0].Content = "Mode: System";
                    break;
            }
        }

        public void ChangeThemeNumber(int index) {
            Theme.ChangeThemeIndex(index);
            int startIndex = 0; // Index number from where the themes start to be listed
            int startNumber = index + startIndex;
            int limitIndex = Theme.ColorPresets.Count + startIndex;
            for(int i = startIndex; i < limitIndex; i++) {
                if(startNumber == i) {
                    Objects_Form1.menuStrip.options[4].openToolStrip.options[1].expandSection.options[i].type = CR_ToolStrip.Option.OptionType.CheckboxChecked;
                } else {
                    Objects_Form1.menuStrip.options[4].openToolStrip.options[1].expandSection.options[i].type = CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
                }
            }

            // This code may be executed before the custom preset chunk of toolStrip is generated
            var obj = Objects_Form1.menuStrip?.options[4].openToolStrip.options[1].expandSection.options[5].expandSection;
            if (obj == null) return;

            if (index != -1) // Current custom color scheme preset
                obj.options[0].type = CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
        }

        public void ChangeDPIScale(int index) {
            Theme.UIScaleOption = index;
            Theme.InvalidateGraphic(Theme.ExtraInvalidationActions.ScaleUI);

            // Check the checkboxes
            for(int i = 0; i < Theme.ScalePresets.Count; i++) {
                if(i == index) {
                    Objects_Form1.menuStrip.options[4].openToolStrip.options[2].expandSection.options[i].type = CR_ToolStrip.Option.OptionType.CheckboxChecked;
                } else {
                    Objects_Form1.menuStrip.options[4].openToolStrip.options[2].expandSection.options[i].type = CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
                }
            }
        }

        public void ChangeBackground(int index) {
            switch (index) {
                case 0: Theme.backModes.Fog_Glow_Background = !Theme.backModes.Fog_Glow_Background; break;
                case 1: Theme.backModes.Digital_Rain_Background = !Theme.backModes.Digital_Rain_Background; break;
            }
            Theme.PushToMainSave(Theme.SaveDataPushType.Background);
            OnBackgroundChanged();

            // Check the checkboxes
            CR_ToolStrip.Option.OptionType selectedType1 = (Theme.backModes.Fog_Glow_Background) ? CR_ToolStrip.Option.OptionType.CheckboxChecked : CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
            Objects_Form1.menuStrip.options[4].openToolStrip.options[3].expandSection.options[0].type = selectedType1;
            CR_ToolStrip.Option.OptionType selectedType2 = (Theme.backModes.Digital_Rain_Background) ? CR_ToolStrip.Option.OptionType.CheckboxChecked : CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
            Objects_Form1.menuStrip.options[4].openToolStrip.options[3].expandSection.options[1].type = selectedType2;
        }

        public void ToggleHighContrast() {
            Theme.HighContrast = !Theme.HighContrast;
            Theme.UpdateHighContrastMode();

            // Change high contrast toggle
            CR_ToolStrip.Option.OptionType checkType = Theme.HighContrast ? CR_ToolStrip.Option.OptionType.CheckboxChecked : CR_ToolStrip.Option.OptionType.CheckboxNotChecked;
            Objects_Form1.menuStrip.options[4].openToolStrip.options[4].type = checkType;
        }

        public void RenameCustomPreset() {
            bool checkedBox = Objects_Form1.menuStrip.options[4].openToolStrip.options[1].expandSection.options[Theme.ColorPresets.Count].expandSection.options[0].type == CR_ToolStrip.Option.OptionType.CheckboxChecked;
            if (checkedBox) {
                Theme.ChangeCustomPresetName(OnCustomNameRecieve);
            } else {
                ChangeThemeNumber(-1);
                Objects_Form1.menuStrip.options[4].openToolStrip.options[1].expandSection.options[Theme.ColorPresets.Count].expandSection.options[0].type = CR_ToolStrip.Option.OptionType.CheckboxChecked;
            }
        }

        public void OnCustomNameRecieve(string recieved) {
            Objects_Form1.menuStrip.options[4].openToolStrip.options[1].expandSection.options[Theme.ColorPresets.Count].expandSection.options[0].Content = recieved;
            Theme.selectedCustom.name = recieved;
        }

        public void SetColorScheme_CustomPreset() {
            WindowManager.OpenColorSchemeForm(Theme.selectedCustom.name);
        }
    }
}
