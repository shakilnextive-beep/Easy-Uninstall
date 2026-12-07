// Microsoft Store apps (the ones Windows installs by itself, and the ones you added from the Store):
// list them, say which are safe to remove, and remove the chosen ones for this user.
// Windows only exposes these through its package manager, so the list and the removal go through
// the PowerShell commands that ship with Windows (Get-AppxPackage / Remove-AppxPackage).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;

namespace EasyUninstall
{
    class StoreApp
    {
        public string Id, FullName, Dir, Title, Note, LogoPath, Publisher;
        public bool Safe, YoursFromStore;
        public long Size = -1;
        ImageSource logo; bool logoTried;

        public ImageSource Logo
        {
            get
            {
                if (logoTried) return logo;
                logoTried = true;
                try
                {
                    if (string.IsNullOrEmpty(LogoPath) || !File.Exists(LogoPath)) return null;
                    var b = new BitmapImage(); b.BeginInit(); b.UriSource = new Uri(LogoPath); b.CacheOption = BitmapCacheOption.OnLoad; b.DecodePixelWidth = 64; b.EndInit(); b.Freeze();
                    logo = b;
                }
                catch { }
                return logo;
            }
        }
    }

    static class StoreApps
    {
        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
        static extern int SHLoadIndirectString(string source, StringBuilder outBuf, int size, IntPtr reserved);

