using System;
using System.IO;
using System.Runtime.InteropServices;

namespace ZhuyinToggle
{
    internal sealed class StartupLink : IDisposable
    {
        private readonly string folder, executable, current, legacy;
        private readonly dynamic shell;

        public StartupLink(string folder, string executable)
        {
            this.folder = folder;
            this.executable = executable;
            current = Path.Combine(folder, "ZhuyinToggle.lnk");
            legacy = Path.Combine(folder, "ZhuyinToggle-F8.lnk");
            shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
        }

        private bool PointsHere(string path)
        {
            if (!File.Exists(path)) return false;
            dynamic link = shell.CreateShortcut(path);
            try { return string.Equals((string)link.TargetPath, executable, StringComparison.OrdinalIgnoreCase); }
            finally { Marshal.FinalReleaseComObject(link); }
        }

        public bool Enabled
        {
            get
            {
                if (File.Exists(legacy)) return !File.Exists(current) && PointsHere(legacy);
                return PointsHere(current);
            }
        }

        public void SetEnabled(bool enabled)
        {
            if (!enabled)
            {
                if (PointsHere(current)) File.Delete(current);
                if (PointsHere(legacy)) File.Delete(legacy);
                return;
            }
            Directory.CreateDirectory(folder);
            // Replace the legacy link in place so there is never a second startup entry.
            string destination = File.Exists(legacy) && !File.Exists(current) ? legacy : current;
            string staged = Path.Combine(Path.GetDirectoryName(folder), "ZhuyinToggle-" + Guid.NewGuid() + ".lnk");
            try
            {
                dynamic link = shell.CreateShortcut(staged);
                try
                {
                    link.TargetPath = executable;
                    link.WorkingDirectory = Path.GetDirectoryName(executable);
                    link.Arguments = ""; // Startup stays in the tray; only setup passes --show-settings.
                    link.Description = "微軟注音繁簡切換";
                    link.Save();
                }
                finally { Marshal.FinalReleaseComObject(link); }
                if (File.Exists(destination)) File.Replace(staged, destination, null);
                else File.Move(staged, destination);
                if (destination == current) File.Delete(legacy);
            }
            finally { File.Delete(staged); }
        }

        public void Dispose() { Marshal.FinalReleaseComObject(shell); }
    }
}
