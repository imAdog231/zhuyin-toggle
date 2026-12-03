using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using ZhuyinToggle;
using Shortcut = ZhuyinToggle.Shortcut;

internal static class CoreChecks
{
    private static void Expect(bool condition, string detail)
    {
        if (!condition) throw new InvalidOperationException(detail);
    }

    private static string FindRepositoryFile(string relative)
    {
        string folder = AppDomain.CurrentDomain.BaseDirectory;
        while (folder != null)
        {
            string path = Path.Combine(folder, relative);
            if (File.Exists(path)) return path;
            folder = Path.GetDirectoryName(folder);
        }
        throw new FileNotFoundException("Cannot find " + relative);
    }

    private static string ShortcutArguments(string path)
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
        try
        {
            dynamic link = shell.CreateShortcut(path);
            try { return (string)link.Arguments; }
            finally { Marshal.FinalReleaseComObject(link); }
        }
        finally { Marshal.FinalReleaseComObject(shell); }
    }

    private static void TestCommandLine()
    {
        Expect(Program.HasArgument(new[] { "--show-settings" }, "--show-settings"), "Missing show-settings argument");
        Expect(Program.HasArgument(new[] { "--SHOW-SETTINGS" }, "--show-settings"), "Arguments should be case-insensitive");
        Expect(!Program.HasArgument(new[] { "--show-settings=0", "" }, "--show-settings"), "Unexpected argument match");
        Console.WriteLine("PASS --show-settings argument: exact and case-insensitive, no prefix match");
    }

    private static void TestInstallerArguments()
    {
        string iss = File.ReadAllText(FindRepositoryFile(Path.Combine("installer", "ZhuyinToggle.iss")));
        string run = Regex.Match(iss, @"\[Run\]([\s\S]*?)(?:\r?\n\[|$)").Groups[1].Value;
        Expect(Regex.IsMatch(run, @"Filename:\s*""\{app\}\\ZhuyinToggle\.exe"";\s*Parameters:\s*""--show-settings"""),
            "Installer must launch ZhuyinToggle.exe with --show-settings");
        Console.WriteLine("PASS installer [Run] passes --show-settings");
    }

    private static void TestKeys()
    {
        foreach (Keys key in new[] { Keys.F8, Keys.F9, Keys.Control | Keys.Alt | Keys.B })
            Expect(Shortcut.IsAllowed(key), "Rejected " + key);
        foreach (Keys key in new[] { Keys.A, Keys.Z, Keys.D0, Keys.D9, Keys.NumPad1, Keys.Space,
                Keys.Enter, Keys.Back, Keys.Shift | Keys.A, Keys.F12 })
            Expect(!Shortcut.IsAllowed(key), "Accepted " + key);
        Console.WriteLine("PASS hotkey allowlist: F8, F9, Ctrl+Alt+B accepted; typing keys rejected");
    }

    private static void TestPreferences()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZhuyinToggle");
        string file = Path.Combine(folder, "preferences.xml");
        bool created;
        using (var identity = WindowsIdentity.GetCurrent())
        using (var guard = new Mutex(false, @"Global\ZhuyinToggle." + identity.User.Value, out created))
        {
            // Do not move, replace or delete an existing user's preferences, even temporarily.
            if (!created || File.Exists(file))
                throw new InvalidOperationException("Run preferences checks in a clean Windows test profile.");
            bool hadFolder = Directory.Exists(folder);
            try
            {
                bool first;
                var settings = Preferences.Load(out first);
                Expect(first && settings.Hotkey == Keys.F8 && settings.Notify, "Wrong defaults");
                foreach (bool notify in new[] { false, true })
                {
                    settings.Hotkey = notify ? Keys.F9 : Keys.Control | Keys.Alt | Keys.B;
                    settings.Notify = notify;
                    settings.Save();
                    var xml = XElement.Load(file);
                    Expect((int)xml.Element("Hotkey") == (int)settings.Hotkey &&
                        (bool)xml.Element("Notify") == notify, "Wrong persisted fields");
                    var loaded = Preferences.Load(out first);
                    Expect(!first && loaded.Hotkey == settings.Hotkey && loaded.Notify == notify, "Wrong round trip");
                }
            }
            finally
            {
                File.Delete(file);
                if (!hadFolder && Directory.Exists(folder)) Directory.Delete(folder);
            }
        }
        Console.WriteLine("PASS %LocalAppData%\\ZhuyinToggle\\preferences.xml: defaults, create, replace, reload, notifications off/on");
    }

    private static void TestStartup()
    {
        string root = Path.Combine(Path.GetTempPath(), "ZhuyinToggle-check-" + Guid.NewGuid().ToString("N"));
        string folder = Path.Combine(root, "Startup");
        string current = Path.Combine(folder, "ZhuyinToggle.lnk");
        string legacy = Path.Combine(folder, "ZhuyinToggle-F8.lnk");
        Directory.CreateDirectory(folder);
        try
        {
            using (var app = new StartupLink(folder, typeof(GlobalShortcut).Assembly.Location))
            using (var old = new StartupLink(folder, Application.ExecutablePath))
            {
                Expect(!app.Enabled, "Unexpected startup default");
                app.SetEnabled(true);
                Expect(File.Exists(current) && app.Enabled && !old.Enabled, "Wrong shortcut target");
                Expect(string.IsNullOrEmpty(ShortcutArguments(current)),
                    "Startup shortcut must not pass --show-settings");
                app.SetEnabled(false);
                Expect(!File.Exists(current) && !app.Enabled, "Did not disable");
                old.SetEnabled(true);
                File.Move(current, legacy);
                Expect(old.Enabled && !app.Enabled, "Wrong legacy fixture");
                app.SetEnabled(true);
                Expect(app.Enabled && !old.Enabled && Directory.GetFiles(folder, "*.lnk").Length == 1, "Legacy migration");
                File.Copy(legacy, current);
                app.SetEnabled(true);
                Expect(app.Enabled && File.Exists(current) && !File.Exists(legacy), "Duplicate entries remain");
                app.SetEnabled(false);
                Expect(Directory.GetFiles(folder).Length == 0, "Shortcut left after disabling");
            }
        }
        finally { Directory.Delete(root, true); } // Unique directory created above, never the user's Startup folder.
        Console.WriteLine("PASS real .lnk: create, target, remove, migrate old F8 link, deduplicate");
    }

    private static void ExpectOccupied(GlobalShortcut applicant, Keys key)
    {
        try { applicant.Apply(key, delegate { throw new InvalidOperationException("Conflict reached persistence"); }); }
        catch (Win32Exception ex)
        {
            if (ex.NativeErrorCode == 1409) return; // ERROR_HOTKEY_ALREADY_REGISTERED
            throw;
        }
        throw new InvalidOperationException("Expected a Windows hotkey conflict");
    }

    private static void TestConflict()
    {
        Keys original = Keys.Control | Keys.Alt | Keys.F20;
        Keys candidate = Keys.Control | Keys.Alt | Keys.F21;
        using (var app = new GlobalShortcut())
        using (var other = new GlobalShortcut())
        using (var probe = new GlobalShortcut())
        {
            app.Apply(original, delegate { });
            other.Apply(candidate, delegate { });
            ExpectOccupied(app, candidate);
            Expect(app.Active == original, "Old binding was lost");
            ExpectOccupied(probe, original); // Verify Windows still holds it, not just the cached Active property.
            app.Apply(Keys.Control | Keys.Alt | Keys.F22, delegate { });
            probe.Apply(original, delegate { }); // Only a successful rebind releases the old key.
        }
        Console.WriteLine("PASS RegisterHotKey conflict 1409: no save; old key still owned until successful rebind");
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            TestCommandLine();
            TestInstallerArguments();
            TestKeys();
            TestPreferences();
            TestStartup();
            TestConflict();
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
