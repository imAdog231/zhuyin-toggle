using System;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ZhuyinToggle
{
    internal sealed class Preferences
    {
        private static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZhuyinToggle");
        private static readonly string FileName = Path.Combine(Folder, "preferences.xml");
        public Keys Hotkey = Keys.F8;
        public bool Notify = true;

        public static Preferences Load(out bool first)
        {
            first = !File.Exists(FileName);
            if (first) return new Preferences();
            var root = XElement.Load(FileName);
            var keys = (Keys)(int)root.Element("Hotkey");
            if (!Shortcut.IsAllowed(keys)) throw new InvalidDataException("設定檔中的快捷鍵無效。");
            return new Preferences { Hotkey = keys, Notify = (bool)root.Element("Notify") };
        }

        public void Save()
        {
            Directory.CreateDirectory(Folder);
            string temp = Path.Combine(Folder, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                new XElement("Preferences", new XElement("Hotkey", (int)Hotkey),
                    new XElement("Notify", Notify)).Save(temp);
                if (File.Exists(FileName)) File.Replace(temp, FileName, null);
                else File.Move(temp, FileName);
            }
            finally { File.Delete(temp); }
        }
    }
}
