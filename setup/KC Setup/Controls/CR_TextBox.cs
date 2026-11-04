using KC_Setup.Classes;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KC_Setup.Controls.CR_Button;

namespace KC_Setup.Controls
{
    public class CR_TextBox : CR_Control {

        bool mouseDown;
        public bool mouseOnElement;
        public bool currentlySelected;
        bool lastSelectionState; // Variable useful to see if the object was JUST selected

        public enum TextBoxContent {
            SingleLine
        }

        public TextBoxContent contentType = TextBoxContent.SingleLine;

        public struct textState {
            public string text;
            public int caretPos;
            public int selectStart;
            public int selectEnd;
        }

        public List<textState> undoStates = new List<textState>();
        public int historyCap = 50;
        public int historySelect = 49;

        public ContentAlignment contentAlignment = ContentAlignment.MiddleLeft;

        public Padding contentPadding = new Padding(1);

        public StringBuilder textSb;
        public string text = "";
        public string placeholder = "Enter text...";

        public bool useCustomStyle = false;

        public Color textColor = Theme.ColorScheme.ForeColor;
        public Theme.Fonts.FontSelection font = Theme.Fonts.FontSelection.main_12;

        public int caretTextPosition = 0;
        public bool caretBlinkState;

        public int selectionStart;
        public int selectionEnd;

        public int characterLimit = -1;

        public float lineSize = -2;

        public int currentTextOffset = 0;

        public System.Windows.Forms.Timer timer;

        public Keys key_code;
        public bool key_shift, key_ctrl, key_alt;

        public Action<string> stringChanged;
        public Action<string> stringConfirm;

        public Point lastAbsDrawPos = new Point(0, 0);

        public float DPIScale = 1f;

        public CR_TextBox(string start) {
            text = start;

            G_Input.mouseLeftDown += OnMouseDown;

            onDPIChanged += OnDPIChanged;

            InitTimer();
            InitUndoHistory();
        }

        public void OnDPIChanged(float DPI = 1f) {
            DPIScale = DPI;
            Invalidate();
        }

        public void InitUndoHistory() {
            textState placeholder_t = new textState() { text = this.text, selectStart = 0, selectEnd = 0, caretPos = 0 };
            for (int i = 0; i < historyCap; i++) {
                undoStates.Add(placeholder_t);
            }
        }

