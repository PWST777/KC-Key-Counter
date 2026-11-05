using KC_Setup.Classes;
using KC_Setup.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KC_Setup
{
    public partial class RenameForm : AdvancedForm
    {

        public string stringRef = "";
        public Action<string> onSubmit;

        public List<string> toolStripHeaders = new List<string> { "File", "Edit" };

        public List<CR_ToolStrip.OptionData> File_toolStripOptions;

        public List<CR_ToolStrip.OptionData> Edit_toolStripOptions;

        public Rectangle TitleBounds = new Rectangle();
        public float TitleSizeCoef = 0.75f;

        public void ManageMenuStripActions() {
            File_toolStripOptions = new List<CR_ToolStrip.OptionData> {
                new CR_ToolStrip.OptionData("Confirm", OnSubmit , CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.None, Keys.Enter),
                new CR_ToolStrip.OptionData("Cancel", OnCancel, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.None, Keys.Escape),
                new CR_ToolStrip.OptionData("Reset Input", OnReset, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.R)
            };

            Edit_toolStripOptions = new List<CR_ToolStrip.OptionData> {
                new CR_ToolStrip.OptionData("Undo", UndoTextBox, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.Z, true),
                new CR_ToolStrip.OptionData("Redo", RedoTextBox, CR_ToolStrip.Option.OptionType.Normal, CR_ToolStrip.Option.Moddifiers.Ctrl, Keys.Y, true)
            };
        }

        public static class Objects_RenameForm {
            public static CR_MenuStrip menuStrip;
            public static CR_FormButtons formButtons;
            public static CR_Button confirmButton;
            public static CR_Button cancelButton;
            public static CR_TextBox inputTextBox;
        }

        public RenameForm(string output) {
            stringRef = output;

            InitializeComponent();
            InitialFunctions();
        }

        public void InitialFunctions() {
            defaultSizeH = new Size(138, 53); // Default window size / 2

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
            BackColor = Theme.ColorScheme.BackColor;
            FormBorderStyle = FormBorderStyle.None;

            TitleBounds = new Rectangle(0, 0,
                (int)(Resources.Titles.Rename.Width * TitleSizeCoef), (int)(Resources.Titles.Rename.Height * TitleSizeCoef));
        }

        public void InitializeObjects() {
            Objects_RenameForm.menuStrip = new CR_MenuStrip(this);
            Controls.Add(Objects_RenameForm.menuStrip); 
            InitializeMenuStrip();

            Objects_RenameForm.confirmButton = new CR_Button();
            Controls.Add(Objects_RenameForm.confirmButton);
            InitializeButtonObject();

            Objects_RenameForm.cancelButton = new CR_Button();
            Controls.Add(Objects_RenameForm.cancelButton);
            InitializeButton2Object();

            Objects_RenameForm.inputTextBox = new CR_TextBox(stringRef);
            Controls.Add(Objects_RenameForm.inputTextBox);
            InitializeTextBox();
        }

        public void InitializeMenuStrip(bool initial = true) {
            var obj = Objects_RenameForm.menuStrip; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(TitleBounds.Width + 2, 1); // Start after the LCD Key Counter logo
            position = LayoutCenterPosition(position);
            obj.CR_Location = position;

            Size size = new Size(Width - TitleBounds.Width - 3, 21); // Start after the LCD Key Counter logo
            obj.CR_Size = size;

            // Assign all values
            if(initial) {
                obj.ChangeOptions(toolStripHeaders);
                obj.options[0].openToolStrip.ChangeOptions(File_toolStripOptions);
                obj.options[1].openToolStrip.ChangeOptions(Edit_toolStripOptions);
            }

            obj.Invalidate();
        }

        public void InitializeButtonObject(bool initial = true) {
            var obj = Objects_RenameForm.confirmButton; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(TitleBounds.Width + 4, 24);
            position = LayoutCenterPosition(position);
            obj.CR_Location = position;

            Size size = new Size(44, 44);
            obj.CR_Size = size;

            if (initial) {
                obj.type = CR_Button.ButtonType.Image;
                obj.image = Resources.Icons.ConfirmIcon;
                obj.tintedColor = true;

                obj.onClick += OnSubmit;
            }

            obj.Invalidate();
        }

        public void InitializeButton2Object(bool initial = true) {
            var obj = Objects_RenameForm.cancelButton; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(TitleBounds.Width + 50, 24);
            position = LayoutCenterPosition(position);
            obj.CR_Location = position;

            Size size = new Size(44, 44);
            obj.CR_Size = size;

            if (initial) {
                obj.type = CR_Button.ButtonType.Image;
                obj.image = Resources.Icons.CancelIcon;
                obj.tintedColor = true;

                obj.onClick += OnCancel;
            }

            obj.Invalidate();
        }

        public void InitializeTextBox(bool initial = true) {
            var obj = Objects_RenameForm.inputTextBox; if (obj == null) return;
            obj.BringToFront();

            Point position = new Point(3, 70);
            position = LayoutCenterPosition(position, CenterLayoutAffection.Vertical);
            obj.CR_Location = position;

            Size size = new Size(Width - (position.X / 2), 32);
            obj.CR_Size = size;

            if (initial) {
                obj.contentAlignment = ContentAlignment.MiddleLeft;
            }

            obj.Invalidate();
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);

            InitializeMenuStrip(false);
            InitializeButtonObject(false);
            InitializeButton2Object(false);
            InitializeTextBox(false);
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Theme.DrawFormBorder(e, this, Resources.Titles.Rename, TitleSizeCoef);
        }

        public void OnSubmit() {
            onSubmit.Invoke(Objects_RenameForm.inputTextBox.text);
            Theme.PushToMainSave(Theme.SaveDataPushType.CurrentCustomPreset);
            WindowManager.CloseWindow(this);
        }

        public void OnCancel() {
            WindowManager.CloseWindow(this);
        }

        public void OnReset() {
            Objects_RenameForm.inputTextBox.text = stringRef.ToString();
        }

        public void UndoTextBox() {
            Objects_RenameForm.inputTextBox.Undo();
        }

        public void RedoTextBox() {
            Objects_RenameForm.inputTextBox.Redo();
        }
    }
}
