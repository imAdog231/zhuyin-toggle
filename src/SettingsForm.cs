using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ZhuyinToggle
{
    internal sealed class SettingsForm : Form
    {
        private const int SwRestore = 9;
        private const uint SwpNoSize = 0x0001;
        private const uint SwpNoMove = 0x0002;
        private const uint SwpShowWindow = 0x0040;
        private static readonly IntPtr HwndTopmost = new IntPtr(-1);
        private static readonly IntPtr HwndNotTopmost = new IntPtr(-2);
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y,
            int cx, int cy, uint flags);

        private readonly Label active = new Label { AutoSize = true };
        private readonly ShortcutRecorder recorder = new ShortcutRecorder { ReadOnly = true, Width = 195, AccessibleName = "錄入快捷鍵" };
        private readonly CheckBox notify = new CheckBox { Text = "顯示繁簡切換通知", AutoSize = true };
        private readonly CheckBox autoStart = new CheckBox { Text = "登入 Windows 時自動啟動", AutoSize = true, AutoCheck = false };
        private readonly Label status = new Label { AutoSize = true, MaximumSize = new Size(445, 0), ForeColor = Color.DarkRed };
        private readonly Timer refresh = new Timer { Interval = 800 };
        private readonly StartupLink startup;
        private readonly GlobalShortcut shortcut;
        private Keys candidate;
        private string startupError;
        public event Action<Preferences> Saved;

        public SettingsForm(GlobalShortcut shortcut, StartupLink startup)
        {
            this.shortcut = shortcut;
            this.startup = startup;
            Text = "微軟注音繁簡切換｜設定快捷鍵";
            Font = SystemFonts.MessageBoxFont;
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            var layout = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown,
                WrapContents = false, AutoSize = true, Padding = new Padding(16), Dock = DockStyle.Fill };
            var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
            var reset = new Button { Text = "恢復預設 F8", AutoSize = true };
            var save = new Button { Text = "儲存設定", AutoSize = true };
            reset.Click += delegate { Record(Keys.F8); };
            recorder.Recorded += Record;
            save.Click += delegate { SaveChanges(); };
            autoStart.Click += delegate
            {
                try { startup.SetEnabled(!startup.Enabled); status.Text = ""; }
                catch (Exception ex) { status.Text = "無法變更自啟捷徑：" + ex.GetBaseException().Message; }
                RefreshStartup();
            };
            refresh.Tick += delegate { RefreshStartup(); };
            row.Controls.Add(recorder);
            row.Controls.Add(reset);
            layout.Controls.Add(active);
            layout.Controls.Add(new Label { Text = "點選下方欄位，直接按下新快捷鍵：", AutoSize = true });
            layout.Controls.Add(row);
            layout.Controls.Add(new Label { Text = "例如 F9 或 Ctrl + Alt + B；Tab 可離開錄入欄。", AutoSize = true });
            layout.Controls.Add(notify);
            layout.Controls.Add(autoStart);
            layout.Controls.Add(save);
            layout.Controls.Add(status);
            Controls.Add(layout);
        }

        public void Open(Preferences settings, string message)
        {
            if (!Visible)
            {
                Record(settings.Hotkey);
                notify.Checked = settings.Notify;
                status.Text = message;
                UpdateActive();
                RefreshStartup();
                Show();
            }
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            ShowWindow(Handle, SwRestore);
            // Briefly make the window topmost, then normal, so another foreground window cannot cover it.
            SetWindowPos(Handle, HwndTopmost, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpShowWindow);
            SetWindowPos(Handle, HwndNotTopmost, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpShowWindow);
            BringToFront();
            Activate();
            SetForegroundWindow(Handle);
        }

        private void UpdateActive()
        {
            active.Text = "目前生效的快捷鍵：" + (shortcut.Active == Keys.None ? "未註冊" : Shortcut.Label(shortcut.Active));
        }

        private void RefreshStartup()
        {
            // Inspect the actual .lnk even if it was changed in Explorer while this form was open.
            try
            {
                autoStart.Checked = startup.Enabled;
                autoStart.Enabled = true;
                if (startupError != null && status.Text == startupError) status.Text = "";
                startupError = null;
            }
            catch (Exception ex)
            {
                autoStart.Checked = false;
                autoStart.Enabled = false;
                startupError = "無法讀取自啟捷徑：" + ex.GetBaseException().Message;
                status.Text = startupError;
            }
        }

        private void Record(Keys keys)
        {
            candidate = keys;
            recorder.Text = Shortcut.Label(keys);
            status.Text = "";
        }

        public void ActiveShortcutPressed()
        {
            // Windows delivers the already-registered key as WM_HOTKEY, even in the recorder.
            if (recorder.Focused) Record(shortcut.Active);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (!recorder.Focused || keyData == Keys.Tab || keyData == (Keys.Shift | Keys.Tab))
                return base.ProcessCmdKey(ref msg, keyData);
            var code = keyData & Keys.KeyCode;
            if (code == Keys.ControlKey || code == Keys.Menu || code == Keys.ShiftKey) return true;
            if (Shortcut.IsAllowed(keyData)) Record(keyData);
            else status.Text = "請用功能鍵（F12 除外），或用 Ctrl／Alt 搭配英數字。";
            return true;
        }

        private void SaveChanges()
        {
            var next = new Preferences { Hotkey = candidate, Notify = notify.Checked };
            try
            {
                shortcut.Apply(candidate, next.Save);
                if (Saved != null) Saved(next);
                UpdateActive();
                status.ForeColor = SystemColors.ControlText;
                status.Text = "設定已儲存，立即生效。";
            }
            catch (Exception ex)
            {
                status.ForeColor = Color.DarkRed;
                status.Text = "未儲存：" + ex.Message + (shortcut.Active == Keys.None
                    ? " 請改用其他快捷鍵。" : " 原快捷鍵 " + Shortcut.Label(shortcut.Active) + " 仍可使用。");
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            refresh.Enabled = Visible;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; Hide(); }
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) refresh.Dispose();
            base.Dispose(disposing);
        }
    }
}