        public void InitTimer() {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 500;
            timer.Tick += (s, e) => { TimerTick(); };
            timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e) {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Check text length & cut it off
            if (text.Length > characterLimit && characterLimit != -1) text = text.Remove(characterLimit);

            // Draw Button body
            Rectangle current_rect = new Rectangle(0, 0, Width - 1, Height - 1);

            if (mouseOnElement || currentlySelected) { // Hovering over element / selected
                g.FillRectangle(Theme.Gradients.vertical_50, current_rect);
                g.DrawRectangle(Theme.Graphic.forePen, current_rect);
            } else { // Not hovering over element / selected
                g.FillRectangle(Theme.Gradients.vertical_50, current_rect);
                g.FillRectangle(Theme.Graphic.backBrush_35, current_rect);
                g.DrawRectangle(Theme.Graphic.forePen_35, current_rect);
            }

            using (Font _font  = Theme.Fonts.GetFontUsingSelection(font)) {
                if (string.IsNullOrEmpty(text) && !currentlySelected) { // Draw placeholder
                    SizeF placeholderSize = g.MeasureString(placeholder, _font);
                    PointF absoluteDrawPoint = GetDrawPoint(placeholderSize, contentAlignment, contentPadding);
                    g.DrawString(placeholder, _font, Theme.Graphic.foreBrush_35, absoluteDrawPoint);
                } else {

                    SizeF textSize = TextRenderer.MeasureText(text, _font);

                    PointF absoluteDrawPoint = GetDrawPoint(textSize, contentAlignment, contentPadding);
                    Point absPoint = new Point((int)absoluteDrawPoint.X, (int)absoluteDrawPoint.Y);

                    // Draw caret
                    if (currentlySelected) {
                        if (text.Length < caretTextPosition) caretTextPosition = text.Length;
                        string sub = text.Substring(0, caretTextPosition);
                        SizeF subSize = TextRenderer.MeasureText(sub, _font);
                        if (caretTextPosition == 0) { absoluteDrawPoint.X += 2; }
                        else { absoluteDrawPoint.X -= 6; }

                        int pX = (int)Math.Round(subSize.Width + absoluteDrawPoint.X);
                        PointF point1 = new PointF(pX, absoluteDrawPoint.Y);
                        PointF point2 = new PointF(pX, absoluteDrawPoint.Y + textSize.Height + lineSize);

                        currentTextOffset = CalculateTextOffsetCaret(point1, currentTextOffset, textSize);

                        point1.X -= currentTextOffset; point2.X -= currentTextOffset;

                        if (caretBlinkState) g.DrawLine(Theme.Graphic.forePen, point1, point2);
                    }

                    // Draw Text
                    absPoint.X -= currentTextOffset;
                    TextRenderer.DrawText(g, text, _font, absPoint, Theme.ColorScheme.ForeColor);

                    // Draw Selection
                    if (selectionStart != selectionEnd) {

                        string subStart = text.Substring(0, selectionStart);
                        SizeF startSelection = TextRenderer.MeasureText(subStart, _font);
                        startSelection.Width -= currentTextOffset;

                        string subEnd = "";
                        if (selectionEnd >= text.Length) {
                            subEnd = text;
                        } else {
                            subEnd = text.Substring(0, selectionEnd);
                        }
                        SizeF endSelection = TextRenderer.MeasureText(subEnd, _font);
                        endSelection.Width -= currentTextOffset;

                        //MessageBox.Show(selectionStart + "|" + selectionEnd);

                        int startX = (int)(startSelection.Width + absoluteDrawPoint.X);
                        int width = (int)endSelection.Width - (int)startSelection.Width;
                        Rectangle rect = new Rectangle(startX, (int)absoluteDrawPoint.Y, width, (int)endSelection.Height);
                        g.FillRectangle(Theme.Graphic.foreBrush_35, rect);

                        Application.DoEvents();
                        //MessageBox.Show(rect.X + "|" + rect.Y + "|" + rect.Width + "|" + rect.Height);
                    }
                    lastAbsDrawPos = absPoint;
                }
            }
        }

        public int CalculateTextOffsetCaret(PointF drawPoint, float currentDrawOffset, SizeF textSize) {
            int paddedWidth = Width - contentPadding.Left - contentPadding.Right;
            int horizontalDifference = paddedWidth - (int)textSize.Width + 2;

            if (drawPoint.X - currentDrawOffset > paddedWidth - contentPadding.Right) {
                float diff = drawPoint.X - paddedWidth;
                currentDrawOffset = diff + contentPadding.Right;
            } else if(drawPoint.X < currentDrawOffset + contentPadding.Left * 2) {
                currentDrawOffset = drawPoint.X - contentPadding.Left * 2;
                if (currentDrawOffset < 0) currentDrawOffset = 0;
            }

            // If {horizontalDifference} is pozitive, text fits as is, so this should always be horizontalAddition, if not, limit the position to the last character
            int limitedPosition = horizontalDifference <= 0 ? -horizontalDifference : 0;
            return (int)Math.Min(Math.Abs(currentDrawOffset), Math.Abs(limitedPosition));
        }

