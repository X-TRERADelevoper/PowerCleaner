using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("PowerCleaner Setup")]
[assembly: System.Reflection.AssemblyProduct("PowerCleaner")]
[assembly: System.Reflection.AssemblyCompany("X-TRERA")]
[assembly: System.Reflection.AssemblyVersion("0.5.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("0.5.0.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("0.5.0-beta-20261231-NYUP")]

namespace PowerCleanerSetup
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
                    MessageBox.Show("Нужны права администратора.\nAdministrator rights are required.", "PowerCleaner");
                }
                return;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SetupForm());
        }
    }

    // Переводы. Чего нет в таблице, показывается по-английски.
    static class Tr
    {
        static readonly string[] keys = new string[] { "Full scan", "Scan folder", "Autorun", "Monitoring", "Quarantine", "Clean Temp", "Refresh health", "Settings", "System health", "Stop", "Ready", "Save", "PowerCleaner Setup", "Language:", "Install folder:", "Browse...", "Run PowerCleaner", "Install", "Finish", "Installation complete" };
        static readonly string[] rows = new string[] {
            "kk|Қазақша|Толық тексеру|Қалтаны тексеру|Автоіске қосу|Бақылау|Карантин|Temp тазалау|Күйді жаңарту|Баптаулар|Жүйе күйі|Тоқтату|Дайын|Сақтау|PowerCleaner орнатушысы|Тіл:|Орнату қалтасы:|Шолу...|PowerCleaner іске қосу|Орнату|Дайын|Орнату аяқталды",
            "uk|Українська|Повна перевірка|Перевірити папку|Автозапуск|Моніторинг|Карантин|Очистити Temp|Оновити стан|Налаштування|Стан системи|Стоп|Готово|Зберегти|Встановлення PowerCleaner|Мова:|Папка встановлення:|Огляд...|Запустити PowerCleaner|Встановити|Готово|Встановлення завершено",
            "be|Беларуская|Поўная праверка|Праверыць папку|Аўтазапуск|Маніторынг|Каранцін|Ачысціць Temp|Абнавіць стан|Налады|Стан сістэмы|Стоп|Гатова|Захаваць|Усталяванне PowerCleaner|Мова:|Папка ўсталявання:|Агляд...|Запусціць PowerCleaner|Усталяваць|Гатова|Усталяванне завершана",
            "uz|Oʻzbekcha|Toʻliq tekshiruv|Papkani tekshirish|Avtoyuklash|Kuzatuv|Karantin|Temp tozalash|Holatni yangilash|Sozlamalar|Tizim holati|Toʻxtatish|Tayyor|Saqlash|PowerCleaner oʻrnatuvchisi|Til:|Oʻrnatish papkasi:|Tanlash...|PowerCleanerni ishga tushirish|Oʻrnatish|Tayyor|Oʻrnatish tugadi",
            "ky|Кыргызча|Толук текшерүү|Папканы текшерүү|Авто иштетүү|Көзөмөл|Карантин|Temp тазалоо|Абалды жаңыртуу|Жөндөөлөр|Системанын абалы|Токтотуу|Даяр|Сактоо|PowerCleaner орнотуучу|Тил:|Орнотуу папкасы:|Тандоо...|PowerCleaner иштетүү|Орнотуу|Даяр|Орнотуу аяктады",
            "az|Azərbaycanca|Tam yoxlama|Qovluğu yoxla|Avtobaşlatma|İzləmə|Karantin|Temp təmizlə|Vəziyyəti yenilə|Ayarlar|Sistemin vəziyyəti|Dayandır|Hazır|Saxla|PowerCleaner quraşdırıcısı|Dil:|Quraşdırma qovluğu:|Seç...|PowerCleaner-i başlat|Quraşdır|Hazır|Quraşdırma tamamlandı",
            "de|Deutsch|Vollständiger Scan|Ordner scannen|Autostart|Überwachung|Quarantäne|Temp leeren|Status prüfen|Einstellungen|Systemzustand|Stopp|Bereit|Speichern|PowerCleaner Setup|Sprache:|Installationsordner:|Durchsuchen...|PowerCleaner starten|Installieren|Fertig|Installation abgeschlossen",
            "fr|Français|Analyse complète|Analyser un dossier|Démarrage auto|Surveillance|Quarantaine|Vider Temp|Actualiser l’état|Paramètres|État du système|Arrêter|Prêt|Enregistrer|Installation de PowerCleaner|Langue :|Dossier d’installation :|Parcourir...|Lancer PowerCleaner|Installer|Terminer|Installation terminée",
            "es|Español|Análisis completo|Analizar carpeta|Inicio automático|Vigilancia|Cuarentena|Limpiar Temp|Actualizar estado|Ajustes|Estado del sistema|Detener|Listo|Guardar|Instalador de PowerCleaner|Idioma:|Carpeta de instalación:|Examinar...|Iniciar PowerCleaner|Instalar|Finalizar|Instalación completada",
            "it|Italiano|Scansione completa|Scansiona cartella|Avvio automatico|Monitoraggio|Quarantena|Pulisci Temp|Aggiorna stato|Impostazioni|Stato del sistema|Ferma|Pronto|Salva|Installazione di PowerCleaner|Lingua:|Cartella di installazione:|Sfoglia...|Avvia PowerCleaner|Installa|Fine|Installazione completata",
            "pt|Português|Verificação completa|Verificar pasta|Inicialização|Monitoramento|Quarentena|Limpar Temp|Atualizar estado|Configurações|Saúde do sistema|Parar|Pronto|Salvar|Instalador do PowerCleaner|Idioma:|Pasta de instalação:|Procurar...|Executar PowerCleaner|Instalar|Concluir|Instalação concluída",
            "pl|Polski|Pełne skanowanie|Skanuj folder|Autostart|Monitorowanie|Kwarantanna|Wyczyść Temp|Odśwież stan|Ustawienia|Stan systemu|Zatrzymaj|Gotowy|Zapisz|Instalator PowerCleaner|Język:|Folder instalacji:|Przeglądaj...|Uruchom PowerCleaner|Zainstaluj|Zakończ|Instalacja zakończona",
            "nl|Nederlands|Volledige scan|Map scannen|Opstartitems|Bewaking|Quarantaine|Temp opschonen|Status vernieuwen|Instellingen|Systeemstatus|Stoppen|Gereed|Opslaan|PowerCleaner-installatie|Taal:|Installatiemap:|Bladeren...|PowerCleaner starten|Installeren|Voltooien|Installatie voltooid",
            "cs|Čeština|Úplná kontrola|Zkontrolovat složku|Po spuštění|Sledování|Karanténa|Vyčistit Temp|Obnovit stav|Nastavení|Stav systému|Zastavit|Připraveno|Uložit|Instalace PowerCleaner|Jazyk:|Instalační složka:|Procházet...|Spustit PowerCleaner|Instalovat|Dokončit|Instalace dokončena",
            "sv|Svenska|Fullständig genomsökning|Sök i mapp|Autostart|Övervakning|Karantän|Rensa Temp|Uppdatera status|Inställningar|Systemhälsa|Stoppa|Redo|Spara|PowerCleaner-installation|Språk:|Installationsmapp:|Bläddra...|Starta PowerCleaner|Installera|Slutför|Installationen är klar",
            "ro|Română|Scanare completă|Scanează dosar|Pornire automată|Monitorizare|Carantină|Curăță Temp|Actualizează starea|Setări|Starea sistemului|Oprește|Gata|Salvează|Instalare PowerCleaner|Limbă:|Dosar de instalare:|Răsfoire...|Pornește PowerCleaner|Instalează|Finalizare|Instalare finalizată",
            "tr|Türkçe|Tam tarama|Klasör tara|Başlangıç|İzleme|Karantina|Temp temizle|Durumu yenile|Ayarlar|Sistem durumu|Durdur|Hazır|Kaydet|PowerCleaner Kurulumu|Dil:|Kurulum klasörü:|Gözat...|PowerCleaner’ı çalıştır|Kur|Bitir|Kurulum tamamlandı",
            "zh|中文|全盘扫描|扫描文件夹|启动项|实时监控|隔离区|清理临时文件|刷新状态|设置|系统状况|停止|就绪|保存|PowerCleaner 安装程序|语言：|安装文件夹：|浏览...|运行 PowerCleaner|安装|完成|安装完成",
            "ja|日本語|フルスキャン|フォルダーをスキャン|自動起動|監視|隔離|Temp を削除|状態を更新|設定|システムの状態|停止|準備完了|保存|PowerCleaner セットアップ|言語:|インストール先:|参照...|PowerCleaner を起動|インストール|完了|インストールが完了しました",
            "ko|한국어|전체 검사|폴더 검사|시작 프로그램|실시간 감시|격리|Temp 정리|상태 새로고침|설정|시스템 상태|중지|준비됨|저장|PowerCleaner 설치|언어:|설치 폴더:|찾아보기...|PowerCleaner 실행|설치|마침|설치 완료"
        };

        public static string[] Names()
        {
            string[] names = new string[rows.Length + 2];
            names[0] = "Русский";
            names[1] = "English";
            for (int i = 0; i < rows.Length; i++) names[i + 2] = rows[i].Split('|')[1];
            return names;
        }

        public static int Detect()
        {
            string code = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            if (code == "ru") return 0;
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i].StartsWith(code + "|")) return i + 2;
            }
            return 1;
        }

        public static string Get(int lang, string ru, string en)
        {
            if (lang == 0) return ru;
            int k = Array.IndexOf(keys, en);
            if (lang < 2 || lang >= rows.Length + 2 || k < 0) return en;
            return rows[lang - 2].Split('|')[k + 2];
        }
    }

    class SetupForm : Form
    {
        readonly Color accent = Color.FromArgb(46, 204, 113);
        Label title, hint, langLabel, status;
        ComboBox language;
        TextBox pathBox;
        Button browse, action;
        CheckBox launch;
        ProgressBar progress;
        bool done, busy;
        int lang;
        string installDir;

        public SetupForm()
        {
            ClientSize = new Size(500, 270);
            BackColor = Color.Black;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            title = MakeLabel(20, 12, 460, 35);
            title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            title.ForeColor = accent;

            langLabel = MakeLabel(22, 58, 130, 22);
            language = new ComboBox();
            language.DropDownStyle = ComboBoxStyle.DropDownList;
            language.Items.AddRange(Tr.Names());
            language.SetBounds(160, 55, 160, 25);

            hint = MakeLabel(22, 92, 300, 20);

            pathBox = new TextBox();
            pathBox.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "PowerCleaner");
            pathBox.BackColor = Color.FromArgb(25, 25, 25);
            pathBox.ForeColor = Color.White;
            pathBox.BorderStyle = BorderStyle.FixedSingle;
            pathBox.SetBounds(22, 114, 350, 25);

            browse = MakeButton(382, 112, 96, 28);
            browse.Click += OnBrowse;

            status = MakeLabel(22, 148, 456, 25);
            status.ForeColor = accent;

            launch = new CheckBox();
            launch.Checked = true;
            launch.Visible = false;
            launch.SetBounds(22, 174, 300, 25);

            progress = new ProgressBar();
            progress.SetBounds(22, 176, 456, 16);
            progress.Visible = false;
            Controls.Add(progress);

            FormClosing += delegate(object s, FormClosingEventArgs e) { if (busy) e.Cancel = true; };

            action = MakeButton(185, 208, 130, 36);
            action.Click += OnAction;

            Label sign = MakeLabel(360, 248, 132, 18);
            sign.Text = "сделано X-TRERA";
            sign.ForeColor = Color.Gray;
            sign.Font = new Font("Segoe UI", 7.5F);
            sign.TextAlign = ContentAlignment.BottomRight;

            Controls.AddRange(new Control[] { language, pathBox, launch });

            language.SelectedIndexChanged += delegate(object s, EventArgs e) { ApplyLanguage(); };
            language.SelectedIndex = Tr.Detect();

            Opacity = 0;
            System.Windows.Forms.Timer fade = new System.Windows.Forms.Timer();
            fade.Interval = 15;
            fade.Tick += delegate(object s, EventArgs e)
            {
                Opacity = Math.Min(1.0, Opacity + 0.05);
                if (Opacity >= 1.0) fade.Dispose();
            };
            Shown += delegate(object s, EventArgs e) { fade.Start(); };
        }

        string T(string ru, string en)
        {
            return Tr.Get(lang, ru, en);
        }

        void ApplyLanguage()
        {
            lang = language.SelectedIndex;
            Text = T("Установщик PowerCleaner", "PowerCleaner Setup");
            title.Text = Text;
            Text += " 0.5.0-beta-20261231-NYUP";
            langLabel.Text = T("Язык:", "Language:");
            hint.Text = T("Папка установки:", "Install folder:");
            browse.Text = T("Обзор...", "Browse...");
            launch.Text = T("Запустить PowerCleaner", "Run PowerCleaner");
            action.Text = done ? T("Готово", "Finish") : T("Установить", "Install");
            status.Text = done ? T("Установка завершена", "Installation complete") : "";
        }

        Label MakeLabel(int x, int y, int w, int h)
        {
            Label l = new Label();
            l.SetBounds(x, y, w, h);
            Controls.Add(l);
            return l;
        }

        Button MakeButton(int x, int y, int w, int h)
        {
            Button b = new Button();
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = accent;
            b.ForeColor = Color.Black;
            b.SetBounds(x, y, w, h);
            Controls.Add(b);
            return b;
        }

        void OnBrowse(object sender, EventArgs e)
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                if (d.ShowDialog(this) != DialogResult.OK) return;
                string p = d.SelectedPath;
                if (!string.Equals(Path.GetFileName(p), "PowerCleaner", StringComparison.OrdinalIgnoreCase))
                    p = Path.Combine(p, "PowerCleaner");
                pathBox.Text = p;
            }
        }

        void OnAction(object sender, EventArgs e)
        {
            if (done)
            {
                if (launch.Checked)
                {
                    try
                    {
                        ProcessStartInfo psi = new ProcessStartInfo(Path.Combine(installDir, "PowerCleaner.exe"));
                        psi.WorkingDirectory = installDir;
                        Process.Start(psi);
                    }
                    catch (Exception ex)
                    {
                        status.Text = T("Не удалось запустить: ", "Could not start: ") + ex.Message;
                        launch.Checked = false;
                        return;
                    }
                }
                Close();
                return;
            }

            string input = pathBox.Text.Trim().Trim('"');
            busy = true;
            SetInputs(false);
            status.ForeColor = accent;
            progress.Value = 0;
            progress.Visible = true;

            Thread worker = new Thread(delegate()
            {
                try
                {
                    Install(input);
                    BeginInvoke((MethodInvoker)delegate
                    {
                        busy = false;
                        done = true;
                        progress.Visible = false;
                        launch.Visible = true;
                        action.Enabled = true;
                        ApplyLanguage();
                    });
                }
                catch (Exception ex)
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        busy = false;
                        SetInputs(true);
                        progress.Visible = false;
                        status.ForeColor = Color.OrangeRed;
                        status.Text = T("Ошибка: ", "Error: ") + ex.Message;
                    });
                }
            });
            worker.SetApartmentState(ApartmentState.STA);
            worker.Start();
        }

        void SetInputs(bool enabled)
        {
            action.Enabled = enabled;
            browse.Enabled = enabled;
            pathBox.Enabled = enabled;
            language.Enabled = enabled;
        }

        void Step(int percent, string ru, string en)
        {
            string text = T(ru, en) + " (" + percent + "%)";
            BeginInvoke((MethodInvoker)delegate
            {
                progress.Value = percent;
                status.Text = text;
            });
        }

        void Install(string input)
        {
            if (!Path.IsPathRooted(input) || input.Length < 3)
                throw new ArgumentException(T("укажите полный путь.", "enter a full path."));
            string full = Path.GetFullPath(input);
            string dir = full.TrimEnd('\\');
            if (dir.Length <= Path.GetPathRoot(full).TrimEnd('\\').Length)
                dir = dir + "\\PowerCleaner";

            Step(5, "Подготовка", "Preparing");
            foreach (Process p in Process.GetProcessesByName("PowerCleaner"))
            {
                p.Kill();
                p.WaitForExit(5000);
            }

            Directory.CreateDirectory(dir);
            Step(20, "Распаковка PowerCleaner.exe", "Extracting PowerCleaner.exe");
            Extract("PowerCleaner.exe", dir);
            Step(45, "Распаковка иконки", "Extracting icon");
            Extract("powercleaner.ico", dir);
            Step(55, "Распаковка Uninstall.exe", "Extracting Uninstall.exe");
            Extract("Uninstall.exe", dir);
            Step(70, "Создание файлов данных", "Creating data files");
            Directory.CreateDirectory(Path.Combine(dir, "Quarantine"));
            CreateList(Path.Combine(dir, "hashes.txt"),
                T("# SHA-256 угроз, по одному в строке", "# Threat SHA-256 hashes, one per line"));
            CreateList(Path.Combine(dir, "whitelist.txt"),
                T("# SHA-256 или префиксы путей, по одному в строке", "# SHA-256 hashes or path prefixes, one per line"));

            Step(80, "Создание ярлыков", "Creating shortcuts");
            string exe = Path.Combine(dir, "PowerCleaner.exe");
            string uninstall = Path.Combine(dir, "Uninstall.exe");
            string icon = Path.Combine(dir, "powercleaner.ico");
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
            string menu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms), "PowerCleaner");
            Directory.CreateDirectory(menu);
            // убираем ярлык, оставшийся от установки на другом языке
            File.Delete(Path.Combine(menu, "Удаление PowerCleaner.lnk"));
            File.Delete(Path.Combine(menu, "Uninstall PowerCleaner.lnk"));
            Shortcut(Path.Combine(desktop, "PowerCleaner.lnk"), exe, dir, icon);
            Shortcut(Path.Combine(menu, "PowerCleaner.lnk"), exe, dir, icon);
            Shortcut(Path.Combine(menu, T("Удаление PowerCleaner.lnk", "Uninstall PowerCleaner.lnk")), uninstall, dir, uninstall);

            Step(92, "Регистрация программы", "Registering the program");
            using (RegistryKey root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
            using (RegistryKey k = root.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\PowerCleaner"))
            {
                k.SetValue("DisplayName", "PowerCleaner");
                k.SetValue("DisplayVersion", "0.5.0-beta-20261231-NYUP");
                k.SetValue("Publisher", "X-TRERA");
                k.SetValue("InstallLocation", dir);
                k.SetValue("DisplayIcon", icon);
                k.SetValue("UninstallString", "\"" + uninstall + "\"");
                k.SetValue("NoModify", 1, RegistryValueKind.DWord);
                k.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
            Step(100, "Завершение", "Finishing");
            installDir = dir;
        }

        static void Extract(string name, string dir)
        {
            using (Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
            {
                if (input == null) throw new InvalidOperationException("resource not found: " + name);
                using (FileStream output = File.Create(Path.Combine(dir, name)))
                {
                    input.CopyTo(output);
                }
            }
        }

        static void CreateList(string path, string comment)
        {
            if (!File.Exists(path))
                File.WriteAllText(path, comment + Environment.NewLine, Encoding.UTF8);
        }

        static void Shortcut(string lnk, string target, string dir, string icon)
        {
            // Создаём под латинским именем и переименовываем: WScript.Shell плохо работает с кириллицей.
            string temp = Path.Combine(Path.GetDirectoryName(lnk), "pc_tmp.lnk");
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            object shell = Activator.CreateInstance(t);
            object link = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { temp });
            Type lt = link.GetType();
            lt.InvokeMember("TargetPath", BindingFlags.SetProperty, null, link, new object[] { target });
            lt.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, link, new object[] { dir });
            lt.InvokeMember("IconLocation", BindingFlags.SetProperty, null, link, new object[] { icon + ",0" });
            lt.InvokeMember("Save", BindingFlags.InvokeMethod, null, link, null);
            File.Delete(lnk);
            File.Move(temp, lnk);
        }
    }
}