        // What we know about the apps Windows installs by itself: id, safe to remove?, Bangla note, English note.
        static readonly string[][] Known = {
            new[] { "Microsoft.PowerAutomateDesktop", "1", "অফিসের কাজ automate করার tool — নিজে সেট না করলে কাজে লাগে না।", "Automates office tasks — no use unless you set it up yourself." },
            new[] { "MicrosoftCorporationII.Windows365", "1", "Cloud PC তে ঢোকার app।", "Connects to a Cloud PC." },
            new[] { "Microsoft.GamingApp", "1", "Xbox app — Game Pass / Xbox এর game না খেললে দরকার নেই।", "Xbox app — not needed unless you play Game Pass / Xbox games." },
            new[] { "Microsoft.GetHelp", "1", "Microsoft এর সাহায্য app।", "Microsoft's help app." },
            new[] { "MicrosoftTeams", "1", "ব্যক্তিগত Microsoft Teams।", "Microsoft Teams (personal)." },
            new[] { "MSTeams", "1", "Microsoft Teams।", "Microsoft Teams." },
            new[] { "microsoft.windowscommunicationsapps", "1", "পুরোনো Mail ও Calendar — Microsoft নিজেই বন্ধ করে দিয়েছে।", "The old Mail and Calendar — retired by Microsoft." },
            new[] { "Microsoft.WindowsFeedbackHub", "1", "Microsoft কে মতামত পাঠানোর app।", "Sends feedback to Microsoft." },
            new[] { "Microsoft.MicrosoftSolitaireCollection", "1", "তাসের খেলা।", "Card games." },
            new[] { "Clipchamp.Clipchamp", "1", "ভিডিও editor।", "Video editor." },
            new[] { "Microsoft.ZuneVideo", "1", "Movies & TV — ভিডিও player।", "Movies & TV — video player." },
            new[] { "Microsoft.ZuneMusic", "1", "Media Player — গান ও ভিডিও player।", "Media Player — plays music and video." },
            new[] { "Microsoft.BingWeather", "1", "আবহাওয়া।", "Weather." },
            new[] { "Microsoft.BingNews", "1", "খবর।", "News." },
            new[] { "Microsoft.BingSearch", "1", "Start এ Bing দিয়ে web খোঁজা।", "Bing web search in Start." },
            new[] { "Microsoft.People", "1", "পুরোনো contacts app।", "The old contacts app." },
            new[] { "Microsoft.Todos", "1", "কাজের তালিকা (To Do)।", "To Do lists." },
            new[] { "Microsoft.WindowsMaps", "1", "মানচিত্র।", "Maps." },
            new[] { "Microsoft.Windows.DevHome", "1", "Programmer দের dashboard।", "Dashboard for developers." },
            new[] { "Microsoft.MicrosoftOfficeHub", "1", "Microsoft 365 এর launcher / বিজ্ঞাপন — Word, Excel এতে নির্ভর করে না।", "Microsoft 365 launcher / promo — Word and Excel don't depend on it." },
            new[] { "Microsoft.OutlookForWindows", "1", "নতুন Outlook mail app।", "The new Outlook mail app." },
            new[] { "Microsoft.YourPhone", "1", "Phone Link — ফোনের message PC তে দেখা।", "Phone Link — shows your phone's messages on the PC." },
            new[] { "MicrosoftWindows.CrossDevice", "1", "Phone Link এর সঙ্গী অংশ।", "Companion to Phone Link." },
            new[] { "MicrosoftWindows.Client.WebExperience", "1", "Widgets — taskbar এর আবহাওয়া / খবর panel।", "Widgets — the weather / news panel on the taskbar." },
            new[] { "MicrosoftCorporationII.QuickAssist", "1", "দূর থেকে অন্যের PC তে সাহায্য করা।", "Remote help for someone else's PC." },
            new[] { "Microsoft.Edge.GameAssist", "1", "Game এর ভিতরে Edge।", "Edge inside games." },
            new[] { "Microsoft.Xbox.TCUI", "1", "Xbox এর ছোট অংশ।", "A small Xbox component." },
            new[] { "Microsoft.XboxGameOverlay", "1", "Xbox এর পুরোনো ছোট অংশ।", "An old small Xbox component." },
            new[] { "Microsoft.XboxSpeechToTextOverlay", "1", "Xbox এর ছোট অংশ।", "A small Xbox component." },
            new[] { "Microsoft.MicrosoftStickyNotes", "1", "ছোট নোট — নোট রাখা থাকলে মুছবেন না।", "Sticky notes — keep it if you have notes in it." },
            new[] { "Microsoft.WindowsAlarms", "1", "Alarm ও timer।", "Alarms and timers." },
            new[] { "Microsoft.WindowsSoundRecorder", "1", "Voice record।", "Voice recorder." },
            new[] { "Microsoft.WindowsCamera", "1", "Webcam app।", "Webcam app." },
            new[] { "Microsoft.MicrosoftPCManager", "1", "Microsoft এর cleaner — Easy Uninstall থাকলে দরকার নেই।", "Microsoft's cleaner — not needed alongside Easy Uninstall." },
            new[] { "Microsoft.549981C3F5F10", "1", "Cortana।", "Cortana." },
            new[] { "Microsoft.Copilot", "1", "Copilot app।", "The Copilot app." },
            new[] { "Microsoft.MixedReality.Portal", "1", "VR headset এর app।", "For VR headsets." },
            new[] { "Microsoft.3DBuilder", "1", "3D model বানানো।", "3D model builder." },
            new[] { "Microsoft.Microsoft3DViewer", "1", "3D model দেখা।", "3D model viewer." },
            new[] { "Microsoft.SkypeApp", "1", "Skype।", "Skype." },
            new[] { "Microsoft.Getstarted", "1", "Windows এর Tips।", "Windows tips." },
            new[] { "Microsoft.Office.OneNote", "1", "OneNote এর Store version।", "The Store version of OneNote." },
            new[] { "MicrosoftCorporationII.MicrosoftFamily", "1", "Family Safety।", "Family Safety." },
            new[] { "Microsoft.XboxGamingOverlay", "0", "Xbox Game Bar (Win+G) — game খেললে রাখুন, নইলে game চালু করলে একটা error popup আসতে পারে।", "Xbox Game Bar (Win+G) — keep it if you play games, or a pop-up error may appear when a game starts." },
            new[] { "Microsoft.XboxIdentityProvider", "0", "Game এ Xbox login — game খেললে রাখুন।", "Xbox sign-in for games — keep it if you play." },
            new[] { "Microsoft.Windows.Photos", "0", "Photos — ছবি খোলার মূল app।", "Photos — the main app for opening pictures." },
            new[] { "Microsoft.Paint", "0", "Paint।", "Paint." },
            new[] { "Microsoft.WindowsNotepad", "0", "Notepad।", "Notepad." },
            new[] { "Microsoft.WindowsCalculator", "0", "Calculator।", "Calculator." },
            new[] { "Microsoft.ScreenSketch", "0", "Snipping Tool — screenshot নেওয়া (Win+Shift+S)।", "Snipping Tool — screenshots (Win+Shift+S)." },
            new[] { "Microsoft.WindowsTerminal", "0", "Terminal — command চালানোর app।", "Terminal — runs commands." },
            new[] { "Microsoft.CommandPalette", "0", "PowerToys এর অংশ।", "Part of PowerToys." },
        };

