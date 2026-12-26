using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security.Principal;
using System.Windows.Forms;
using Microsoft.Win32;

namespace PowerCleanerUninstall
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            WindowsPrincipal p = new WindowsPrincipal(WindowsIdentity.GetCurrent());
            if (!p.IsInRole(WindowsBuiltInRole.Administrator))
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo(Application.ExecutablePath);
                    psi.UseShellExecute = true;
                    psi.Verb = "runas";
                    Process.Start(psi);
                }
                catch (Win32Exception)
                {
                    MessageBox.Show("Для удаления нужны права администратора.", "PowerCleaner");
                }
                return;
            }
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

        public UninstallForm()
        {
            Text = "Удаление PowerCleaner";
            ClientSize = new Size(480, 220);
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
            status.SetBounds(22, 65, 440, 25);

            removeData = new CheckBox();
            removeData.Text = "Удалить также карантин, базу hashes.txt и whitelist.txt";
            removeData.Checked = true;
            removeData.SetBounds(22, 100, 440, 25);

            action = new Button();
            action.Text = "Удалить";
            action.FlatStyle = FlatStyle.Flat;
            action.BackColor = accent;
            action.ForeColor = Color.Black;
            action.SetBounds(175, 145, 130, 36);
            action.Click += OnAction;

            Label sign = new Label();
            sign.Text = "сделано X-TRERA";
            sign.ForeColor = Color.Gray;
            sign.Font = new Font("Segoe UI", 7.5F);
            sign.TextAlign = ContentAlignment.BottomRight;
            sign.SetBounds(340, 195, 132, 18);

            Controls.AddRange(new Control[] { title, status, removeData, action, sign });
            FormClosed += OnClosedForm;
        }

        void OnAction(object sender, EventArgs e)
        {
            if (done) { Close(); return; }
            action.Enabled = false;
            try
            {
                KillProcesses();
                RemoveShortcuts();
                using (RegistryKey root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                {
                    root.DeleteSubKeyTree("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\PowerCleaner", false);
                }
                done = true;
                removeData.Enabled = false;
                status.Text = "Удаление завершено";
                status.ForeColor = accent;
                action.Text = "Готово";
            }
            catch (Exception ex)
            {
                status.Text = "Ошибка: " + ex.Message;
                status.ForeColor = Color.OrangeRed;
            }
            action.Enabled = true;
        }

        static void KillProcesses()
        {
            foreach (Process p in Process.GetProcessesByName("PowerCleaner"))
            {
                p.Kill();
                p.WaitForExit(5000);
            }
        }

        static void RemoveShortcuts()
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
            File.Delete(Path.Combine(desktop, "PowerCleaner.lnk"));
            string menu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms), "PowerCleaner");
            if (Directory.Exists(menu)) Directory.Delete(menu, true);
        }

        void OnClosedForm(object sender, FormClosedEventArgs e)
        {
            if (!done) return;
            string dir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');

            // Удаляются только файлы PowerCleaner: чужое в выбранной папке не пострадает.
            string cmd = "choice /t 3 /d y /n >nul";
            cmd += Del(dir, "PowerCleaner.exe") + Del(dir, "powercleaner.ico") + Del(dir, "Uninstall.exe");
            if (removeData.Checked)
            {
                cmd += Del(dir, "hashes.txt") + Del(dir, "whitelist.txt") + Del(dir, "powercleaner.log");
                cmd += Del(dir, "Quarantine\\*.quarantine") + Del(dir, "Quarantine\\*.meta");
                cmd += " & rmdir \"" + Path.Combine(dir, "Quarantine") + "\"";
            }
            cmd += " & rmdir \"" + dir + "\"";

            ProcessStartInfo psi = new ProcessStartInfo(
                Path.Combine(Environment.SystemDirectory, "cmd.exe"), "/d /s /c \"" + cmd + "\"");
            psi.CreateNoWindow = true;
            psi.UseShellExecute = false;
            psi.WorkingDirectory = Environment.SystemDirectory;
            Process.Start(psi);
        }

        static string Del(string dir, string name)
        {
            return " & del /f /q \"" + Path.Combine(dir, name) + "\"";
        }
    }
}