        public PointF GetDrawPoint(SizeF size, ContentAlignment allignment, Padding contentPadding, float startOffset = 0f) {
            float horizontalDifference = Width - size.Width - contentPadding.Left - contentPadding.Right + 2;
            float verticalDifference = Height - size.Height - contentPadding.Top - contentPadding.Bottom + 2;
            PointF absoluteDrawPosition = new PointF(0, 0);

            ContentAlignment cAllign = contentAlignment;
            // If {horizontalDifference} is pozitive, text fits as is, if not, requires scrolling and we ignore horizontal allignment
            if (horizontalDifference <= 0) {
                switch (cAllign) {
                    case ContentAlignment.TopCenter: cAllign = ContentAlignment.TopLeft; break;
                    case ContentAlignment.TopRight: cAllign = ContentAlignment.TopLeft; break;
                    case ContentAlignment.MiddleCenter: cAllign = ContentAlignment.MiddleLeft; break;
                    case ContentAlignment.MiddleRight: cAllign = ContentAlignment.MiddleLeft; break;
                    case ContentAlignment.BottomCenter: cAllign = ContentAlignment.BottomLeft; break;
                    case ContentAlignment.BottomRight: cAllign = ContentAlignment.BottomLeft; break;
                }
            }

            switch (cAllign) {
                case ContentAlignment.TopLeft: absoluteDrawPosition = new PointF(contentPadding.Left, contentPadding.Top); break;
                case ContentAlignment.TopCenter: absoluteDrawPosition = new PointF(horizontalDifference / 2, contentPadding.Top); break;
                case ContentAlignment.TopRight: absoluteDrawPosition = new PointF(horizontalDifference, contentPadding.Top); break;
                case ContentAlignment.MiddleLeft: absoluteDrawPosition = new PointF(contentPadding.Left, verticalDifference / 2); break;
                case ContentAlignment.MiddleCenter: absoluteDrawPosition = new PointF(horizontalDifference / 2, verticalDifference / 2); break;
                case ContentAlignment.MiddleRight: absoluteDrawPosition = new PointF(horizontalDifference, verticalDifference / 2); break;
                case ContentAlignment.BottomLeft: absoluteDrawPosition = new PointF(contentPadding.Left, verticalDifference); break;
                case ContentAlignment.BottomCenter: absoluteDrawPosition = new PointF(horizontalDifference / 2, verticalDifference); break;
                case ContentAlignment.BottomRight: absoluteDrawPosition = new PointF(horizontalDifference, verticalDifference); break;
            }

            absoluteDrawPosition.X -= startOffset;

            return absoluteDrawPosition;
        }

        protected override void OnMouseEnter(EventArgs e) {
            base.OnMouseEnter(e);
            mouseOnElement = true;
            CursorManage.ChangeMouse(CursorManage.CursorStates.Hovering_Click);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e) {
            base.OnMouseLeave(e);
            mouseOnElement = false;
            CursorManage.ChangeMouse(CursorManage.CursorStates.Default);
            Invalidate();
        }

        public void OnMouseDown() {
            mouseDown = true;
            currentlySelected = mouseOnElement;

            if (currentlySelected) {
                Select();
            } else {
                Invalidate();
                lastSelectionState = false;
            }

            timer.Stop();
            SelectionStart();
        }

        protected override void OnMouseUp(MouseEventArgs e) {
            base.OnMouseUp(e);
            mouseDown = false;
            timer.Start();
            SelectionEnd(true);
            lastSelectionState = currentlySelected;
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            base.OnMouseMove(e);
            if(mouseDown) SelectionEnd(false);
        }

        public void TimerTick() {
            caretBlinkState = !caretBlinkState;
            Invalidate();
        }

        public void SelectionStart() {
            if (currentlySelected) {
                caretBlinkState = true;
                selectionStart = GetClickCaretPosition();
            }
        }

        public void SelectionEnd(bool final) {
            if (currentlySelected) {
                caretBlinkState = true;
                selectionEnd = GetClickCaretPosition();
                SelectionVerdict(final);
            }
        }

        public void SelectionVerdict(bool final) {

            int startS = selectionStart;
            int endS = selectionEnd;

            if (selectionStart > selectionEnd) {
                int aux = selectionStart;
                selectionStart = selectionEnd;
                selectionEnd = aux;
            }

            caretTextPosition = selectionEnd;

            caretBlinkState = true;

            Invalidate();
            Application.DoEvents();

            if(!final) {
                selectionStart = startS;
                selectionEnd = endS;
            } else {
                if(lastSelectionState) AddToHistory();
            }
        }