        // Plumbing that other apps and Windows itself depend on: never listed.
        static readonly string[] Hidden = { "Microsoft.WindowsStore", "Microsoft.StorePurchaseApp", "Microsoft.DesktopAppInstaller", "Microsoft.Winget", "WinAppRuntime", "Microsoft.VCLibs", "Microsoft.NET.", "Microsoft.UI.Xaml",
            "Microsoft.WindowsAppRuntime", "Extension", "Microsoft.Ink.", "MicrosoftWindows.Speech", "Microsoft.ApplicationCompatibilityEnhancements", "Microsoft.WidgetsPlatformRuntime", "Microsoft.StartExperiencesApp",
            "Microsoft.SecHealthUI", "Microsoft.OneDriveSync", "Microsoft.MicrosoftEdge", "Microsoft.Services.Store", "Microsoft.LanguageExperiencePack", "Microsoft.AAD", "Microsoft.Windows.", "MicrosoftWindows.", "Microsoft.Win32WebViewHost",
            "Microsoft.DirectX", "Microsoft.Advertising", "windows.immersivecontrolpanel", "NotificationClient" };
        static readonly string[] HiddenExcept = { "Microsoft.Windows.Photos", "Microsoft.Windows.DevHome", "MicrosoftWindows.Client.WebExperience", "MicrosoftWindows.CrossDevice" };
        static readonly string[] Drivers = { "realtek", "intel", "nvidia", "amd", "dolby", "dts", "synaptics", "elan", "waves", "msi", "micro-star", "asus", "dell", "hp", "lenovo", "acer", "thunderbolt", "killer" };

        static string RunPowerShell(string script, int seconds)
        {
            var psi = new ProcessStartInfo("powershell.exe", "-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand " + Convert.ToBase64String(Encoding.Unicode.GetBytes(script)))
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8 };
            using (var p = Process.Start(psi))
            {
                p.ErrorDataReceived += (s, e) => { }; p.BeginErrorReadLine();
                string text = p.StandardOutput.ReadToEnd();
                if (!p.WaitForExit(seconds * 1000)) { try { p.Kill(); } catch { } }
                return text;
            }
        }

        static string Resource(string fullName, string id, string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (!value.StartsWith("ms-resource:", StringComparison.OrdinalIgnoreCase)) return value;
            string key = value.Substring("ms-resource:".Length);
            var tries = key.StartsWith("//") ? new[] { "ms-resource:" + key }
                : new[] { "ms-resource://" + id + "/resources/" + key.TrimStart('/'), "ms-resource://" + id + "/" + key.TrimStart('/'), "ms-resource:///" + key.TrimStart('/'), "ms-resource:" + key };
            foreach (var t in tries)
            {
                var sb = new StringBuilder(512);
                try { if (SHLoadIndirectString("@{" + fullName + "?" + t + "}", sb, sb.Capacity, IntPtr.Zero) == 0 && sb.Length > 0 && !sb.ToString().StartsWith("ms-resource")) return sb.ToString(); } catch { }
            }
            return "";
        }

