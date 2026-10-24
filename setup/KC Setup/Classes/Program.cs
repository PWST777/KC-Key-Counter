using System.Runtime.InteropServices;

namespace KC_Setup.Classes
{
    internal static class Program
    {

        [DllImport("user32.dll")]
        private static extern bool RegisterHotkey(int id, uint fsModifiers, uint vk);

        private static bool lctrlKeyPressed;
        private static bool f1KeyPressed;

        [STAThread]
        static void Main() {

            // Initialize static classes
            CursorManage.Initial();
            SaveManage.Initial();

            LowLevelKeyboardHook kbh = new LowLevelKeyboardHook();
            kbh.HookKeyboard();

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}