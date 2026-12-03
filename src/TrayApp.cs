using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace ZhuyinToggle
{
    internal sealed class TrayApp : ApplicationContext
    {
        private readonly GlobalShortcut shortcut = new GlobalShortcut();
        private readonly ImeToggle ime = new ImeToggle();
        private readonly StartupLink startup = new StartupLink(
            Environment.GetFolderPath(Environment.SpecialFolder.Startup), Application.ExecutablePath);
        private readonly NotifyIcon icon = new NotifyIcon();
        private readonly ContextMenuStrip menu = new ContextMenuStrip();
        private readonly SettingsForm settings;
        private readonly EventWaitHandle showSettings;
        private readonly SynchronizationContext uiContext = new WindowsFormsSynchronizationContext();
        private Preferences preferences;
        private string mode;

        public TrayApp(EventWaitHandle showSettings, bool showSettingsOnStart)
        {
            this.showSettings = showSettings;
            bool first;
            string message = "";
            try { preferences = Preferences.Load(out first); }
            catch (Exception ex)
            {
                preferences = new Preferences();
                first = false; // Keep the unreadable file until the user explicitly saves.
                message = "無法讀取偏好設定，暫用 F8：" + ex.Message;
            }
            settings = new SettingsForm(shortcut, startup);
            settings.Saved += value => { preferences = value; UpdateTooltip(); };
            shortcut.Pressed += delegate
            {
                if (settings.ContainsFocus) { settings.ActiveShortcutPressed(); return; }
                try { ime.Toggle(); }
                catch (Exception ex) { icon.ShowBalloonTip(3500, "注音繁簡切換", ex.Message, ToolTipIcon.Warning); }
            };
            ime.Changed += (output, restored) =>
            {
                mode = output;
                UpdateTooltip();
                if (preferences.Notify) icon.ShowBalloonTip(1800, "注音繁簡切換",
                    "已切換為" + output + (restored ? "。" : "。若仍是舊字形，請點一下工作列再點回輸入框。"), ToolTipIcon.Info);
            };
            menu.Items.Add("設定快捷鍵", null, delegate { settings.Open(preferences, ""); });
            menu.Items.Add("結束", null, delegate { ExitThread(); });
            icon.Icon = SystemIcons.Application;
            icon.ContextMenuStrip = menu;
            icon.DoubleClick += delegate { settings.Open(preferences, ""); };
            icon.Visible = true;

            try { shortcut.Apply(preferences.Hotkey, delegate { }); }
            catch (Exception ex) { message += " " + ex.Message; }
            if (first)
            {
                try { preferences.Save(); }
                catch (Exception ex) { message += " 無法儲存偏好設定：" + ex.Message; }
            }
            UpdateTooltip();
            new Thread(WaitForShowSettings) { IsBackground = true, Name = "ZhuyinToggle show settings" }.Start();
            if (showSettingsOnStart || first || message.Length != 0) settings.Open(preferences, message.Trim());
        }

        private void WaitForShowSettings()
        {
            while (true)
            {
                try { showSettings.WaitOne(); }
                catch (ObjectDisposedException) { return; }
                try { uiContext.Post(delegate { if (!settings.IsDisposed) settings.Open(preferences, ""); }, null); }
                catch (ObjectDisposedException) { return; }
                catch (InvalidOperationException) { return; }
            }
        }

        private void UpdateTooltip()
        {
            icon.Text = "注音繁簡切換｜" + (shortcut.Active == Keys.None ? "未註冊" : Shortcut.Label(shortcut.Active))
                + (mode == null ? "" : "｜" + mode);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                icon.Visible = false;
                shortcut.Dispose();
                ime.Dispose();
                settings.Dispose();
                startup.Dispose();
                icon.Dispose();
                menu.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
