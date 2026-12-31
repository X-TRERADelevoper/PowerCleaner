using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace PowerCleanerUninstall
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new UninstallForm());
        }
    }

    class UninstallForm : Form
    {
        readonly Color accent = Color.FromArgb(46, 204, 113);
        Label status;
        CheckBox removeData;
        Button action;
        bool done;

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool MoveFileEx(string existing, string target, int flags);
        const int DelayUntilReboot = 4;

        public UninstallForm()
        {
            Text = "Удаление PowerCleaner";
            ClientSize = new Size(480, 230);
            BackColor = Color.Black;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            Label title = new Label();
            title.Text = "Удаление PowerCleaner";
            title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            title.ForeColor = accent;
            title.SetBounds(20, 15, 440, 35);

            status = new Label();
            status.Text = "Программа будет удалена с этого компьютера.";
            status.SetBounds(22, 60, 440, 40);

            removeData = new CheckBox();
            removeData.Text = "Удалить также карантин, базу hashes.txt и whitelist.txt";
            removeData.Checked = true;
            removeData.SetBounds(22, 108, 440, 25);

            action = new Button();
            action.Text = "Удалить";
            action.FlatStyle = FlatStyle.Flat;
            action.BackColor = accent;
            action.ForeColor = Color.Black;
            action.SetBounds(175, 155, 130, 36);
            action.Click += OnAction;

            Label sign = new Label();
            sign.Text = "сделано X-TRERA";
            sign.ForeColor = Color.Gray;
            sign.TextAlign = ContentAlignment.BottomRight;
            sign.SetBounds(330, 205, 142, 20);

            Controls.AddRange(new Control[] { title, status, removeData, action, sign });
        }

        void OnAction(object sender, EventArgs e)
        {
            if (done) { Close(); return; }
            action.Enabled = false;
            try
            {
                foreach (Process p in Process.GetProcessesByName("PowerCleaner"))
                {
                    p.Kill();
                    p.WaitForExit(5000);
                }
                RemoveShortcuts();
                RemoveFiles();
                using (RegistryKey root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                {
                    root.DeleteSubKeyTree("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\PowerCleaner", false);
                }
                done = true;
                removeData.Enabled = false;
                status.ForeColor = accent;
                status.Text = "Удаление завершено. Временная копия удалителя исчезнет после перезагрузки.";
                action.Text = "Готово";
            }
            catch (Exception ex)
            {
                status.ForeColor = Color.OrangeRed;
                status.Text = "Ошибка: " + ex.Message;
            }
            action.Enabled = true;
        }

        static void RemoveShortcuts()
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
            File.Delete(Path.Combine(desktop, "PowerCleaner.lnk"));
            string menu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms), "PowerCleaner");
            if (Directory.Exists(menu)) Directory.Delete(menu, true);
        }

        // Удаляются только файлы PowerCleaner: чужие файлы в папке не затрагиваются.
        void RemoveFiles()
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            string[] program = new string[] { "PowerCleaner.exe", "powercleaner.ico", "settings.ini" };
            foreach (string name in program) File.Delete(Path.Combine(dir, name));
            if (removeData.Checked)
            {
                string[] data = new string[] { "hashes.txt", "whitelist.txt", "powercleaner.log" };
                foreach (string name in data) File.Delete(Path.Combine(dir, name));
                string quarantine = Path.Combine(dir, "Quarantine");
                if (Directory.Exists(quarantine))
                {
                    foreach (string f in Directory.GetFiles(quarantine, "*.quarantine")) File.Delete(f);
                    foreach (string f in Directory.GetFiles(quarantine, "*.meta")) File.Delete(f);
                    if (Directory.GetFileSystemEntries(quarantine).Length == 0) Directory.Delete(quarantine);
                }
            }
            RemoveSelf(dir);
        }

        // Работающий exe нельзя удалить, но можно переместить и удалить при перезагрузке.
        static void RemoveSelf(string dir)
        {
            string self = Application.ExecutablePath;
            string moved = Path.Combine(Path.GetTempPath(), "pc-uninstall-" + Guid.NewGuid().ToString("N") + ".tmp");
            Environment.CurrentDirectory = Environment.SystemDirectory;
            try { File.Move(self, moved); }
            catch (IOException)
            {
                moved = self + ".old";
                File.Delete(moved);
                File.Move(self, moved);
            }
            MoveFileEx(moved, null, DelayUntilReboot);
            string folder = dir.TrimEnd('\\');
            if (Directory.GetFileSystemEntries(folder).Length == 0) Directory.Delete(folder);
        }
    }
}
