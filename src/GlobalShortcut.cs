using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ZhuyinToggle
{
    internal static class Shortcut
    {
        public static bool IsAllowed(Keys keys)
        {
            var code = keys & Keys.KeyCode;
            var mods = keys & Keys.Modifiers;
            if ((mods & ~(Keys.Control | Keys.Alt | Keys.Shift)) != 0) return false;
            if (code >= Keys.F1 && code <= Keys.F24 && code != Keys.F12) return true;
            // Shift + a letter/digit is still ordinary typing. F12 is reserved by Windows.
            return (mods & (Keys.Control | Keys.Alt)) != 0 &&
                ((code >= Keys.A && code <= Keys.Z) || (code >= Keys.D0 && code <= Keys.D9));
        }

        public static string Label(Keys keys)
        {
            var code = keys & Keys.KeyCode;
            string name = code >= Keys.D0 && code <= Keys.D9
                ? ((int)code - (int)Keys.D0).ToString() : code.ToString();
            return ((keys & Keys.Control) != 0 ? "Ctrl + " : "") +
                ((keys & Keys.Alt) != 0 ? "Alt + " : "") +
                ((keys & Keys.Shift) != 0 ? "Shift + " : "") + name;
        }
    }

    internal sealed class GlobalShortcut : NativeWindow, IDisposable
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint key);
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hwnd, int id);

        private int activeId;
        public Keys Active { get; private set; }
        public event Action Pressed;

        public GlobalShortcut()
        {
            CreateHandle(new CreateParams { Parent = new IntPtr(-3) }); // HWND_MESSAGE
        }

        public void Apply(Keys keys, Action persist)
        {
            if (!Shortcut.IsAllowed(keys)) throw new ArgumentException("這組快捷鍵會干擾一般輸入，或由 Windows 保留。");
            if (keys == Active) { persist(); return; }
            int next = activeId == 1 ? 2 : 1;
            uint modifiers = 0x4000; // MOD_NOREPEAT
            if ((keys & Keys.Control) != 0) modifiers |= 2;
            if ((keys & Keys.Alt) != 0) modifiers |= 1;
            if ((keys & Keys.Shift) != 0) modifiers |= 4;
            if (!RegisterHotKey(Handle, next, modifiers, (uint)(keys & Keys.KeyCode)))
            {
                int error = Marshal.GetLastWin32Error();
                throw new Win32Exception(error, "無法註冊 " + Shortcut.Label(keys) +
                    "，可能已被其他程式占用或由系統保留（Windows 錯誤 " + error + "）。");
            }
            try { persist(); }
            catch { UnregisterHotKey(Handle, next); throw; }
            if (activeId != 0) UnregisterHotKey(Handle, activeId);
            Active = keys;
            activeId = next;
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg == 0x0312 && activeId != 0 && message.WParam.ToInt32() == activeId)
            {
                if (Pressed != null) Pressed();
                return;
            }
            base.WndProc(ref message);
        }

        public void Dispose()
        {
            if (activeId != 0) UnregisterHotKey(Handle, activeId);
            DestroyHandle();
        }
    }
}
