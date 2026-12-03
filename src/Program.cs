using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("ZhuyinToggle")]
[assembly: AssemblyProduct("ZhuyinToggle")]
[assembly: AssemblyDescription("微軟注音繁簡切換")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: InternalsVisibleTo("ZhuyinToggle.Checks")]

namespace ZhuyinToggle
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var identity = WindowsIdentity.GetCurrent())
            {
                bool first;
                using (var instance = new Mutex(false, @"Global\ZhuyinToggle." + identity.User.Value, out first))
                {
                    if (!first) return;
                    using (var tray = new TrayApp())
                        Application.Run(tray);
                }
            }
        }
    }
}