        /// The picture file for a manifest logo entry ("Assets\Logo.png" really is Logo.scale-200.png and friends).
        static string FindLogo(string dir, string relative)
        {
            try
            {
                if (string.IsNullOrEmpty(relative)) return null;
                string full = Path.Combine(dir, relative), folder = Path.GetDirectoryName(full), stem = Path.GetFileNameWithoutExtension(full);
                if (!Directory.Exists(folder)) return null;
                var files = Directory.GetFiles(folder, stem + "*" + Path.GetExtension(full)).Where(f => f.IndexOf("contrast-", StringComparison.OrdinalIgnoreCase) < 0).ToList();
                foreach (var want in new[] { "targetsize-48_altform-unplated", "targetsize-48", "scale-200", "scale-150", "scale-100", "targetsize-32" })
                {
                    var hit = files.FirstOrDefault(f => Path.GetFileName(f).IndexOf(want, StringComparison.OrdinalIgnoreCase) >= 0);
                    if (hit != null) return hit;
                }
                return files.FirstOrDefault();
            }
            catch { return null; }
        }

        public static List<StoreApp> Scan()
        {
            var outp = new List<StoreApp>();
            string json = RunPowerShell("[Console]::OutputEncoding=[Text.Encoding]::UTF8; $ProgressPreference='SilentlyContinue'; " +
                "ConvertTo-Json -Compress @(Get-AppxPackage | Where-Object { -not $_.IsFramework -and -not $_.NonRemovable -and \"$($_.SignatureKind)\" -ne 'System' } | " +
                "ForEach-Object { @{ n=$_.Name; f=$_.PackageFullName; d=$_.InstallLocation; s=\"$($_.SignatureKind)\"; p=$_.Publisher } })", 60);
            object parsed;
            try { parsed = new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(json); } catch { return outp; }
            var items = parsed as object[] ?? (parsed is Dictionary<string, object> ? new object[] { parsed } : new object[0]);

            foreach (Dictionary<string, object> it in items.OfType<Dictionary<string, object>>())
            {
                Func<string, string> get = k => it.ContainsKey(k) && it[k] != null ? it[k].ToString() : "";
                string id = get("n"), full = get("f"), dir = get("d"), sig = get("s"), pub = get("p");
                if (id == "" || full == "") continue;
                if (Hidden.Any(h => id.IndexOf(h, StringComparison.OrdinalIgnoreCase) >= 0) && !HiddenExcept.Contains(id, StringComparer.OrdinalIgnoreCase)) continue;

                var a = new StoreApp { Id = id, FullName = full, Dir = dir, Publisher = pub };
                string display = "", logo = "";
                try
                {
                    var x = XDocument.Load(Path.Combine(dir, "AppxManifest.xml"));
                    var props = x.Root.Elements().FirstOrDefault(e => e.Name.LocalName == "Properties");
                    if (props != null)
                    {
                        display = (string)props.Elements().FirstOrDefault(e => e.Name.LocalName == "DisplayName") ?? "";
                        logo = (string)props.Elements().FirstOrDefault(e => e.Name.LocalName == "Logo") ?? "";
                    }
                    var visual = x.Descendants().FirstOrDefault(e => e.Name.LocalName == "VisualElements");
                    if (visual != null)
                    {
                        string small = (string)visual.Attribute("Square44x44Logo");
                        if (!string.IsNullOrEmpty(small)) logo = small;
                        string shown = Resource(full, id, (string)visual.Attribute("DisplayName"));
                        if (shown != "") display = shown;
                    }
                }
                catch { }
                a.Title = Resource(full, id, display);
                a.LogoPath = FindLogo(dir, logo);

                var known = Known.FirstOrDefault(k => k[0].Equals(id, StringComparison.OrdinalIgnoreCase));
                bool microsoft = pub.IndexOf("O=Microsoft", StringComparison.OrdinalIgnoreCase) >= 0 || id.StartsWith("Microsoft", StringComparison.OrdinalIgnoreCase);
                string low = (id + " " + a.Title).ToLowerInvariant();
                if (known != null) { a.Safe = known[1] == "1"; a.Note = L.T(known[2], known[3]); }
                else if (low.Contains("claude") || low.Contains("anthropic")) { a.Safe = false; a.Note = L.T("Claude — মুছলে চলমান কথোপকথন ও কাজ বন্ধ হয়ে যাবে।", "Claude — removing it stops any conversation and running work."); }
                else if (Drivers.Any(d => low.Contains(d)) && (low.Contains("audio") || low.Contains("control") || low.Contains("graphics") || low.Contains("arc") || low.Contains("command") || low.Contains("center") || low.Contains("console") || low.Contains("access")))
                { a.Safe = false; a.Note = L.T("Sound, graphics বা PC নির্মাতার control app — মুছলে কিছু setting আর বদলানো যাবে না।", "Control app for sound, graphics or your PC maker — some settings can't be changed without it."); }
                else if (microsoft) { a.Safe = false; a.Note = L.T("Microsoft এর app — কী কাজের নিশ্চিত না হলে রাখুন।", "A Microsoft app — keep it unless you know you don't need it."); }
                else if (sig == "Store") { a.Safe = true; a.YoursFromStore = true; a.Note = L.T("আপনি নিজে Microsoft Store থেকে বসিয়েছেন — না লাগলে মুছতে পারেন।", "You installed this from the Microsoft Store — remove it if you don't use it."); }
                else { a.Safe = false; a.Note = L.T("অন্য কোনো software এর সাথে এসেছে — সেই software টা এটা ব্যবহার করতে পারে।", "Came with other software, which may rely on it."); }

                if (a.Title == "") a.Title = known != null ? L.T(known[2], known[3]).Split('—', '।', '.')[0].Trim() : id.Substring(id.LastIndexOf('.') + 1);
                outp.Add(a);
            }
            // biggest first within "came with Windows", then your own Store apps
            return outp.OrderBy(a => a.YoursFromStore).ThenByDescending(a => a.Safe).ThenBy(a => a.Title, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        /// Removes the apps for this user (they can be reinstalled from the Microsoft Store). Returns the ones still installed.
        public static List<StoreApp> Remove(List<StoreApp> apps)
        {
            var sb = new StringBuilder("$ProgressPreference='SilentlyContinue'; ");
            foreach (var a in apps) sb.Append("try { Remove-AppxPackage -Package '" + a.FullName.Replace("'", "''") + "' -ErrorAction Stop } catch {}; ");
            RunPowerShell(sb.ToString(), 60 + apps.Count * 60);
            try
            {
                string dir = Path.Combine(FS.Local, "EasyUninstall"); Directory.CreateDirectory(dir);
                File.AppendAllLines(Path.Combine(dir, "removed-store-apps.txt"), apps.Select(a => DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "  " + a.Title + "  (" + a.FullName + ")"));
            }
            catch { }
            var left = new HashSet<string>(Scan().Select(a => a.FullName), StringComparer.OrdinalIgnoreCase);
            return apps.Where(a => left.Contains(a.FullName)).ToList();
        }
    }

    class StoreModel
    {
        public List<StoreApp> Apps = new List<StoreApp>();
        public HashSet<string> Picked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public bool Loading, Loaded, Removing;

        public void Load()
        {
            if (Loading) return;
            Loading = true; App.Invalidate();
            Bg.Run(() => StoreApps.Scan(), list =>
            {
                Apps = list ?? new List<StoreApp>(); Loading = false; Loaded = true;
                Picked.RemoveWhere(f => !Apps.Any(a => a.FullName == f));
                App.Invalidate();
                var todo = Apps.ToList();
                Bg.Run(() => { foreach (var a in todo) a.Size = FS.Size(a.Dir); }, () => App.Invalidate());
            });
        }

        public void Remove(List<StoreApp> apps, Action<List<StoreApp>> done)
        {
            Removing = true; App.Invalidate();
            Bg.Run(() => StoreApps.Remove(apps), failed =>
            {
                Removing = false; Picked.Clear();
                done(failed ?? new List<StoreApp>());
                Loaded = false; Load(); App.Cleanup.RefreshDisk();
            });
        }
    }
}
