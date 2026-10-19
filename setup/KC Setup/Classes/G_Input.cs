using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using KC_Setup.Controls;

namespace KC_Setup.Classes
{

    // Source - https://stackoverflow.com/a/46014022
    // Posted by rqnn, modified by community. See post 'Timeline' for change history
    // Retrieved 2026-09-29, License - CC BY-SA 3.0

    public class LowLevelKeyboardHook {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_KEYUP = 0x101;
        private const int WM_SYSKEYUP = 0x105;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern nint SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, nint hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(nint hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern nint CallNextHookEx(nint hhk, int nCode, nint wParam, nint lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern nint GetModuleHandle(string lpModuleName);

        public delegate nint LowLevelKeyboardProc(int nCode, nint wParam, nint lParam);

        LowLevelKeyboardProc _proc;
        nint _hookID = nint.Zero;

        public LowLevelKeyboardHook() {
            _proc = HookCallback;
        }

        public void HookKeyboard() {
            _hookID = SetHook(_proc);
        }

        public void UnHookKeyboard() {
            UnhookWindowsHookEx(_hookID);
        }

        nint SetHook(LowLevelKeyboardProc proc) {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule) {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        nint HookCallback(int nCode, nint wParam, nint lParam) {
            if (nCode >= 0 && wParam == WM_KEYDOWN || wParam == WM_SYSKEYDOWN) {
                int vkCode = Marshal.ReadInt32(lParam);
                Keys newKey = (Keys)vkCode;
                G_Input.OnKeyPressed(newKey);
            } else if (nCode >= 0 && wParam == WM_KEYUP || wParam == WM_SYSKEYUP) {
                int vkCode = Marshal.ReadInt32(lParam);
                Keys newKey = (Keys)vkCode;
                G_Input.OnKeyReleased(newKey);
            }

            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }
    }


    public class InputMessageFilter : IMessageFilter {
        readonly Form form;

        const int WM_MOUSEMOVE = 0x0200;
        const int WM_LBUTTONDOWN = 0x0201;
        const int WM_RBUTTONDOWN = 0x0204;
        const int WM_MBUTTONDOWN = 0x0207;

        public InputMessageFilter(Form _form) {
            form = _form;
        }

        public bool PreFilterMessage(ref Message m) {
            switch(m.Msg) {
                case WM_MOUSEMOVE: G_Input.mouseMoved?.Invoke(); break;
                case WM_LBUTTONDOWN: G_Input.mouseLeftDown?.Invoke(); G_Input.mouseDown?.Invoke(0); break;
                case WM_RBUTTONDOWN: G_Input.mouseRightDown?.Invoke(); G_Input.mouseDown?.Invoke(1); break;
                case WM_MBUTTONDOWN: G_Input.mouseMiddleDown?.Invoke(); G_Input.mouseDown?.Invoke(2); break;
            }

            return false;
        }
    }

    public static class G_Input {

        public static Keyboard keyboard;

        public static Action mouseLeftDown;
        public static Action mouseMiddleDown;
        public static Action mouseRightDown;

        public static Action mouseMoved;

        /// <summary> Invokes a function with the int being the mouse button that got clicked (0 - left; 1 - right; 2 - middle) </summary>
        public static Action<int> mouseDown;

        public static List<Keys> currentKeys = new List<Keys>();
        public static KeysConverter kc = new KeysConverter();

        public static bool supressKeyInputs = false;

        public static void OnKeyPressed(Keys key) {
            currentKeys.Add(key);
            OnKeyDown();
        }

        public static void OnKeyReleased(Keys key) {
            currentKeys.Remove(key);
        }

        public static void OnKeyDown() {
            #region Keyboard shortcut manager
            if (supressKeyInputs) return;

            List<CR_ToolStrip> tStrips = ToolStripManager.GetAllToolstrips();
            List<Form> tStripReferences = ToolStripManager.GetAllReferences();
            Form activeForm = Form.ActiveForm;
            for (int i = 0; i < tStrips.Count; i++) {

                // Only check toolStrips on the active form
                bool isActiveForm = tStripReferences[i] == activeForm;
                if (!isActiveForm) continue;

                foreach (CR_ToolStrip.Option option in tStrips[i].options) {
                    if (option.dummy) continue;
                    Keys key = option.keyShort;
                    CR_ToolStrip.Option.Moddifiers mod = option.modd;

                    // Check moddifiers & break if they're not down
                    bool ctrlCond = mod == CR_ToolStrip.Option.Moddifiers.Ctrl || mod == CR_ToolStrip.Option.Moddifiers.CtrlShift || mod == CR_ToolStrip.Option.Moddifiers.CtrlAlt;
                    bool shiftCond = mod == CR_ToolStrip.Option.Moddifiers.Shift || mod == CR_ToolStrip.Option.Moddifiers.CtrlShift || mod == CR_ToolStrip.Option.Moddifiers.ShiftAlt;
                    bool altCond = mod == CR_ToolStrip.Option.Moddifiers.Alt || mod == CR_ToolStrip.Option.Moddifiers.ShiftAlt || mod == CR_ToolStrip.Option.Moddifiers.CtrlAlt;

                    bool hasCtrl = false, hasShift = false, hasAlt = false;
                    List<Keys> regularCharacters = new List<Keys>();
                    foreach(Keys _key in currentKeys) {
                        switch(_key) {
                            case Keys.Control: case Keys.LControlKey: case Keys.RControlKey: hasCtrl = true; break;
                            case Keys.ShiftKey: case Keys.LShiftKey: case Keys.RShiftKey: hasShift = true; break;
                            case Keys.Alt: case Keys.Menu: case Keys.LMenu: case Keys.RMenu: hasAlt = true; break;
                            default: regularCharacters.Add(_key); break;
                        }
                    }

                    if (ctrlCond != hasCtrl) { continue; }
                    if (shiftCond != hasShift) { continue; }
                    if (altCond != hasAlt) { continue; }

                    foreach (Keys _key in regularCharacters) {
                        if (_key == key) {
                            option.clickAction.Invoke();
                            break;
                        }
                    }
                }
            }
            #endregion
        }
    }
}
