using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ZhuyinToggle
{
    internal sealed class ImeToggle : IDisposable
    {
        private const string RegistryPath = @"SOFTWARE\Microsoft\IME\15.0\IMETC";
        private const string ValueName = "Enable Simplified Chinese Output";
        private readonly Form focusWindow = new Form
        {
            ShowInTaskbar = false, FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual, Location = Point.Empty,
            Size = new Size(10, 10), Opacity = 0.01
        };
        private readonly Timer timer = new Timer { Interval = 120 };
        private IntPtr previousWindow;
        private string output;
        public event Action<string, bool> Changed;

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr window);

        public ImeToggle()
        {
            timer.Tick += delegate { ReturnFocus(); };
        }

        public void Toggle()
        {
            if (timer.Enabled) return;
            using (var key = Registry.CurrentUser.OpenSubKey(RegistryPath, true))
            {
                string current = key == null ? null : key.GetValue(ValueName) as string;
                if (current != "0x00000000" && current != "0x00000001")
                    throw new InvalidOperationException("找不到相容的注音設定。請在微軟注音「一般」設定手動切換一次繁簡，再試一次。");
                bool simplified = current == "0x00000000";
                key.SetValue(ValueName, simplified ? "0x00000001" : "0x00000000", RegistryValueKind.String);
                output = simplified ? "簡體中文" : "繁體中文";
            }
            previousWindow = GetForegroundWindow();
            if (previousWindow == IntPtr.Zero) { Report(false); return; }
            focusWindow.Show();
            focusWindow.Activate();
            timer.Start();
        }

        private void ReturnFocus()
        {
            timer.Stop();
            // If the user has moved on during the 120 ms interval, leave their new window alone.
            bool restored = GetForegroundWindow() == focusWindow.Handle && SetForegroundWindow(previousWindow);
            focusWindow.Hide();
            Report(restored);
        }

        private void Report(bool restored)
        {
            if (Changed != null) Changed(output, restored);
        }

        public void Dispose()
        {
            timer.Dispose();
            focusWindow.Dispose();
        }
    }
}
