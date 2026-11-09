using KC_Setup.Classes;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using static KC_Setup.Controls.CR_MenuStrip;
using static KC_Setup.Controls.CR_ToolStrip;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace KC_Setup.Controls
{
    public class CR_ToolStrip : CR_Control {

        public class OptionData {
            public string content = "";

            public Action action = null;
            public Option.OptionType optionType = Option.OptionType.Normal;

            public Option.Moddifiers keyShortModd;
            public Keys keyboardShort = Keys.None;
            public bool dummy = false;

            public OptionData(string _content = "", Action _action = null, Option.OptionType _optionType = Option.OptionType.Normal,
                Option.Moddifiers _modds = Option.Moddifiers.None, Keys _keyShort = Keys.None, bool _dummy = false) {
                content = _content;
                action = _action;
                optionType = _optionType;
                keyShortModd = _modds;
                keyboardShort = _keyShort;
                dummy = _dummy;
            }
        }
        
        public bool mouseOnElement = false;
        public AdvancedForm controlForm;

        public int BasicAreaLength = 200; // Use only if width = 0

        public int ElementHeight = 22;
        public Padding padding = new Padding(1);

        public List<Option> options = new List<Option>();
        public Option? hoveredElement = null;

        public bool DestroyOnHide = false;

        public float DPIScale = 1f;

        public int nestingLevel = 0;

        public void ChangeOptions(List<string> optionList) {
            ClearOptions();
            foreach (string option in optionList) {
                AddOption(option);
            }
        }

        public void ChangeOptions(List<OptionData> optionDataList) {
            ClearOptions();
            foreach (OptionData option in optionDataList) {
                AddOption(option);
            }
        }

        public void ChangeOptions(List<Option> optionList) {
            ClearOptions();
            foreach (Option option in optionList) {
                AddOption(option);
            }
        }

        public void ClearOptions() {
            options.Clear();
        }

        public void AddOption(string content) {
            Option option = new Option(this, content);
            option._DPIScale = DPIScale;
            option.OptionAdd();
            options.Add(option);
        }

        public void AddOption(OptionData optionData) {
            Option option = new Option(this, optionData.content, optionData.action, optionData.optionType, optionData.keyShortModd, optionData.keyboardShort, optionData.dummy);
            option._DPIScale = DPIScale;
            option.OptionAdd();
            options.Add(option);
        }

        public void AddOption(Option _option) {
            Option option = _option;
            option._DPIScale = DPIScale;
            option.OptionAdd();
            options.Add(option);
        }

        public class Option {
            public string Content;
            public Rectangle Area;
            public PointF TextPosition;
            public Action clickAction;

            public bool last_hoveringOverExpansion = false;
            public bool hoveringOverExpansion = false; // Wether the mouse is over the button or the expand triangle

            public CR_ToolStrip expandSection;
            public List<OptionData> expandSections;
            public int OpenToolStripLength = 200;

            public int ID_in_list;
            public float _DPIScale = 1f;

            public enum OptionType {
                Normal,
                Disabled,
                Expand,
                ListElement,
                CheckboxNotChecked,
                CheckboxChecked
            }

            public OptionType type;

            public enum Moddifiers {
                Ctrl,
                Shift,
                CtrlShift,
                Alt,
                CtrlAlt,
                ShiftAlt,
                None
            }

            public Moddifiers modd;
            public Keys keyShort;
            public bool dummy;

            public CR_ToolStrip parentRef;

            public Option(CR_ToolStrip parent, string content) {
                parentRef = parent;
                Content = content;
            }

            public Option(CR_ToolStrip parent, string content, Action action, OptionType _type, Moddifiers _modd, Keys _keyShort, bool _dummy) {
                parentRef = parent;
                Content = content;
                clickAction = action;
                type = _type;
                modd = _modd;
                keyShort = _keyShort;
                dummy = _dummy;
            }

            public void OptionAdd() {
                foreach (Option option in parentRef.options){
                    if (option != this) {
                        ID_in_list++; // Get index of the order of the elements
                    }
                }
                CalculateArea();
            }

            public void CalculateArea() {
                using (Bitmap bmp = new Bitmap(1, 1)) {
                    using (Graphics g = Graphics.FromImage(bmp)) {
                        SizeF size = g.MeasureString(Content, Theme.Fonts.mainFont_10);

                        int Height = Math.Max(parentRef.Height, 2);

                        // Element Height scaled with DPI
                        int _ElementHeight = (int)(parentRef.ElementHeight * _DPIScale);

                        Area = new Rectangle(1, Height - 1, parentRef.Width, _ElementHeight + Height - 2);

                        SizeF size_padded = size;
                        size_padded.Height -= parentRef.padding.Top - parentRef.padding.Bottom; // Change height for text padding
                        TextPosition = new PointF(4, (Height - 3) + (_DPIScale * 4f)); // 3px for padding (+1 for rounding)
                        parentRef.SetAreaSize(ID_in_list + 1);
                    } 
                }
            }

            public void ExpandSection() {
                if(expandSection == null) {
                    InitExpansionSection();
                } else {
                    expandSection.ShowToolStrip();
                }
            }

            public void InitExpansionSection(bool show = true) {
                expandSection = new CR_ToolStrip(parentRef.controlForm);
                Classes.ToolStripManager.AddToolStrip(ref expandSection, parentRef.controlForm);
                parentRef.controlForm.Controls.Add(expandSection);
                expandSection.BringToFront();

                expandSection.nestingLevel = parentRef.nestingLevel + 1;

                CalculateExpandSectionParams();

                if (show) expandSection.ShowToolStrip();
                else expandSection.HideToolStrip();
            }

            public void CalculateExpandSectionParams() {
                if (expandSection == null) return;

                CalculateExpandPosition();

                expandSection.CR_Size = new Size(OpenToolStripLength, 2);

                expandSection.BasicAreaLength = OpenToolStripLength;

                expandSection.DestroyOnHide = false;

                expandSection?.OnDPIChanged(_DPIScale);

                if (expandSection.options.Count == 0) // If there's already something there from manual assignment, don't overlap it
                expandSection.ChangeOptions(expandSections);

                expandSection.SetAreaSize();
            }

            public void CalculateExpandPosition() {
                if (expandSection == null) return;

                int xPos = (int)(Area.Width / _DPIScale) + parentRef.CR_Location.X;
                int yPos = (int)(Area.Y / _DPIScale) + parentRef.CR_Location.Y;

                // If there isn't enough space for another toolStrip, put it to the left
                bool hasSpace = xPos + OpenToolStripLength < parentRef.controlForm.CR_Size.Width;
                if (!hasSpace) xPos -= OpenToolStripLength * 2;

                expandSection.CR_Location = new Point(xPos, yPos);
            }

            public void ChangeHoveringOverExpansion(bool state) {
                hoveringOverExpansion = state;
                if (hoveringOverExpansion != last_hoveringOverExpansion) {
                    parentRef.Invalidate();
                } // Invalidate on change
                last_hoveringOverExpansion = hoveringOverExpansion;
            }

        }

        public CR_ToolStrip(AdvancedForm parent) {
            controlForm = parent;

            InitialFunctions();
            SetAreaSize();
        }

        public void InitialFunctions() {
            onDPIChanged += OnDPIChanged;
            controlForm.Resize += (s, e) => OnFormResize();
        }

        public void OnFormResize() {
            foreach (Option op in options){
                op.CalculateExpandPosition();
            }
        }

        // This function is not called automatically, it's called from CR_MenuStrip or another CR_ToolStrip
        public void OnDPIChanged(float DPI = 1f) {
            DPIScale = DPI;
            SetAreaSize(0);
            foreach (Option op in options) {
                op._DPIScale = DPI;
                op.CalculateArea();
                op.CalculateExpandSectionParams();
            }
            SetAreaSize();
        }

        protected override void OnPaint(PaintEventArgs e) {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Element Height scaled with DPI
            int _ElementHeight = (int)(ElementHeight * DPIScale);

            // Background
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            g.FillRectangle(Theme.Gradients.vertical_600, rect);

            // Fore color outline
            Rectangle rect_outline = new Rectangle(0, 0, Width - 1, Height - 1);
            g.DrawRectangle(Theme.Graphic.forePen, rect_outline);

            // Draw the elements
            foreach(Option option in options) {
                Rectangle current_rect = Theme.rectangleW_Padding(option.Area, padding);

                Option.OptionType type = option.type;

                bool disabled = type == Option.OptionType.Disabled;
                bool hovering = option == hoveredElement && !disabled;

                if (hovering) { // Hovering over element
                    g.FillRectangle(Theme.Gradients.horizontal_240, current_rect);
                    g.DrawRectangle(Theme.Graphic.forePen, current_rect);
                } else { // Not hovering over element
                    g.FillRectangle(Theme.Graphic.backBrush_35, current_rect);
                    if(!disabled) g.DrawRectangle(Theme.Graphic.forePen_35, current_rect);
                }

                PointF textPositionAbsolute = new PointF(option.Area.X + option.TextPosition.X, option.TextPosition.Y);

                if (type == Option.OptionType.ListElement || type == Option.OptionType.CheckboxNotChecked || type == Option.OptionType.CheckboxChecked) {
                    textPositionAbsolute.X += _ElementHeight - 3; // Shift text position

                    if(type == Option.OptionType.CheckboxNotChecked || type == Option.OptionType.CheckboxChecked) {
                        int boxPadding = _ElementHeight / 10 + Math.Max(padding.Left + padding.Right, padding.Top + padding.Bottom);

                        int boxOffsetX = current_rect.X + boxPadding;
                        int boxOffsetY = current_rect.Y + boxPadding;
                        int boxSize = _ElementHeight - boxPadding * 2 - 3;
                        Rectangle checkBox_rect = new Rectangle(boxOffsetX, boxOffsetY, boxSize, boxSize);

                        g.DrawRectangle(Theme.Graphic.forePen_35, checkBox_rect); // Check box background

                        if(type == Option.OptionType.CheckboxChecked) {
                            PointF point1 = new PointF(boxOffsetX + 0.8f * boxSize, boxOffsetY + 0.2f * boxSize);
                            PointF point2 = new PointF(boxOffsetX + 0.4f * boxSize, boxOffsetY + 0.8f * boxSize);
                            PointF point3 = new PointF(boxOffsetX + 0.2f * boxSize, boxOffsetY + 0.55f * boxSize);

                            g.DrawLines(Theme.Graphic.forePen, point1, point2, point3); // Checkmark
                        }
                    } else if(type == Option.OptionType.ListElement) {
                        int boxPadding = _ElementHeight / 5 + Math.Max(padding.Left + padding.Right, padding.Top + padding.Bottom);

                        int boxOffsetX = current_rect.X + boxPadding;
                        int boxOffsetY = current_rect.Y + boxPadding;
                        int boxSize = _ElementHeight - boxPadding * 2 - 3;

                        Rectangle dot_rect = new Rectangle(boxOffsetX, boxOffsetY, boxSize, boxSize);

                        g.FillEllipse(Theme.Graphic.foreBrush, dot_rect); // List dot
                    }
                }

                g.DrawString(option.Content, Theme.Fonts.mainFont_10, // Draw text
                    disabled || option.hoveringOverExpansion ? Theme.Graphic.foreBrush_35 : Theme.Graphic.foreBrush, textPositionAbsolute);

                // Keyboard shortcut string preparation
                Keys keyboardShort = option.keyShort;
                Option.Moddifiers moddifiers = option.modd;
                string finalStr = ConstructShortcutString(moddifiers, keyboardShort);
                float stringPixelLength = g.MeasureString(finalStr, Theme.Fonts.mainFont_10).Width;
                PointF shortcutDrawPoint = new PointF(option.Area.Width - stringPixelLength + padding.Right, textPositionAbsolute.Y);

                if (type == Option.OptionType.Expand) {
                    int triangleSize = _ElementHeight / 5;
                    PointF point1 = new PointF(current_rect.X + current_rect.Width - 4, current_rect.Y + current_rect.Height / 2);
                    PointF point2 = new PointF(current_rect.X + current_rect.Width - 4 - triangleSize * 1.5f, current_rect.Y + current_rect.Height / 2 - triangleSize);
                    PointF point3 = new PointF(current_rect.X + current_rect.Width - 4 - triangleSize * 1.5f, current_rect.Y + current_rect.Height / 2 + triangleSize);

                    g.FillPolygon(Theme.Graphic.foreBrush, point1, point2, point3); // Expand triangle

                    shortcutDrawPoint.X -= triangleSize * 1.5f + 8; // Shift keyboard shortcut string to the left
                }

                bool drawShortcut = moddifiers != Option.Moddifiers.None || keyboardShort != Keys.None;

                if(drawShortcut) { // Draw keyboard shortcut string
                    g.DrawString(finalStr, Theme.Fonts.mainFont_10, Theme.Graphic.foreBrush_35, shortcutDrawPoint);
                }

            }
        }

        public void SetAreaSize(int elementCount = -1) {
            int height = 2;

            if (elementCount == -1) height += options.Count * ElementHeight;
            else height += elementCount * ElementHeight;

            int heightScaled = (int)(height * DPIScale);

            if (Width <= 0) { CR_Size = new Size(BasicAreaLength, height); } // Only apply if the size wasn't initialized / is different
            else { CR_Size = new Size(CR_Size.Width, height); }
        }

        public string ConstructShortcutString(Option.Moddifiers modds, Keys key) {
            string finalStr;
            switch(modds) {
                case Option.Moddifiers.Ctrl: finalStr = "Ctrl + "; break;
                case Option.Moddifiers.Shift: finalStr = "Shift + "; break;
                case Option.Moddifiers.CtrlShift: finalStr = "Ctrl + Shift + "; break;
                case Option.Moddifiers.Alt: finalStr = "Alt + "; break;
                case Option.Moddifiers.CtrlAlt: finalStr = "Ctrl + Alt + "; break;
                case Option.Moddifiers.ShiftAlt: finalStr = "Shift + Alt + "; break;
                default: finalStr = ""; break;
            }

            finalStr += key.ToString();

            return finalStr;
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);

            Option? newHoveredElement = null;

            // Element Height scaled with DPI
            int _ElementHeight = (int)(ElementHeight * DPIScale);

            foreach (Option option in options) {
                Rectangle current_rect = Theme.rectangleW_Padding(option.Area, padding);
                if (current_rect.Contains(e.Location)) {
                    newHoveredElement = option;
                    if(option.type == Option.OptionType.Expand) {
                        int xDiff = current_rect.Width - (e.X - current_rect.X);
                        option.ChangeHoveringOverExpansion(xDiff < _ElementHeight + 10);
                        // If mouse is in the square area of the expansion triangle + 10px range to the left
                    }
                    break;
                } else {
                    option.ChangeHoveringOverExpansion(false);
                }
            }

            if (newHoveredElement != hoveredElement) {
                hoveredElement = newHoveredElement;
                CursorManage.ChangeMouse(CursorManage.CursorStates.Hovering_Click);
                Invalidate();
            }

            if (newHoveredElement == null) CursorManage.ChangeMouse(CursorManage.CursorStates.Default);
        }

        protected override void OnMouseEnter(EventArgs e) {
            base.OnMouseEnter(e);
            mouseOnElement = true;
        }

        protected override void OnMouseLeave(EventArgs e) {
            base.OnMouseLeave(e);
            hoveredElement = null;
            mouseOnElement = false;
            CursorManage.ChangeMouse(CursorManage.CursorStates.Default);
            Invalidate();
        }

        public void ShowToolStrip() {
            Enabled = true;
            Visible = true;
            BringToFront();
        }

        public void HideToolStrip() {
            // If tool Strip was just made visible, prevent instant invisibility

            if (DestroyOnHide) { DestroySelf(); }
            else {
                Visible = false;
                Enabled = false;
            }
        }

        public void DestroySelf() {
            CR_ToolStrip newsa = this;
            Classes.ToolStripManager.RemoveToolStrip(ref newsa, controlForm);
            controlForm.Controls.Remove(this);
            Dispose();
        }
    }
}