        public int GetClickCaretPosition() {
            PointF mousePos = PointToClient(Cursor.Position);
            int finalX = (int)mousePos.X + currentTextOffset - lastAbsDrawPos.X - 3;

            int bestCharacter = -1;
            for(int i = 0; i < text.Length; i++) {
                string sub = text.Substring(0, i);
                SizeF subTextSize;
                using (Font _font = Theme.Fonts.GetFontUsingSelection(font)) {
                    subTextSize = TextRenderer.MeasureText(sub, _font);
                }
                if(finalX > subTextSize.Width) {
                    bestCharacter = i;
                } else {
                    break;
                }
            }

            return bestCharacter + 1;
        }
        protected override void OnPreviewKeyDown(PreviewKeyDownEventArgs ev) {
            base.OnPreviewKeyDown(ev);

            G_Input.supressKeyInputs = currentlySelected;
            if (!currentlySelected) return;

            ev.IsInputKey = true;
            key_code = ev.KeyCode;
            key_shift = ev.Shift;
            key_ctrl = ev.Control;
            key_alt = ev.Alt;

            bool hasSelectedArea = selectionStart != selectionEnd;

            // Move Caret
            if (key_code == Keys.Left) {

                if (key_shift) {
                    if (selectionStart == selectionEnd) { 
                        selectionEnd = caretTextPosition;
                    }

                    if(selectionStart - selectionEnd > 0) {
                        int aux = selectionStart - 1;
                        selectionStart = selectionEnd;
                        selectionEnd = aux;
                    }

                    if (selectionStart > selectionEnd) {
                        selectionEnd = Math.Max(0, caretTextPosition - 1);
                    } else {
                        selectionStart = Math.Max(0, caretTextPosition - 1);
                    }
                } else {
                    selectionEnd = selectionStart = caretTextPosition;
                }

                caretTextPosition = Math.Max(0, caretTextPosition - 1);
                caretBlinkState = true;
                Invalidate(); return;
            }
            if (key_code == Keys.Right) {
                if (key_shift) {
                    if (selectionStart == selectionEnd) {
                        selectionStart = caretTextPosition;
                    }

                    if(selectionStart - selectionEnd > 0) {
                        int aux = selectionStart;
                        selectionStart = selectionEnd + 1;
                        selectionEnd = aux + 1;
                    }

                    if(selectionStart < selectionEnd) {
                        selectionEnd = Math.Min(caretTextPosition + 1, text.Length);
                    } else {
                        selectionStart = Math.Min(caretTextPosition + 1, text.Length);
                    }
                } else {
                    selectionEnd = selectionStart = caretTextPosition;
                }

                caretTextPosition = Math.Min(caretTextPosition + 1, text.Length);
                caretBlinkState = true;
                Invalidate(); return;
            }

            
            // Backspace
            if(key_code == Keys.Back || key_code == Keys.Delete) {
                if(hasSelectedArea) { // If area is selected, delete it
                    int removeCount = selectionEnd - selectionStart;
                    if (removeCount > text.Length) { text = ""; }
                    else {
                        text = text.Remove(selectionStart, removeCount);
                        caretTextPosition = selectionStart;
                        selectionEnd = selectionStart;
                    }
                } else {
                    if (key_code == Keys.Back) { // Backspace deletes the character behind the caret and also moves it back 1 character
                        if (caretTextPosition == 0) return;
                        text = text.Remove(caretTextPosition - 1, 1);
                        caretTextPosition--;
                    } else if (key_code == Keys.Delete) { // Delete key deletes the character in front of the caret and does NOT move it
                        if (caretTextPosition == text.Length) return;
                        text = text.Remove(caretTextPosition, 1);
                    }
                }
                AddToHistory();
                Invalidate(); return;
            }

            // Enter key
            if(key_code == Keys.Return) {
                if(contentType == TextBoxContent.SingleLine) {
                    stringConfirm?.Invoke(text); // Invoke confirm
                }
            }

            // Actions
            if(key_ctrl){
                switch (key_code) {
                    case Keys.Z: Undo(); break;
                    case Keys.Y: Redo(); break;
                    case Keys.X: CutString(); break;
                    case Keys.C: CopyString(); break;
                    case Keys.V: PasteString(); break;
                }
            }
        }

