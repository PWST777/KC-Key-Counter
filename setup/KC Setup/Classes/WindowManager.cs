using KC_Setup.Forms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KC_Setup.Classes
{
    public static class WindowManager
    {
        
        public static System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

        static AdvancedForm currentForm;
        static WindowAction currentAction = WindowAction.Idle;

        public static Action<AdvancedForm> onFormFocused;

        static WindowManager() {
            InitTimer();
        }
        
        public enum WindowAction {
            Idle,
            Minimizing,
            Closing,
            Reopening
        };

        public static void AttachFocusEvent(AdvancedForm caller) {
            caller.Activated += (s, e) => FocusWindow(caller);
            caller.Deactivate += (s, e) => UnfocusWindow(caller);
        }

        public static void InitTimer() {
            timer.Interval = 20;
            timer.Tick += (s, e) => TimerTick();
            timer.Start();
        }

        public static void TimerTick() {
            if (currentAction == WindowAction.Idle) return;
            if(currentAction == WindowAction.Closing || currentAction == WindowAction.Minimizing) {
                if (currentForm.Opacity <= 0) { FinishAction(currentForm); }
                double decreaseAmount = (currentForm.Opacity + 0.03d) / 2d; // Fade out the window
                currentForm.Opacity -= decreaseAmount;

                Point windowLocation = currentForm.Location; // Move the window upward
                currentForm.Location = new Point(windowLocation.X, windowLocation.Y - (int)(decreaseAmount * 20));

            } else if (currentAction == WindowAction.Reopening) {
                if (currentForm.Opacity >= 1) { FinishAction(currentForm); }
                double increaseAmount = (1f - currentForm.Opacity + 0.03d) / 2d; // Fade in the window
                currentForm.Opacity += increaseAmount;

                Point windowLocation = currentForm.Location; // Move the window downward
                currentForm.Location = new Point(windowLocation.X, windowLocation.Y + (int)(increaseAmount * 20));
            }
        }

        public static void CloseWindow(AdvancedForm form) {
            StartAction(form, WindowAction.Closing);
        }

        public static void MinimizeWindow(AdvancedForm form) {
            StartAction(form, WindowAction.Minimizing);
        }

        public static void RefocusWindow(AdvancedForm form) {
            StartAction(form, WindowAction.Reopening);
        }

        public static void FocusWindow(AdvancedForm form) {
            if (currentForm == form) {
                StartAction(form, WindowAction.Reopening); }
            else {
                onFormFocused?.Invoke(form);
                form.Opacity = 1;
            }
        }

        public static void UnfocusWindow(AdvancedForm form) {
            if (currentAction != WindowAction.Idle && currentForm == form) return;
            try {
                form.Opacity = 0.7;
            } catch { }
        }

        public static void MaximizeWindow(AdvancedForm form) { // No animation for this yet 3:
            if(currentForm.WindowState == FormWindowState.Maximized) {
                currentForm.WindowState = FormWindowState.Normal;
            } else if (currentForm.WindowState == FormWindowState.Normal) {
                currentForm.WindowState = FormWindowState.Maximized;
            }
        }

        public static void StartAction(AdvancedForm form, WindowAction action) {
            bool needsFinishing = action != currentAction && currentAction != WindowAction.Idle;
            if(needsFinishing) { // If the animation hasn't finished, abruptly end it
                FinishAction(currentForm);
            }
            currentForm = form;
            currentAction = action;
        }

        // Call when the animation needs to finish
        public static void FinishAction(AdvancedForm form) {
            if(currentAction == WindowAction.Closing) { 
                form.Close(); 
                currentAction = WindowAction.Idle; 
            } else if (currentAction == WindowAction.Minimizing) {
                form.WindowState = FormWindowState.Minimized;
                currentAction = WindowAction.Idle;
            } else if (currentAction == WindowAction.Reopening) {
                form.Opacity = 1d;
                currentAction = WindowAction.Idle;
            } else {
                currentAction = WindowAction.Idle;
            }
        }

        public static void OpenRenameForm(string output, Action<string> onSubmit = null) {
            RenameForm rename = new RenameForm(output);
            rename.onSubmit = onSubmit;
            rename.Show();
        }

        public static void OpenColorSelectForm(Color start, Action<Color> final) {
            ColorSelectForm csform = new ColorSelectForm(start, final);
            csform.Show();
        }

        public static void OpenColorSchemeForm(string startName) {
            CustomColorSchemeSelect csform = new CustomColorSchemeSelect(startName);
            csform.Show();
        }
    }
}
