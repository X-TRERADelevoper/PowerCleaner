using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("PowerCleaner")]
[assembly: System.Reflection.AssemblyProduct("PowerCleaner")]
[assembly: System.Reflection.AssemblyCompany("X-TRERA")]
[assembly: System.Reflection.AssemblyVersion("0.5.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("0.5.0.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("0.5.0-beta-20261231-NYUP")]

namespace PowerCleanerApp
{
    class Result
    {
        public string Path;
        public string Hash;
        public int Score;
        public List<string> Reasons = new List<string>();
    }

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
                    return;
                }
                catch (Win32Exception) { }
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            do
            {
                MainForm.Reopen = false;
                Application.Run(new MainForm());
            }
            while (MainForm.Reopen);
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

    static class L
    {
        public static string T(string ru, string en)
        {
            return Tr.Get(Settings.Lang, ru, en);
        }
    }

    static class Settings
    {
        public static bool Light = false;
        public static int Lang = Tr.Detect();
        public static int Threshold = 50;
        public static int MaxPeMb = 20;
        public static bool Entropy = true;
        public static bool Signature = true;
        public static bool Sound = true;
        public static bool Processes = true;
        public static bool SkipWindows = false;

        static string FileName
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.ini"); }
        }

        public static void Load()
        {
            try
            {
                if (!File.Exists(FileName)) return;
                foreach (string line in File.ReadAllLines(FileName))
                {
                    string[] kv = line.Split('=');
                    int v;
                    if (kv.Length != 2 || !int.TryParse(kv[1], out v)) continue;
                    if (kv[0] == "Light") Light = v == 1;
                    if (kv[0] == "Lang") Lang = Math.Max(0, Math.Min(21, v));
                    if (kv[0] == "Threshold") Threshold = Math.Max(30, Math.Min(100, v));
                    if (kv[0] == "MaxPeMb") MaxPeMb = Math.Max(1, Math.Min(100, v));
                    if (kv[0] == "Entropy") Entropy = v == 1;
                    if (kv[0] == "Signature") Signature = v == 1;
                    if (kv[0] == "Sound") Sound = v == 1;
                    if (kv[0] == "Processes") Processes = v == 1;
                    if (kv[0] == "SkipWindows") SkipWindows = v == 1;
                }
            }
            catch (Exception ex) { Engine.Log(L.T("Настройки: ", "Settings: ") + ex.Message); }
        }

        public static void Save()
        {
            File.WriteAllLines(FileName, new string[] {
                "Light=" + (Light ? 1 : 0), "Lang=" + Lang, "Threshold=" + Threshold, "MaxPeMb=" + MaxPeMb,
                "Entropy=" + (Entropy ? 1 : 0), "Signature=" + (Signature ? 1 : 0), "Sound=" + (Sound ? 1 : 0),
                "Processes=" + (Processes ? 1 : 0), "SkipWindows=" + (SkipWindows ? 1 : 0) });
        }
    }

    static class Engine
    {
        const long MaxScript = 2L * 1024 * 1024;
        const string EicarHash = "275a021bbfb6489e54d471899f7db9d1663fc695ec2fe2a2c4538aabf651fd0f";
        public static readonly string BaseDir = AppDomain.CurrentDomain.BaseDirectory;
        public static readonly string QuarantineDir = Path.Combine(BaseDir, "Quarantine");
        static readonly object logLock = new object();

        static HashSet<string> badHashes;
        static HashSet<string> whiteHashes;
        static List<string> whitePaths;

        public static void Log(string text)
        {
            try
            {
                lock (logLock)
                {
                    File.AppendAllText(Path.Combine(BaseDir, "powercleaner.log"),
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + text + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch (Exception) { }
        }

        public static void LoadLists()
        {
            badHashes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            whiteHashes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            whitePaths = new List<string>();
            badHashes.Add(EicarHash);
            foreach (string line in ReadList("hashes.txt"))
            {
                if (IsHash(line)) badHashes.Add(line);
            }
            foreach (string line in ReadList("whitelist.txt"))
            {
                if (IsHash(line)) whiteHashes.Add(line);
                else whitePaths.Add(Environment.ExpandEnvironmentVariables(line.Trim('"')));
            }
        }

        static List<string> ReadList(string name)
        {
            List<string> list = new List<string>();
            string path = Path.Combine(BaseDir, name);
            if (!File.Exists(path)) return list;
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.Trim();
                if (line.Length > 0 && !line.StartsWith("#")) list.Add(line);
            }
            return list;
        }

        static bool IsHash(string s)
        {
            return Regex.IsMatch(s, "^[0-9a-fA-F]{64}$");
        }

        public static bool IsUnder(string path, string prefix)
        {
            if (string.Equals(path, prefix, StringComparison.OrdinalIgnoreCase)) return true;
            return path.StartsWith(prefix.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase);
        }

        static bool IsOwnFile(string path)
        {
            if (IsUnder(path, QuarantineDir)) return true;
            string[] own = new string[] { "PowerCleaner.exe", "Uninstall.exe", "powercleaner.log", "hashes.txt", "whitelist.txt", "settings.ini" };
            foreach (string name in own)
            {
                if (string.Equals(path, Path.Combine(BaseDir, name), StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        static FileStream OpenShared(string path)
        {
            return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        }

        // Возвращает null для файлов из белого списка и файлов самой программы.
        public static Result Analyze(string path)
        {
            if (IsOwnFile(path)) return null;
            foreach (string w in whitePaths)
            {
                if (IsUnder(path, w)) return null;
            }
            FileInfo info = new FileInfo(path);
            Result r = new Result();
            r.Path = path;
            using (FileStream fs = OpenShared(path))
            using (SHA256 sha = SHA256.Create())
            {
                r.Hash = BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "").ToLowerInvariant();
            }
            if (whiteHashes.Contains(r.Hash)) return null;
            if (badHashes.Contains(r.Hash)) Add(r, 100, L.T("хэш в базе угроз", "known threat hash"));
            if (HasDoubleExtension(info.Name)) Add(r, 55, L.T("двойное расширение", "double extension"));

            string ext = info.Extension.ToLowerInvariant();
            bool peExt = ext == ".exe" || ext == ".dll" || ext == ".scr" || ext == ".sys" || ext == ".cpl";
            if (info.Length <= Settings.MaxPeMb * 1048576L && (peExt || HasMzHeader(path))) AnalyzePe(r);

            bool script = ext == ".bat" || ext == ".cmd" || ext == ".ps1" || ext == ".vbs" || ext == ".js" || ext == ".hta";
            if (script && info.Length <= MaxScript) AnalyzeText(r, File.ReadAllText(path));
            return r;
        }

        static void Add(Result r, int score, string reason)
        {
            r.Score += score;
            r.Reasons.Add(reason);
        }

        static bool HasDoubleExtension(string name)
        {
            string last = Path.GetExtension(name).ToLowerInvariant();
            string prev = Path.GetExtension(Path.GetFileNameWithoutExtension(name).TrimEnd()).ToLowerInvariant();
            string[] run = new string[] { ".exe", ".scr", ".com", ".pif", ".bat", ".cmd", ".vbs", ".js", ".hta", ".ps1", ".lnk", ".cpl" };
            string[] doc = new string[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt", ".mp3", ".mp4", ".avi", ".zip", ".rar" };
            return Array.IndexOf(run, last) >= 0 && Array.IndexOf(doc, prev) >= 0;
        }

        static bool HasMzHeader(string path)
        {
            using (FileStream fs = OpenShared(path))
            {
                return fs.ReadByte() == 'M' && fs.ReadByte() == 'Z';
            }
        }

        static void AnalyzePe(Result r)
        {
            byte[] data = File.ReadAllBytes(r.Path);
            if (data.Length == 0) return;

            long[] count = new long[256];
            foreach (byte b in data) count[b]++;
            double entropy = 0;
            foreach (long c in count)
            {
                if (c == 0) continue;
                double p = (double)c / data.Length;
                entropy -= p * Math.Log(p, 2);
            }
            if (Settings.Entropy && entropy >= 7.2) Add(r, 35, L.T("энтропия ", "entropy ") + entropy.ToString("F2"));

            string text = Encoding.ASCII.GetString(data);
            string[] apis = new string[] { "VirtualAllocEx", "WriteProcessMemory", "CreateRemoteThread",
                "NtUnmapViewOfSection", "QueueUserAPC", "SetWindowsHookEx", "IsDebuggerPresent" };
            List<string> found = new List<string>();
            foreach (string api in apis)
            {
                if (text.IndexOf(api, StringComparison.Ordinal) >= 0) found.Add(api);
            }
            if (found.Count >= 3) Add(r, 20, "WinAPI: " + string.Join(", ", found.ToArray()));

            if (!Settings.Signature) return;
            try
            {
                X509Certificate.CreateFromSignedFile(r.Path);
                Add(r, -25, L.T("есть подпись (не проверяется)", "has a signature (not verified)"));
            }
            catch (CryptographicException) { }
        }

        public static void AnalyzeText(Result r, string source)
        {
            string text = Regex.Replace(source.ToLowerInvariant(), "[ \t]+", " ");
            string[] strong = new string[] { "powershell -enc", "-encodedcommand", "vssadmin delete shadows", "wbadmin delete catalog" };
            string[] weak = new string[] { "frombase64string", "bcdedit /set", "downloadstring", "wscript.shell" };
            foreach (string t in strong)
            {
                if (text.Contains(t)) Add(r, 50, L.T("токен: ", "token: ") + t);
            }
            foreach (string t in weak)
            {
                if (text.Contains(t)) Add(r, 25, L.T("токен: ", "token: ") + t);
            }
        }

        static void XorCopy(string from, string to)
        {
            using (FileStream input = new FileStream(from, FileMode.Open, FileAccess.Read))
            using (FileStream output = new FileStream(to, FileMode.CreateNew, FileAccess.Write))
            {
                byte[] buffer = new byte[81920];
                int n;
                while ((n = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    for (int i = 0; i < n; i++) buffer[i] ^= 0x5A;
                    output.Write(buffer, 0, n);
                }
            }
        }

        public static void Quarantine(Result r)
        {
            Directory.CreateDirectory(QuarantineDir);
            string id = Guid.NewGuid().ToString("N");
            string data = Path.Combine(QuarantineDir, id + ".quarantine");
            string meta = Path.Combine(QuarantineDir, id + ".meta");
            try
            {
                XorCopy(r.Path, data);
                File.WriteAllLines(meta, new string[] { r.Path, r.Hash, DateTime.Now.ToString("s") }, Encoding.UTF8);
                File.SetAttributes(r.Path, FileAttributes.Normal);
                File.Delete(r.Path);
            }
            catch (Exception)
            {
                if (File.Exists(r.Path))
                {
                    File.Delete(data);
                    File.Delete(meta);
                }
                throw;
            }
            Log(L.T("Карантин: ", "Quarantined: ") + r.Path);
        }

        public static void Restore(string meta)
        {
            string[] info = File.ReadAllLines(meta);
            string data = Path.ChangeExtension(meta, ".quarantine");
            if (info.Length == 0 || !File.Exists(data)) throw new IOException(L.T("Данные карантина повреждены.", "Quarantine data is damaged."));
            if (File.Exists(info[0])) throw new IOException(L.T("По этому пути уже есть файл.", "A file already exists at this path."));
            Directory.CreateDirectory(Path.GetDirectoryName(info[0]));
            XorCopy(data, info[0]);
            File.Delete(data);
            File.Delete(meta);
            Log(L.T("Восстановлен: ", "Restored: ") + info[0]);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    class MemoryStatus
    {
        public uint Length = 64;
        public uint Load;
        public ulong TotalPhys, AvailPhys, TotalPage, AvailPage, TotalVirtual, AvailVirtual, AvailExtended;
    }

    static class Shapes
    {
        public static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void Fill(Graphics g, Rectangle r, int radius, Color color)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Round(r, radius))
            using (Brush b = new SolidBrush(color)) g.FillPath(b, path);
        }

        public static Color Mix(Color c, Color other, float amount)
        {
            return Color.FromArgb(c.A, (int)(c.R + (other.R - c.R) * amount),
                (int)(c.G + (other.G - c.G) * amount), (int)(c.B + (other.B - c.B) * amount));
        }

        // Объёмная плашка: тень, боковая грань, лицевая сторона с градиентом и бликом.
        public static void Raised(Graphics g, Rectangle face, int radius, Color color, int depth)
        {
            for (int i = 3; i >= 1; i--)
            {
                Rectangle shadow = new Rectangle(face.X + 1, face.Y + depth + i, face.Width - 1, face.Height);
                Fill(g, shadow, radius, Color.FromArgb(22, 0, 0, 0));
            }
            Rectangle side = new Rectangle(face.X, face.Y + depth, face.Width, face.Height);
            Fill(g, side, radius, Mix(color, Color.Black, 0.35F));
            using (GraphicsPath path = Round(face, radius))
            using (LinearGradientBrush brush = new LinearGradientBrush(face, Mix(color, Color.White, 0.18F), color, 90F))
            using (Pen shine = new Pen(Color.FromArgb(55, 255, 255, 255)))
            {
                g.FillPath(brush, path);
                g.DrawPath(shine, path);
            }
        }
    }

    // Кнопка-пилюля: при нажатии форма становится более квадратной, как в Material 3 Expressive.
    class PillButton : Button
    {
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        bool hover, down;
        float glow, press;

        public PillButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            timer.Interval = 15;
            timer.Tick += delegate(object s, EventArgs e)
            {
                float glowTarget = hover ? 1F : 0F;
                float pressTarget = down ? 1F : 0F;
                glow += (glowTarget - glow) * 0.18F;
                press += (pressTarget - press) * 0.3F;
                if (Math.Abs(glowTarget - glow) < 0.01F && Math.Abs(pressTarget - press) < 0.01F)
                {
                    glow = glowTarget;
                    press = pressTarget;
                    timer.Stop();
                }
                Invalidate();
            };
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; timer.Start(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; timer.Start(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; timer.Start(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; timer.Start(); base.OnMouseUp(e); }

        protected override void OnEnabledChanged(EventArgs e)
        {
            hover = false;
            down = false;
            timer.Start();
            base.OnEnabledChanged(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent.BackColor);
            Color fill = BackColor;
            Color text = ForeColor;
            Color light = fill.GetBrightness() > 0.5F ? Color.Black : Color.White;
            fill = Shapes.Mix(fill, light, glow * (light == Color.Black ? 0.07F : 0.14F));
            if (!Enabled)
            {
                fill = Settings.Light ? Color.FromArgb(203, 211, 205) : Color.FromArgb(48, 57, 51);
                text = Settings.Light ? Color.FromArgb(62, 70, 65) : Color.FromArgb(178, 188, 180);
            }
            int lift = Enabled ? (int)Math.Round(4 + glow - 3 * press) : 1;
            lift = Math.Max(1, Math.Min(5, lift));
            Rectangle r = new Rectangle(1, 5 - lift, Width - 3, Height - 10);
            int radius = (int)(r.Height / 2F - (r.Height / 2F - 9) * press);
            Shapes.Raised(e.Graphics, r, radius, fill, lift);
            TextFormatFlags align = TextAlign == ContentAlignment.MiddleLeft ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
            Rectangle area = r;
            if (align == TextFormatFlags.Left)
                area = new Rectangle(18 + (int)Math.Round(5 * glow), r.Y, Width - 36, r.Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, area, text, align | TextFormatFlags.VerticalCenter);
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(r, -10, -6));
        }
    }

    class PathLabel : Label
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            Match m = Regex.Match(Text, @"[A-Za-z]:\\.*$");
            TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            string head = m.Success ? Text.Substring(0, m.Index) : Text;
            TextRenderer.DrawText(e.Graphics, head, Font, ClientRectangle, ForeColor, flags | TextFormatFlags.EndEllipsis);
            if (!m.Success) return;
            int used = TextRenderer.MeasureText(e.Graphics, head, Font, ClientSize, flags).Width;
            Rectangle rest = new Rectangle(used, 0, Math.Max(0, Width - used), Height);
            TextRenderer.DrawText(e.Graphics, m.Value, Font, rest, ForeColor, flags | TextFormatFlags.PathEllipsis);
        }
    }

    class CardLabel : Label
    {
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        float rise;

        public CardLabel()
        {
            DoubleBuffered = true;
            timer.Interval = 15;
            timer.Tick += delegate(object s, EventArgs e)
            {
                rise *= 0.82F;
                if (rise < 0.5F)
                {
                    rise = 0;
                    timer.Stop();
                }
                Invalidate();
            };
        }

        protected override void OnTextChanged(EventArgs e)
        {
            rise = 14;
            timer.Start();
            base.OnTextChanged(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent.BackColor);
            Shapes.Raised(e.Graphics, new Rectangle(1, 0, Width - 3, Height - 10), 24, BackColor, 6);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(18, 12 + (int)rise, Width - 30, Height - 18), ForeColor,
                TextFormatFlags.WordBreak | TextFormatFlags.Left);
        }
    }

    class WavyBar : Control
    {
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        int phase;

        public WavyBar()
        {
            DoubleBuffered = true;
            timer.Interval = 30;
            timer.Tick += delegate(object s, EventArgs e) { phase = (phase + 2) % 32; Invalidate(); };
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            timer.Enabled = Visible;
            base.OnVisibleChanged(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            List<PointF> points = new List<PointF>();
            for (int x = 3; x < Width - 3; x += 2)
                points.Add(new PointF(x, Height / 2F + 3F * (float)Math.Sin((x - phase) * Math.PI / 16)));
            if (points.Count < 2) return;
            using (Pen pen = new Pen(Color.FromArgb(46, 204, 113), 4))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                e.Graphics.DrawLines(pen, points.ToArray());
            }
        }
    }

    class DarkList : ListView
    {
        public DarkList() { DoubleBuffered = true; }
    }

    class Ring : Control
    {
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        int score = -1;
        float shownScore;
        double angle;
        public Color Track = Color.FromArgb(45, 45, 45);

        public Ring()
        {
            DoubleBuffered = true;
            timer.Interval = 30;
            timer.Tick += delegate(object s, EventArgs e)
            {
                // пока идёт подсчёт, фигура крутится быстрее
                angle += score < 0 ? 0.04 : 0.004;
                if (score >= 0) shownScore += (score - shownScore) * 0.09F;
                Invalidate();
            };
            timer.Start();
        }

        public int Score
        {
            get { return score; }
            set { score = value; Invalidate(); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color c = score < 0 ? Track : score >= 80 ? Color.FromArgb(46, 204, 113) : score >= 50 ? Color.Gold : Color.OrangeRed;
            PointF[] points = new PointF[180];
            float radius = Math.Min(Width, Height) / 2F - 5;
            for (int i = 0; i < points.Length; i++)
            {
                double a = i * 2 * Math.PI / points.Length;
                double r = radius * (0.93 + 0.07 * Math.Cos(12 * (a - angle)));
                points[i] = new PointF((float)(Width / 2F + r * Math.Cos(a)), (float)(Height / 2F + r * Math.Sin(a)));
            }
            Matrix move = new Matrix();
            move.Translate(0, -3);
            move.TransformPoints(points);
            using (GraphicsPath face = new GraphicsPath())
            {
                face.AddPolygon(points);
                using (GraphicsPath side = (GraphicsPath)face.Clone())
                {
                    Matrix down = new Matrix();
                    down.Translate(0, 6);
                    side.Transform(down);
                    using (Brush dark = new SolidBrush(Shapes.Mix(c, Color.Black, 0.4F))) e.Graphics.FillPath(dark, side);
                }
                using (LinearGradientBrush brush = new LinearGradientBrush(ClientRectangle, Shapes.Mix(c, Color.White, 0.35F), c, 90F))
                    e.Graphics.FillPath(brush, face);
            }
            using (Font f = new Font("Segoe UI", 26F, FontStyle.Bold))
            {
                TextRenderer.DrawText(e.Graphics, score < 0 ? "..." : ((int)Math.Round(shownScore)).ToString(), f, ClientRectangle,
                    score < 0 ? ForeColor : Color.Black, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }

    // Заставка: фигура раскручивается и вырастает, потом экран уезжает вверх.
    class Splash : Control
    {
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        int frame;
        public MethodInvoker Finished;

        public Splash()
        {
            DoubleBuffered = true;
            timer.Interval = 16;
            timer.Tick += delegate(object s, EventArgs e)
            {
                frame++;
                if (frame > 70) Top -= Math.Max(8, (frame - 70) * 6);
                if (Bottom <= 0)
                {
                    timer.Stop();
                    if (Finished != null) Finished();
                    Dispose();
                    return;
                }
                Invalidate();
            };
            timer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float t = Math.Min(1F, frame / 45F);
            float grow = 1F - (1F - t) * (1F - t) * (1F - t);
            PointF[] points = new PointF[180];
            for (int i = 0; i < points.Length; i++)
            {
                double a = i * 2 * Math.PI / points.Length;
                double r = 80 * grow * (0.9 + 0.1 * Math.Cos(9 * (a - frame * 0.05))) + 1;
                points[i] = new PointF((float)(Width / 2 + r * Math.Cos(a)), (float)(Height / 2 - 40 + r * Math.Sin(a)));
            }
            using (Brush b = new SolidBrush(Color.FromArgb(46, 204, 113))) e.Graphics.FillPolygon(b, points);
            using (Font f = new Font("Segoe UI", 26F, FontStyle.Bold))
            {
                Rectangle area = new Rectangle(0, Height / 2 + 60 + (int)(30 * (1 - grow)), Width, 60);
                TextRenderer.DrawText(e.Graphics, "PowerCleaner", f, area,
                    Shapes.Mix(BackColor, ForeColor, grow), TextFormatFlags.HorizontalCenter);
            }
        }
    }

    static class Holiday
    {
        public static readonly DateTime NewYear = new DateTime(2027, 1, 1);
        public static bool Celebrated;

        public static bool Season
        {
            get { return DateTime.Now >= new DateTime(2026, 12, 1) && DateTime.Now < new DateTime(2027, 1, 15); }
        }
    }

    abstract class Animated : Control
    {
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        protected int Frame;

        protected Animated(int interval)
        {
            DoubleBuffered = true;
            timer.Interval = interval;
            timer.Tick += delegate(object s, EventArgs e) { Frame++; Step(); Invalidate(); };
            timer.Start();
        }

        protected virtual void Step() { }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }

        protected void Snow(Graphics g, int count)
        {
            Color color = Settings.Light ? Color.FromArgb(120, 170, 220) : Color.White;
            using (Brush b = new SolidBrush(Color.FromArgb(170, color)))
            {
                for (int i = 0; i < count; i++)
                {
                    int size = 2 + i % 3;
                    float x = (i * 97 % Math.Max(1, Width)) + 6F * (float)Math.Sin((Frame + i * 11) / 18.0);
                    float y = (i * 53 + Frame * (1 + i % 3) / 2F) % Math.Max(1, Height);
                    g.FillEllipse(b, x, y, size, size);
                }
            }
        }

        protected void Light(Graphics g, float x, float y, int index)
        {
            Color[] colors = new Color[] { Color.OrangeRed, Color.Gold, Color.DeepSkyBlue, Color.Violet };
            Color c = colors[index % colors.Length];
            bool on = (Frame / 8 + index) % 3 != 0;
            using (Brush glow = new SolidBrush(Color.FromArgb(on ? 70 : 0, c))) g.FillEllipse(glow, x - 6, y - 6, 12, 12);
            using (Brush b = new SolidBrush(on ? c : Color.FromArgb(90, c))) g.FillEllipse(b, x - 3, y - 3, 7, 7);
        }
    }

    // Гирлянда, снег и таймер до Нового года.
    class CountdownBar : Animated
    {
        public CountdownBar() : base(50) { Cursor = Cursors.Hand; }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Snow(e.Graphics, 25);
            for (int i = 0; i * 34 < Width; i++) Light(e.Graphics, i * 34 + 10, 6 + 3 * (i % 2), i);
            TimeSpan left = Holiday.NewYear - DateTime.Now;
            string text = left.Ticks > 0
                ? L.T("До Нового года: ", "New Year in: ") + left.Days + L.T(" д ", " d ") +
                  left.Hours.ToString("00") + ":" + left.Minutes.ToString("00") + ":" + left.Seconds.ToString("00")
                : L.T("С Новым 2027 годом!", "Happy New Year 2027!");
            using (Font f = new Font("Segoe UI", 12F, FontStyle.Bold))
                TextRenderer.DrawText(e.Graphics, text, f, new Rectangle(0, 14, Width, Height - 14), ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    class Tree : Animated
    {
        public Tree() : base(60) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Snow(e.Graphics, 30);
            int mid = Width / 2;
            using (Brush trunk = new SolidBrush(Color.SaddleBrown)) e.Graphics.FillRectangle(trunk, mid - 7, 108, 14, 16);
            using (Brush green = new SolidBrush(Color.FromArgb(30, 140, 80)))
            {
                for (int i = 0; i < 3; i++)
                {
                    int top = 16 + i * 26, half = 28 + i * 13;
                    e.Graphics.FillPolygon(green, new Point[] { new Point(mid, top), new Point(mid + half, top + 44), new Point(mid - half, top + 44) });
                }
            }
            for (int i = 0; i < 12; i++)
            {
                int row = i / 4;
                Light(e.Graphics, mid - 26 - row * 9 + (i % 4) * (17 + row * 6), 50 + row * 27 + (i % 2) * 4, i);
            }
            Light(e.Graphics, mid, 14, 1);
        }
    }

    // Салют на весь экран. Закрывается щелчком или сам через 30 секунд.
    class Fireworks : Animated
    {
        public Fireworks() : base(30)
        {
            Click += delegate(object s, EventArgs e) { Dispose(); };
        }

        protected override void Step()
        {
            if (Frame > 1000) BeginInvoke((MethodInvoker)delegate { Dispose(); });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Color.FromArgb(6, 10, 28));
            Color[] colors = new Color[] { Color.OrangeRed, Color.Gold, Color.DeepSkyBlue, Color.Violet, Color.LimeGreen };
            for (int n = 0; n < 7; n++)
            {
                int time = (Frame + n * 17) % 70;
                int round = (Frame + n * 17) / 70;
                Random random = new Random(n * 1000 + round);
                float x = random.Next(60, Math.Max(61, Width - 60));
                float y = random.Next(50, Math.Max(51, Height - 100));
                using (Brush b = new SolidBrush(Color.FromArgb(Math.Max(0, 255 - time * 3), colors[random.Next(colors.Length)])))
                {
                    for (int i = 0; i < 48; i++)
                    {
                        double a = i * Math.PI / 24;
                        double r = (1 - Math.Exp(-time / 18.0)) * (i % 2 == 0 ? 120 : 75);
                        e.Graphics.FillEllipse(b, x + (float)(r * Math.Cos(a)), y + (float)(r * Math.Sin(a)) + time * time / 100F, 5, 5);
                    }
                }
            }
            Snow(e.Graphics, 80);
            float size = Math.Min(1F, Frame / 40F) * 36F + (float)Math.Sin(Frame / 10.0) + 2F;
            using (Font f = new Font("Segoe UI", size, FontStyle.Bold))
                TextRenderer.DrawText(e.Graphics, L.T("С Новым 2027 годом!", "Happy New Year 2027!"), f, ClientRectangle,
                    Color.Gold, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    class MainForm : Form
    {
        readonly Color accent = Color.FromArgb(46, 204, 113);
        Color back = Color.FromArgb(10, 10, 10);
        Color panel = Color.FromArgb(24, 24, 24);
        Color fore = Color.White;
        Color header = Color.FromArgb(38, 38, 38);
        Color accentText = Color.FromArgb(46, 204, 113);
        Panel side;
        readonly List<Button> menu = new List<Button>();
        readonly HashSet<string> shown = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        Button stopButton;
        ListView list;
        Label status, diskCard, ramCard, tempCard, advice;
        Ring ring;
        WavyBar progress;
        Panel content;
        volatile bool stop;
        string busyAdvice;
        public static bool Reopen;
        int lastThreats = -1;
        int scanned, skipped;

        [DllImport("kernel32.dll")]
        static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatus status);

        public MainForm()
        {
            Settings.Load();
            Text = "PowerCleaner 0.5.0-beta-20261231-NYUP";
            ClientSize = new Size(1040, 660);
            MinimumSize = new Size(1056, 600);
            BackColor = back;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);
            StartPosition = FormStartPosition.CenterScreen;
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            side = new Panel();
            side.BackColor = panel;
            side.SetBounds(0, 0, 220, 660);
            side.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(side);
            Label logo = MakeLabel(side, "PowerCleaner", 18, 20, 200, 40, 17F, accent);
            logo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);

            MakeLabel(side, "0.5.0-beta-20261231-NYUP", 20, 58, 195, 18, 8F, Color.Gray);
            Nav(side, L.T("Полная проверка", "Full scan"), 80, OnFull, true);
            Nav(side, L.T("Проверить папку", "Scan folder"), 132, OnScan, false);
            Nav(side, L.T("Автозапуск", "Autorun"), 184, OnAutorun, false);
            Nav(side, L.T("Мониторинг", "Monitoring"), 236, OnMonitor, false);
            Nav(side, L.T("Карантин", "Quarantine"), 288, OnRestore, false);
            Nav(side, L.T("Очистить Temp", "Clean Temp"), 340, OnClean, false);
            Nav(side, L.T("Обновить здоровье", "Refresh health"), 392, delegate(object s, EventArgs e) { RefreshHealth(); }, false);

            Nav(side, L.T("Настройки", "Settings"), 444, OnSettings, false);

            content = new Panel();
            content.SetBounds(220, 0, 820, 660);
            content.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(content);

            MakeLabel(content, L.T("Здоровье системы", "System health"), 20, 16, 400, 30, 14F, Color.White);
            ring = new Ring();
            ring.SetBounds(20, 54, 124, 124);
            content.Controls.Add(ring);
            diskCard = Card(160);
            ramCard = Card(375);
            tempCard = Card(590);
            advice = MakeLabel(content, L.T("Оцениваю состояние...", "Checking..."), 162, 142, 640, 62, 9F, Color.Silver);

            list = new DarkList();
            list.View = View.Details;
            list.CheckBoxes = true;
            list.FullRowSelect = true;
            list.ShowItemToolTips = true;
            list.BorderStyle = BorderStyle.None;
            list.BackColor = panel;
            list.ForeColor = Color.White;
            list.Columns.Add(L.T("Файл или объект", "File or item"), 420);
            list.Columns.Add(L.T("Баллы", "Score"), 60);
            list.Columns.Add(L.T("Причина", "Reason"), 295);
            list.OwnerDraw = true;
            list.DrawColumnHeader += delegate(object s, DrawListViewColumnHeaderEventArgs e)
            {
                using (Brush b = new SolidBrush(header)) e.Graphics.FillRectangle(b, e.Bounds);
                int pad = e.ColumnIndex == 0 ? 26 : 6;
                Rectangle area = new Rectangle(e.Bounds.X + pad, e.Bounds.Y, e.Bounds.Width - pad, e.Bounds.Height);
                TextFormatFlags align = TextFormatFlags.Left;
                if (e.ColumnIndex == 1)
                {
                    area = e.Bounds;
                    align = TextFormatFlags.HorizontalCenter;
                }
                TextRenderer.DrawText(e.Graphics, e.Header.Text, Font, area, accentText, align | TextFormatFlags.VerticalCenter);
            };
            list.DrawItem += delegate(object s, DrawListViewItemEventArgs e) { e.DrawDefault = true; };
            list.DrawSubItem += delegate(object s, DrawListViewSubItemEventArgs e) { e.DrawDefault = true; };
            list.SetBounds(20, 214, 780, 340);
            list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ImageList rows = new ImageList();
            rows.ImageSize = new Size(1, 30);
            list.SmallImageList = rows;
            list.SizeChanged += delegate(object s, EventArgs e)
            {
                using (GraphicsPath path = Shapes.Round(new Rectangle(0, 0, list.Width, list.Height), 22))
                    list.Region = new Region(path);
            };
            content.Controls.Add(list);
            list.Columns[1].TextAlign = HorizontalAlignment.Center;
            list.ClientSizeChanged += delegate(object s, EventArgs e) { FitColumns(); };
            FitColumns();
            content.Paint += delegate(object s, PaintEventArgs e)
            {
                Shapes.Raised(e.Graphics, Rectangle.Inflate(list.Bounds, 3, 3), 25, panel, 6);
            };
            content.Resize += delegate(object s, EventArgs e) { content.Invalidate(); };
            list.Width -= 1;
            list.Width += 1;

            progress = new WavyBar();
            progress.Visible = false;
            progress.SetBounds(20, 556, 780, 16);
            progress.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            content.Controls.Add(progress);

            status = new PathLabel();
            status.Text = L.T("Готов к работе", "Ready");
            status.Font = new Font("Segoe UI", 9F);
            status.ForeColor = accent;
            status.SetBounds(20, 574, 780, 22);
            content.Controls.Add(status);
            status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            Button quarantine = MakeButton(content, L.T("В карантин", "Quarantine"), 20, 604, 160, OnQuarantine);
            quarantine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            menu.Add(quarantine);
            stopButton = MakeButton(content, L.T("Стоп", "Stop"), 192, 604, 110, delegate(object s, EventArgs e) { stop = true; });
            stopButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            stopButton.Enabled = false;

            Label sign = MakeLabel(content, "сделано X-TRERA", 668, 632, 140, 20, 7.5F, Color.Gray);
            sign.TextAlign = ContentAlignment.BottomRight;
            sign.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            ApplyTheme();

            Splash splash = new Splash();
            splash.BackColor = back;
            splash.ForeColor = fore;
            splash.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
            splash.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            splash.Finished = delegate { SlideMenu(); StartHoliday(); };
            Controls.Add(splash);
            splash.BringToFront();
            Opacity = 0;
            Shown += delegate(object s, EventArgs e)
            {
                System.Windows.Forms.Timer fade = new System.Windows.Forms.Timer();
                fade.Interval = 15;
                fade.Tick += delegate(object t, EventArgs a)
                {
                    Opacity = Math.Min(1.0, Opacity + 0.08);
                    if (Opacity >= 1.0) fade.Dispose();
                };
                fade.Start();
                RefreshHealth();
            };
            FormClosing += delegate(object s, FormClosingEventArgs e) { stop = true; };
        }

        Label MakeLabel(Control parent, string text, int x, int y, int w, int h, float size, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.Font = new Font("Segoe UI", size);
            l.ForeColor = color;
            l.SetBounds(x, y, w, h);
            parent.Controls.Add(l);
            return l;
        }

        Label Card(int x)
        {
            Label l = new CardLabel();
            l.Text = "...";
            l.Font = new Font("Segoe UI", 11F);
            l.SetBounds(x, 54, 205, 80);
            content.Controls.Add(l);
            l.Tag = "card";
            l.BackColor = panel;
            return l;
        }

        Button MakeButton(Control parent, string text, int x, int y, int w, EventHandler click)
        {
            Button b = new PillButton();
            b.Text = text;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = accent;
            b.ForeColor = Color.Black;
            b.Cursor = Cursors.Hand;
            b.SetBounds(x, y, w, 36);
            b.Click += click;
            parent.Controls.Add(b);
            return b;
        }

        void Nav(Control parent, string text, int y, EventHandler click, bool main)
        {
            Button b = MakeButton(parent, text, 14, y, 192, click);
            b.Height = 42;
            if (!main)
            {
                b.BackColor = panel;
                b.ForeColor = Color.White;
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 45);
            }
            menu.Add(b);
        }

        void ApplyTheme()
        {
            bool light = Settings.Light;
            back = light ? Color.FromArgb(245, 251, 244) : Color.FromArgb(15, 21, 17);
            panel = light ? Color.FromArgb(230, 240, 231) : Color.FromArgb(27, 35, 29);
            fore = light ? Color.FromArgb(23, 29, 25) : Color.FromArgb(223, 228, 221);
            header = light ? Color.FromArgb(210, 226, 213) : Color.FromArgb(46, 58, 49);
            accentText = light ? Color.FromArgb(20, 130, 70) : accent;
            BackColor = back;
            ForeColor = fore;
            side.BackColor = panel;
            content.BackColor = back;
            list.BackColor = panel;
            list.ForeColor = fore;
            ring.ForeColor = fore;
            ring.Track = light ? Color.FromArgb(220, 224, 228) : Color.FromArgb(45, 45, 45);
            PaintTheme(side);
            PaintTheme(content);
            Invalidate(true);
        }

        void PaintTheme(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                Button b = c as Button;
                if (b != null && b.BackColor != accent)
                {
                    b.BackColor = panel;
                    b.ForeColor = fore;
                    b.FlatAppearance.MouseOverBackColor = header;
                }
                Label l = c as Label;
                if (l != null)
                {
                    bool green = l.ForeColor == accent || l.ForeColor == Color.FromArgb(20, 130, 70);
                    if (green) l.ForeColor = accentText;
                    else if (l.ForeColor != Color.Gray) l.ForeColor = fore;
                    if ((l.Tag as string) == "card") l.BackColor = panel;
                }
            }
        }

        CheckBox Option(Form box, string text, bool value, int y)
        {
            CheckBox c = new CheckBox();
            c.Text = text;
            c.Checked = value;
            c.SetBounds(20, y, 420, 26);
            box.Controls.Add(c);
            return c;
        }

        NumericUpDown Number(Form box, string text, int value, int min, int max, int y)
        {
            MakeLabel(box, text, 20, y + 3, 300, 24, 9.5F, fore);
            NumericUpDown n = new NumericUpDown();
            n.Minimum = min;
            n.Maximum = max;
            n.Value = value;
            n.BackColor = panel;
            n.ForeColor = fore;
            n.SetBounds(350, y, 80, 26);
            box.Controls.Add(n);
            return n;
        }

        void OpenList(string name)
        {
            try { Process.Start("notepad.exe", "\"" + Path.Combine(Engine.BaseDir, name) + "\""); }
            catch (Exception ex) { status.Text = L.T("Ошибка: ", "Error: ") + ex.Message; }
        }

        void OnSettings(object sender, EventArgs e)
        {
            using (Form box = new Form())
            {
                box.Text = L.T("Настройки", "Settings");
                box.ClientSize = new Size(460, 454);
                box.FormBorderStyle = FormBorderStyle.FixedDialog;
                box.MaximizeBox = false;
                box.MinimizeBox = false;
                box.StartPosition = FormStartPosition.CenterParent;
                box.BackColor = back;
                box.ForeColor = fore;
                box.Font = Font;
                box.Icon = Icon;

                MakeLabel(box, L.T("Тема:", "Theme:"), 20, 19, 120, 24, 9.5F, fore);
                ComboBox theme = new ComboBox();
                theme.DropDownStyle = ComboBoxStyle.DropDownList;
                theme.Items.AddRange(new object[] { L.T("Тёмная", "Dark"), L.T("Светлая", "Light") });
                theme.SelectedIndex = Settings.Light ? 1 : 0;
                theme.SetBounds(270, 16, 160, 26);
                box.Controls.Add(theme);

                MakeLabel(box, "Язык / Language:", 20, 53, 200, 24, 9.5F, fore);
                ComboBox language = new ComboBox();
                language.DropDownStyle = ComboBoxStyle.DropDownList;
                language.Items.AddRange(Tr.Names());
                language.SelectedIndex = Settings.Lang;
                language.SetBounds(270, 50, 160, 26);
                box.Controls.Add(language);

                NumericUpDown threshold = Number(box, L.T("Порог срабатывания (меньше = строже)", "Detection threshold (lower = stricter)"), Settings.Threshold, 30, 100, 88);
                NumericUpDown maxPe = Number(box, L.T("Анализировать программы до, МБ", "Analyze programs up to, MB"), Settings.MaxPeMb, 1, 100, 122);
                CheckBox entropy = Option(box, L.T("Проверять энтропию", "Check entropy"), Settings.Entropy, 160);
                CheckBox signature = Option(box, L.T("Снижать баллы за цифровую подпись", "Lower score for digital signature"), Settings.Signature, 188);
                CheckBox sound = Option(box, L.T("Звук при угрозе во время мониторинга", "Sound on threat while monitoring"), Settings.Sound, 216);
                CheckBox processes = Option(box, L.T("Полная проверка: запущенные процессы", "Full scan: running processes"), Settings.Processes, 244);
                CheckBox skipWindows = Option(box, L.T("Полная проверка: пропускать папку Windows", "Full scan: skip Windows folder"), Settings.SkipWindows, 272);

                Button white = MakeButton(box, L.T("Белый список", "Whitelist"), 20, 318, 200, delegate(object s, EventArgs a) { OpenList("whitelist.txt"); });
                Button bad = MakeButton(box, L.T("База хэшей", "Hash database"), 240, 318, 200, delegate(object s, EventArgs a) { OpenList("hashes.txt"); });
                Button save = MakeButton(box, L.T("Сохранить", "Save"), 148, 390, 164, delegate(object s, EventArgs a) { });
                save.DialogResult = DialogResult.OK;
                box.AcceptButton = save;

                if (box.ShowDialog(this) != DialogResult.OK) return;
                bool languageChanged = Settings.Lang != language.SelectedIndex;
                Settings.Lang = language.SelectedIndex;
                Settings.Light = theme.SelectedIndex == 1;
                Settings.Threshold = (int)threshold.Value;
                Settings.MaxPeMb = (int)maxPe.Value;
                Settings.Entropy = entropy.Checked;
                Settings.Signature = signature.Checked;
                Settings.Sound = sound.Checked;
                Settings.Processes = processes.Checked;
                Settings.SkipWindows = skipWindows.Checked;
                ApplyTheme();
                try
                {
                    Settings.Save();
                    status.Text = L.T("Настройки сохранены", "Settings saved");
                }
                catch (Exception ex) { status.Text = L.T("Не удалось сохранить настройки: ", "Could not save settings: ") + ex.Message; }
                if (languageChanged)
                {
                    Reopen = true;
                    BeginInvoke((MethodInvoker)delegate { Close(); });
                }
            }
        }

        void FitColumns()
        {
            int width = list.ClientSize.Width;
            if (width < 100 || list.Columns.Count < 3) return;
            list.Columns[0].Width = width * 60 / 100;
            list.Columns[1].Width = width * 10 / 100;
            list.Columns[2].Width = width - list.Columns[0].Width - list.Columns[1].Width;
        }

        // Кнопки меню выезжают слева по очереди.
        void SlideMenu()
        {
            List<Control> items = new List<Control>();
            foreach (Control c in side.Controls)
            {
                if (c is PillButton) items.Add(c);
            }
            foreach (Control c in items) c.Left = -c.Width;
            int frame = 0;
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 15;
            timer.Tick += delegate(object s, EventArgs e)
            {
                frame++;
                bool done = true;
                for (int i = 0; i < items.Count; i++)
                {
                    if (frame > i * 4) items[i].Left += (int)Math.Ceiling((14 - items[i].Left) * 0.2);
                    if (items[i].Left != 14) done = false;
                }
                if (done) timer.Dispose();
            };
            timer.Start();
        }

        void StartHoliday()
        {
            if (!Holiday.Season) return;
            CountdownBar bar = new CountdownBar();
            bar.ForeColor = fore;
            bar.SetBounds(content.Width - 500, 4, 480, 46);
            bar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bar.Click += delegate(object s, EventArgs e) { Celebrate(); };
            content.Controls.Add(bar);
            bar.BringToFront();

            Tree tree = new Tree();
            tree.SetBounds(10, 492, 200, 132);
            side.Controls.Add(tree);

            System.Windows.Forms.Timer watch = new System.Windows.Forms.Timer();
            watch.Interval = 500;
            watch.Tick += delegate(object s, EventArgs e)
            {
                bar.ForeColor = fore;
                DateTime now = DateTime.Now;
                if (Holiday.Celebrated || now < Holiday.NewYear || now >= Holiday.NewYear.AddDays(1)) return;
                Holiday.Celebrated = true;
                Celebrate();
            };
            FormClosed += delegate(object s, FormClosedEventArgs e) { watch.Dispose(); };
            watch.Start();
        }

        void Celebrate()
        {
            Fireworks show = new Fireworks();
            show.SetBounds(0, 0, ClientSize.Width, ClientSize.Height);
            show.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(show);
            show.BringToFront();
        }

        void RefreshHealth()
        {
            ring.Score = -1;
            int threats = lastThreats;
            ThreadPool.QueueUserWorkItem(delegate(object o)
            {
                try { MeasureHealth(threats); }
                catch (Exception ex)
                {
                    Engine.Log(L.T("Здоровье: ", "Health: ") + ex.Message);
                    Ui(delegate { advice.Text = L.T("Не удалось оценить состояние: ", "Could not check health: ") + ex.Message; });
                }
            });
        }

        void MeasureHealth(int threats)
        {
            int score = 100;
            List<string> tips = new List<string>();

            DriveInfo drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory));
            int freePercent = (int)(drive.AvailableFreeSpace * 100 / drive.TotalSize);
            string disk = L.T("Диск ", "Drive ") + drive.Name + Environment.NewLine + L.T("Свободно ", "Free ") +
                (drive.AvailableFreeSpace / 1073741824) + L.T(" ГБ (", " GB (") + freePercent + "%)";
            if (freePercent < 10) { score -= 20; tips.Add(L.T("мало места на диске", "low disk space")); }
            else if (freePercent < 20) { score -= 10; tips.Add(L.T("место на диске заканчивается", "disk space is running out")); }

            MemoryStatus m = new MemoryStatus();
            GlobalMemoryStatusEx(m);
            string ram = L.T("Память", "Memory") + Environment.NewLine + L.T("Занято ", "Used ") + m.Load + "%";
            if (m.Load > 90) { score -= 15; tips.Add(L.T("память почти заполнена", "memory is almost full")); }
            else if (m.Load > 80) { score -= 5; tips.Add(L.T("высокая загрузка памяти", "high memory usage")); }

            long temp = FolderSize(Path.GetTempPath()) +
                FolderSize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp"));
            long mb = temp / 1048576;
            string tempText = L.T("Временные файлы", "Temporary files") + Environment.NewLine + mb + L.T(" МБ", " MB");
            if (mb > 1024) { score -= 10; tips.Add(L.T("очистите временные файлы", "clean temporary files")); }
            else if (mb > 300) score -= 5;

            string policy = "SYSTEM\\CurrentControlSet\\Services\\SharedAccess\\Parameters\\FirewallPolicy\\";
            if (RegValue(policy + "StandardProfile", "EnableFirewall") == 0 || RegValue(policy + "PublicProfile", "EnableFirewall") == 0)
            {
                score -= 20;
                tips.Add(L.T("брандмауэр Windows выключен", "Windows Firewall is off"));
            }
            if (RegValue("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "EnableLUA") == 0)
            {
                score -= 15;
                tips.Add(L.T("контроль учётных записей (UAC) выключен", "User Account Control (UAC) is off"));
            }
            if (threats < 0) { score -= 10; tips.Add(L.T("запустите полную проверку", "run a full scan")); }
            else if (threats > 0)
            {
                score -= Math.Min(40, threats * 15);
                tips.Add(L.T("найдено подозрительных объектов: ", "suspicious items found: ") + threats);
            }

            int result = Math.Max(0, score);
            string text = tips.Count == 0 ? L.T("Проблем не найдено.", "No problems found.") : L.T("Советы: ", "Tips: ") + string.Join("; ", tips.ToArray()) + ".";
            Ui(delegate
            {
                ring.Score = result;
                diskCard.Text = disk;
                ramCard.Text = ram;
                tempCard.Text = tempText;
                advice.Text = busyAdvice ?? text;
            });
        }

        static int RegValue(string key, string name)
        {
            using (RegistryKey root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
            using (RegistryKey k = root.OpenSubKey(key))
            {
                object v = k == null ? null : k.GetValue(name);
                return v is int ? (int)v : -1;
            }
        }

        static long FolderSize(string root)
        {
            long total = 0;
            Stack<string> dirs = new Stack<string>();
            dirs.Push(root);
            while (dirs.Count > 0)
            {
                try
                {
                    DirectoryInfo dir = new DirectoryInfo(dirs.Pop());
                    foreach (FileInfo f in dir.GetFiles()) total += f.Length;
                    foreach (DirectoryInfo d in dir.GetDirectories())
                    {
                        if ((d.Attributes & FileAttributes.ReparsePoint) == 0) dirs.Push(d.FullName);
                    }
                }
                catch (Exception) { }
            }
            return total;
        }

        void ClearList()
        {
            list.Items.Clear();
            shown.Clear();
            scanned = 0;
            skipped = 0;
        }

        void Ui(MethodInvoker action)
        {
            try
            {
                if (IsHandleCreated && !IsDisposed) BeginInvoke(action);
            }
            catch (InvalidOperationException) { }
        }

        void Status(string text)
        {
            Ui(delegate { status.Text = text; });
        }

        void SetBusy(bool busy)
        {
            foreach (Button b in menu) b.Enabled = !busy;
            progress.Visible = busy;
            if (!busy) busyAdvice = null;
            stopButton.Enabled = busy;
        }

        // Долгая работа идёт в отдельном потоке, чтобы окно не зависало.
        void Run(MethodInvoker work)
        {
            stop = false;
            SetBusy(true);
            Thread t = new Thread(delegate()
            {
                try { work(); }
                catch (Exception ex)
                {
                    Engine.Log(L.T("Ошибка: ", "Error: ") + ex.Message);
                    Status(L.T("Ошибка: ", "Error: ") + ex.Message);
                }
                Ui(delegate { SetBusy(false); });
            });
            t.IsBackground = true;
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
        }

        void Show(Result r)
        {
            if (!shown.Add(r.Path)) return;
            string reasons = string.Join("; ", r.Reasons.ToArray());
            Engine.Log(L.T("Угроза: ", "Threat: ") + r.Path + " | " + r.Score + " | " + reasons);
            Ui(delegate
            {
                ListViewItem item = new ListViewItem(new string[] { r.Path, r.Score.ToString(), reasons });
                item.Tag = r;
                item.ToolTipText = r.Path + Environment.NewLine + reasons;
                list.Items.Add(item);
            });
        }

        bool Check(string path)
        {
            Result r = Engine.Analyze(path);
            if (r == null || r.Score < Settings.Threshold) return false;
            Show(r);
            return true;
        }

        string PickFolder()
        {
            using (FolderBrowserDialog d = new FolderBrowserDialog())
            {
                return d.ShowDialog(this) == DialogResult.OK ? d.SelectedPath : null;
            }
        }

        void ScanTree(string root)
        {
            Stack<string> dirs = new Stack<string>();
            dirs.Push(root);
            string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            bool skipWindows = Settings.SkipWindows && !Engine.IsUnder(root, windows);
            while (dirs.Count > 0 && !stop)
            {
                string dir = dirs.Pop();
                if (skipWindows && Engine.IsUnder(dir, windows)) continue;
                try
                {
                    foreach (string d in Directory.GetDirectories(dir))
                    {
                        try
                        {
                            if ((File.GetAttributes(d) & FileAttributes.ReparsePoint) == 0) dirs.Push(d);
                        }
                        catch (Exception) { skipped++; }
                    }
                    foreach (string f in Directory.GetFiles(dir))
                    {
                        if (stop) break;
                        try
                        {
                            Check(f);
                            scanned++;
                        }
                        catch (Exception) { skipped++; }
                        if (scanned % 25 == 0) Status(L.T("Проверено: ", "Checked: ") + scanned + L.T(", найдено: ", ", found: ") + shown.Count + "  " + f);
                    }
                }
                catch (Exception) { skipped++; }
            }
        }

        string Summary()
        {
            string text = (stop ? L.T("Остановлено. ", "Stopped. ") : L.T("Готово. ", "Done. ")) + L.T("Проверено файлов: ", "Files checked: ") + scanned +
                L.T(", найдено: ", ", found: ") + shown.Count + L.T(", пропущено: ", ", skipped: ") + skipped;
            Engine.Log(text);
            return text;
        }

        void OnFull(object sender, EventArgs e)
        {
            ClearList();
            busyAdvice = L.T("Идёт полная проверка...", "Full scan in progress...");
            advice.Text = busyAdvice;
            Run(delegate
            {
                Engine.LoadLists();
                Engine.Log(L.T("Полная проверка", "Full scan"));
                Status(L.T("Этап 1 из 3: автозапуск", "Step 1 of 3: autorun"));
                ScanAutorun();
                Status(L.T("Этап 2 из 3: запущенные процессы", "Step 2 of 3: running processes"));
                foreach (Process p in Process.GetProcesses())
                {
                    if (!Settings.Processes) break;
                    if (stop) break;
                    try { CheckTarget(p.MainModule.FileName); }
                    catch (Exception) { }
                }
                foreach (DriveInfo drive in DriveInfo.GetDrives())
                {
                    if (stop) break;
                    if (drive.DriveType == DriveType.Fixed && drive.IsReady) ScanTree(drive.RootDirectory.FullName);
                }
                int found = shown.Count;
                bool completed = !stop;
                string summary = Summary();
                Ui(delegate
                {
                    status.Text = summary;
                    if (completed || found > 0) lastThreats = found;
                    busyAdvice = null;
                    RefreshHealth();
                });
            });
        }

        void OnScan(object sender, EventArgs e)
        {
            string root = PickFolder();
            if (root == null) return;
            ClearList();
            Run(delegate
            {
                Engine.LoadLists();
                Engine.Log(L.T("Сканирование: ", "Scanning: ") + root);
                ScanTree(root);
                Status(Summary());
            });
        }

        int ScanAutorun()
        {
            int seen = 0;
            string[] keys = new string[] {
                "Software\\Microsoft\\Windows\\CurrentVersion\\Run",
                "Software\\Microsoft\\Windows\\CurrentVersion\\RunOnce" };
            foreach (string key in keys)
            {
                seen += CheckKey(RegistryHive.CurrentUser, RegistryView.Default, key);
                seen += CheckKey(RegistryHive.LocalMachine, RegistryView.Registry64, key);
                seen += CheckKey(RegistryHive.LocalMachine, RegistryView.Registry32, key);
            }
            seen += CheckStartup(Environment.GetFolderPath(Environment.SpecialFolder.Startup));
            seen += CheckStartup(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup));
            return seen;
        }

        void OnAutorun(object sender, EventArgs e)
        {
            ClearList();
            Run(delegate
            {
                Engine.LoadLists();
                int seen = ScanAutorun();
                Status(L.T("Автозапуск проверен. Записей: ", "Autorun checked. Entries: ") + seen + L.T(". Подозрительные показаны в списке.", ". Suspicious ones are listed."));
            });
        }

        int CheckKey(RegistryHive hive, RegistryView view, string subKey)
        {
            int seen = 0;
            using (RegistryKey root = RegistryKey.OpenBaseKey(hive, view))
            using (RegistryKey k = root.OpenSubKey(subKey))
            {
                if (k == null) return 0;
                foreach (string name in k.GetValueNames())
                {
                    seen++;
                    string command = Convert.ToString(k.GetValue(name));
                    Engine.Log(L.T("Автозапуск: ", "Autorun: ") + name + " = " + command);
                    Result c = new Result();
                    c.Path = L.T("Реестр: ", "Registry: ") + name + " = " + command;
                    Engine.AnalyzeText(c, command);
                    if (c.Score >= Settings.Threshold) Show(c);
                    CheckTarget(ExtractPath(command));
                }
            }
            return seen;
        }

        static string ExtractPath(string command)
        {
            string s = Environment.ExpandEnvironmentVariables(command).Trim();
            if (s.StartsWith("\""))
            {
                int end = s.IndexOf('"', 1);
                return end > 1 ? s.Substring(1, end - 1) : null;
            }
            Match m = Regex.Match(s, "^.+?\\.(exe|bat|cmd|vbs|js|ps1|hta|scr)(?=\\s|$)", RegexOptions.IgnoreCase);
            return m.Success ? m.Value : s;
        }

        int CheckStartup(string folder)
        {
            if (!Directory.Exists(folder)) return 0;
            int seen = 0;
            foreach (string file in Directory.GetFiles(folder))
            {
                if (Path.GetFileName(file).ToLowerInvariant() == "desktop.ini") continue;
                seen++;
                CheckTarget(file);
                if (file.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase)) CheckTarget(LinkTarget(file));
            }
            return seen;
        }

        static string LinkTarget(string lnk)
        {
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(t);
                object link = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                return (string)link.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, link, null);
            }
            catch (Exception) { return null; }
        }

        void CheckTarget(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try { Check(Path.GetFullPath(path)); }
            catch (Exception ex) { Engine.Log(L.T("Не проверен ", "Not checked: ") + path + ": " + ex.Message); }
        }

        void OnMonitor(object sender, EventArgs e)
        {
            string root = PickFolder();
            if (root == null) return;
            ClearList();
            Run(delegate
            {
                Engine.LoadLists();
                Dictionary<string, DateTime> pending = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
                using (FileSystemWatcher w = new FileSystemWatcher(root))
                {
                    w.IncludeSubdirectories = true;
                    w.InternalBufferSize = 65536;
                    w.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size;
                    FileSystemEventHandler changed = delegate(object s, FileSystemEventArgs a)
                    {
                        lock (pending) { pending[a.FullPath] = DateTime.Now.AddSeconds(2); }
                    };
                    w.Created += changed;
                    w.Changed += changed;
                    w.Renamed += delegate(object s, RenamedEventArgs a)
                    {
                        lock (pending) { pending[a.FullPath] = DateTime.Now.AddSeconds(2); }
                    };
                    w.EnableRaisingEvents = true;
                    Engine.Log(L.T("Мониторинг: ", "Monitoring: ") + root);
                    Status(L.T("Мониторинг включён: ", "Monitoring is on: ") + root + L.T("  (остановить кнопкой Стоп)", "  (press Stop to end)"));
                    while (!stop)
                    {
                        List<string> due = new List<string>();
                        lock (pending)
                        {
                            foreach (KeyValuePair<string, DateTime> p in pending)
                            {
                                if (p.Value <= DateTime.Now) due.Add(p.Key);
                            }
                            foreach (string d in due) pending.Remove(d);
                        }
                        foreach (string file in due)
                        {
                            if (!File.Exists(file)) continue;
                            try
                            {
                                if (Check(file)) Ui(delegate { if (Settings.Sound) System.Media.SystemSounds.Exclamation.Play(); });
                            }
                            catch (IOException)
                            {
                                lock (pending) { pending[file] = DateTime.Now.AddSeconds(5); }
                            }
                            catch (Exception ex) { Engine.Log(L.T("Не проверен ", "Not checked: ") + file + ": " + ex.Message); }
                        }
                        Thread.Sleep(300);
                    }
                }
                Status(L.T("Мониторинг остановлен", "Monitoring stopped"));
            });
        }

        bool Ask(string question)
        {
            return MessageBox.Show(this, question, "PowerCleaner", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        void OnQuarantine(object sender, EventArgs e)
        {
            if (list.CheckedItems.Count == 0)
            {
                status.Text = L.T("Отметьте галочками файлы в списке", "Tick the files in the list first");
                return;
            }
            if (!Ask(L.T("Переместить отмеченные файлы в карантин? Проверьте, что среди них нет нужных системных файлов.", "Move ticked files to quarantine? Make sure none of them are needed system files."))) return;
            List<ListViewItem> items = new List<ListViewItem>();
            foreach (ListViewItem item in list.CheckedItems) items.Add(item);
            int moved = 0, failed = 0;
            foreach (ListViewItem item in items)
            {
                Result r = (Result)item.Tag;
                if (r.Hash == null) { failed++; continue; }
                try
                {
                    Engine.Quarantine(r);
                    list.Items.Remove(item);
                    moved++;
                }
                catch (Exception ex)
                {
                    Engine.Log(L.T("Ошибка карантина ", "Quarantine error ") + r.Path + ": " + ex.Message);
                    failed++;
                }
            }
            if (lastThreats >= 0) lastThreats = list.Items.Count;
            RefreshHealth();
            status.Text = L.T("В карантине: ", "Quarantined: ") + moved + L.T(", не удалось: ", ", failed: ") + failed;
        }

        void OnRestore(object sender, EventArgs e)
        {
            if (!Directory.Exists(Engine.QuarantineDir) || Directory.GetFiles(Engine.QuarantineDir, "*.meta").Length == 0)
            {
                status.Text = L.T("Карантин пуст", "Quarantine is empty");
                return;
            }
            Form box = new Form();
            box.Text = L.T("Карантин", "Quarantine");
            box.ClientSize = new Size(600, 320);
            box.StartPosition = FormStartPosition.CenterParent;
            box.BackColor = back;
            box.Icon = Icon;
            ListBox files = new ListBox();
            files.SetBounds(12, 12, 576, 250);
            files.HorizontalScrollbar = true;
            files.BackColor = panel;
            files.ForeColor = fore;
            string[] metas = Directory.GetFiles(Engine.QuarantineDir, "*.meta");
            foreach (string meta in metas)
            {
                string[] lines = File.ReadAllLines(meta);
                files.Items.Add(lines.Length > 0 ? lines[0] : L.T("(повреждённая запись)", "(damaged entry)"));
            }
            Button restore = new PillButton();
            restore.Text = L.T("Восстановить", "Restore");
            restore.FlatStyle = FlatStyle.Flat;
            restore.BackColor = accent;
            restore.SetBounds(218, 272, 164, 36);
            restore.DialogResult = DialogResult.OK;
            box.Controls.AddRange(new Control[] { files, restore });
            if (box.ShowDialog(this) == DialogResult.OK && files.SelectedIndex >= 0)
            {
                try
                {
                    Engine.Restore(metas[files.SelectedIndex]);
                    status.Text = L.T("Файл восстановлен", "File restored");
                }
                catch (Exception ex) { status.Text = L.T("Ошибка: ", "Error: ") + ex.Message; }
            }
            box.Dispose();
        }

        void OnClean(object sender, EventArgs e)
        {
            string userTemp = Path.GetFullPath(Path.GetTempPath()).TrimEnd('\\');
            string winTemp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");
            if (!Ask(L.T("Удалить содержимое папок?", "Delete the contents of these folders?") + Environment.NewLine + userTemp + Environment.NewLine + winTemp)) return;
            Run(delegate
            {
                int files = 0, skipped = 0;
                long bytes = 0;
                foreach (string root in new string[] { userTemp, winTemp })
                {
                    if (Directory.Exists(root) && root.Length > 3) CleanDir(root, ref files, ref bytes, ref skipped);
                }
                string summary = L.T("Удалено файлов: ", "Files deleted: ") + files + " (" + (bytes / 1048576) + L.T(" МБ), пропущено: ", " MB), skipped: ") + skipped;
                Engine.Log(summary);
                Status(summary);
                Ui(delegate { RefreshHealth(); });
            });
        }

        void CleanDir(string dir, ref int files, ref long bytes, ref int skipped)
        {
            try
            {
                if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) return;
                foreach (string f in Directory.GetFiles(dir))
                {
                    if (stop) return;
                    try
                    {
                        long size = new FileInfo(f).Length;
                        File.Delete(f);
                        files++;
                        bytes += size;
                    }
                    catch (Exception) { skipped++; }
                }
                foreach (string d in Directory.GetDirectories(dir))
                {
                    if (stop) return;
                    CleanDir(d, ref files, ref bytes, ref skipped);
                    try { Directory.Delete(d, false); }
                    catch (Exception) { }
                }
            }
            catch (Exception) { skipped++; }
        }
    }
}
