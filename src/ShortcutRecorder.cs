using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ZhuyinToggle
{
    internal sealed class ShortcutRecorder : TextBox
    {
        // An occupied shortcut goes to its owner before WinForms sees WM_KEYDOWN.
        // Intercept candidate chords only while the user is in this recording field.
        private delegate IntPtr KeyboardProc(int code, IntPtr message, IntPtr data);
        private readonly KeyboardProc callback;
        private IntPtr hook;
        [DllImport("user32.dll")]
        private static extern IntPtr SetWindowsHookEx(int type, KeyboardProc proc, IntPtr module, uint thread);
        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr handle);
        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr message, IntPtr data);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandle(string name);
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(Keys key);

        public event Action<Keys> Recorded;

        public ShortcutRecorder() { callback = CaptureShortcut; }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            if (hook == IntPtr.Zero) hook = SetWindowsHookEx(13, callback, GetModuleHandle(null), 0);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            StopRecording();
            base.OnLostFocus(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            StopRecording();
            base.OnHandleDestroyed(e);
        }

        private void StopRecording()
        {
            if (hook != IntPtr.Zero) UnhookWindowsHookEx(hook);
            hook = IntPtr.Zero;
        }

        private IntPtr CaptureShortcut(int code, IntPtr message, IntPtr data)
        {
            int msg = message.ToInt32();
            if (code >= 0 && (msg == 0x100 || msg == 0x104) && Focused &&
                FindForm().Handle == GetForegroundWindow())
            {
                Keys keys = (Keys)Marshal.ReadInt32(data); // KBDLLHOOKSTRUCT.vkCode
                if (GetAsyncKeyState(Keys.ControlKey) < 0) keys |= Keys.Control;
                if (GetAsyncKeyState(Keys.Menu) < 0) keys |= Keys.Alt;
                if (GetAsyncKeyState(Keys.ShiftKey) < 0) keys |= Keys.Shift;
                if (Shortcut.IsAllowed(keys) && Recorded != null)
                {
                    Recorded(keys);
                    return new IntPtr(1);
                }
            }
            return CallNextHookEx(hook, code, message, data);
        }
    }
}