        protected override void OnKeyPress(KeyPressEventArgs ev) {
            base.OnKeyPress(ev);

            if (!currentlySelected) return;

            char e = ev.KeyChar;

            // Type text 
            char key = ev.KeyChar;

            bool key_condition = key >= 32; // non-null (above 31)
            bool validChar = key_condition && !key_ctrl;
            bool hasSelectedArea = selectionStart != selectionEnd;

            // If area is selected, delete it
            if(validChar) {
                if (hasSelectedArea) {
                    int removeCount = selectionEnd - selectionStart;
                    if (removeCount > text.Length) { text = ""; }
                    else {
                        text = text.Remove(selectionStart, removeCount);
                        caretTextPosition = selectionStart;
                        selectionEnd = selectionStart;
                    }
                }

                text = text.Insert(caretTextPosition, key.ToString());
                caretTextPosition++;

                stringChanged?.Invoke(text);

                AddToHistory();
                Invalidate();
            }
        }

        public void CutString() {
            // Copy to clipboard
            int selectCount = selectionEnd - selectionStart;
            string sub = text.Substring(selectionStart, selectCount);
            Clipboard.SetText(sub);

            // Cut selected section
            if (selectCount > text.Length) { text = ""; }
            else {
                text = text.Remove(selectionStart, selectCount);
                caretTextPosition = selectionStart;
                selectionEnd = selectionStart;
            }

            AddToHistory();
        }

        public void CopyString() {
            // Copy to clipboard w/o cutting
            int selectCount = selectionEnd - selectionStart;
            string sub = text.Substring(selectionStart, selectCount);
            Clipboard.SetText(sub);
        }

        public void PasteString() {
            // Clear potential selection
            bool hasSelectedArea = selectionStart != selectionEnd;
            if(hasSelectedArea) {
                int selectCount = selectionEnd - selectionStart;
                if (selectCount > text.Length) { text = ""; }
                else {
                    text = text.Remove(selectionStart, selectCount);
                    caretTextPosition = selectionStart;
                    selectionEnd = selectionStart;
                }
            }

            // Paste clipboard
            string clipboard = Clipboard.GetText();
            text = text.Insert(caretTextPosition, clipboard);
            caretTextPosition += clipboard.Length;
            selectionStart = selectionEnd = caretTextPosition;

            AddToHistory();
        }

        public void AddToHistory() {
            textState newState = new textState() {
                text = text,
                selectStart = selectionStart,
                selectEnd = selectionEnd,
                caretPos = caretTextPosition
            };

            int lastElem = historyCap - 1;

            for (int i = 0; i < lastElem; i++) {
                undoStates[i] = undoStates[i + 1];
            }
            undoStates[lastElem] = newState;

            historySelect = historyCap - 1;
        }

        public void Undo() {
            if (!currentlySelected) return;
            historySelect = Math.Max(historySelect - 1, 0);
            SetTextState(historySelect);
        }

        public void Redo() {
            if (!currentlySelected) return;
            historySelect = Math.Min(historySelect + 1, historyCap - 1);
            SetTextState(historySelect);
        }

        public void SetTextState(int undoState) {
            text = undoStates[undoState].text;
            selectionStart = undoStates[undoState].selectStart;
            selectionEnd = undoStates[undoState].selectEnd;
            caretTextPosition = undoStates[undoState].caretPos;
            Invalidate();
        }

    }
}
