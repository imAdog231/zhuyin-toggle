using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("ZhuyinToggle")]
[assembly: AssemblyProduct("ZhuyinToggle")]
[assembly: AssemblyDescription("微軟注音繁簡切換")]
[assembly: AssemblyVersion("1.0.2.0")]
[assembly: AssemblyFileVersion("1.0.2.0")]
[assembly: InternalsVisibleTo("ZhuyinToggle.Checks")]

namespace ZhuyinToggle
{
    internal static class Program
    {
        private const string InstanceName = @"Global\ZhuyinToggle.";
        private const string ShowSettingsSuffix = ".show-settings";
        private const uint AsfwAny = 0xFFFFFFFF;
        [DllImport("user32.dll")]
        private static extern bool AllowSetForegroundWindow(uint processId);

        [STAThread]
        private static void Main(string[] args)
        {
            bool showSettings = HasArgument(args, "--show-settings");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var identity = WindowsIdentity.GetCurrent())
            {
                string mutexName = InstanceName + identity.User.Value;
                bool first, eventCreated;
                using (var instance = new Mutex(false, mutexName, out first))
                using (var showEvent = new EventWaitHandle(false, EventResetMode.AutoReset,
                    mutexName + ShowSettingsSuffix, out eventCreated))
                {
                    if (!first)
                    {
                        if (showSettings)
                        {
                            AllowSetForegroundWindow(AsfwAny);
                            showEvent.Set();
                        }
                        return;
                    }
                    using (var tray = new TrayApp(showEvent, showSettings))
                        Application.Run(tray);
                }
            }
        }

        internal static bool HasArgument(string[] args, string name)
        {
            foreach (string arg in args)
                if (string.Equals(arg, name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
    }
}
