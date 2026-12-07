// Claude cleanup: files of the Claude desktop app that are no longer needed (same idea as the Mac app).
//  • leftover session folders (the app's "No folder" workspaces whose session is gone) — safe
//  • Claude's browser caches and logs — safe, but only while Claude is closed
//  • folders that still belong to a session — shown in red, never ticked by default
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace EasyUninstall
{
    class ClaudeItem
    {
        public enum ItemKind { Leftover, Session, Cache, Info }
        public string Path, Title, Detail;
        public ItemKind Kind;
        public long Size;
        public bool Safe { get { return Kind == ItemKind.Leftover || Kind == ItemKind.Cache; } }
    }

    static class ClaudeFiles
    {
        static readonly string[] CacheNames = { "Cache", "Code Cache", "GPUCache", "GraphiteDawnCache", "DawnGraphiteCache", "DawnWebGPUCache", "Shared Dictionary" };

        /// Where the Claude desktop app keeps its data: %APPDATA%\Claude, or inside its Store package.
        public static List<string> Bases()
        {
            var list = new List<string>();
            string roaming = Path.Combine(FS.Roaming, "Claude");
            if (Directory.Exists(roaming)) list.Add(roaming);
            string packages = Path.Combine(FS.Local, "Packages");
            foreach (var p in FS.Dirs(packages).Where(d => Path.GetFileName(d).StartsWith("Claude", StringComparison.OrdinalIgnoreCase)
                                                        || Path.GetFileName(d).StartsWith("Anthropic", StringComparison.OrdinalIgnoreCase)))
            {
                string b = Path.Combine(p, "LocalCache", "Roaming", "Claude");
                if (Directory.Exists(b)) list.Add(b);
            }
            // Windows can show the Store package's folder under %APPDATA%\Claude as well: the same folder
            // through two paths. Keep one, or every cache is listed (and counted) twice.
            if (list.Count > 1 && list.Skip(1).Any(b => SameFolder(list[0], b))) list.RemoveAt(0);
            return list;
        }

        static bool SameFolder(string a, string b)
        {
            try
            {
                if (Directory.GetCreationTimeUtc(a) != Directory.GetCreationTimeUtc(b)) return false;
                var x = Directory.GetFileSystemEntries(a).Select(Path.GetFileName).OrderBy(n => n, StringComparer.OrdinalIgnoreCase);
                var y = Directory.GetFileSystemEntries(b).Select(Path.GetFileName).OrderBy(n => n, StringComparer.OrdinalIgnoreCase);
                return x.SequenceEqual(y, StringComparer.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        public static bool ClaudeRunning
        {
            get
            {
                var ps = Process.GetProcessesByName("Claude");
                bool on = ps.Length > 0;
                foreach (var p in ps) p.Dispose();
                return on;
            }
        }

        class SessionInfo { public string Title; public DateTime? Last; public bool Archived; }

        /// Every folder a Claude session (not deleted) points to.
        static Dictionary<string, SessionInfo> Sessions(string root)
        {
            var map = new Dictionary<string, SessionInfo>(StringComparer.OrdinalIgnoreCase);
            string dir = Path.Combine(root, "claude-code-sessions");
            if (!Directory.Exists(dir)) return map;
            var json = new System.Web.Script.Serialization.JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            IEnumerable<string> files;
            try { files = Directory.EnumerateFiles(dir, "*.json", SearchOption.AllDirectories); } catch { return map; }
            foreach (var f in files)
            {
                if (f.IndexOf("\\deleted_", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                try
                {
                    var o = json.Deserialize<Dictionary<string, object>>(File.ReadAllText(f));
                    var info = new SessionInfo { Title = o.ContainsKey("title") ? o["title"] as string ?? "" : "" };
                    if (o.ContainsKey("lastActivityAt") && o["lastActivityAt"] != null)
                        info.Last = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(o["lastActivityAt"])).ToLocalTime();
                    info.Archived = o.ContainsKey("isArchived") && o["isArchived"] is bool && (bool)o["isArchived"];
                    foreach (var key in new[] { "cwd", "originCwd" })
                    {
                        string p = o.ContainsKey(key) ? o[key] as string : null;
                        if (!string.IsNullOrEmpty(p)) map[FS.Trim(p.Replace('/', '\\'))] = info;
                    }
                }
                catch { }
            }
            return map;
        }

        public static List<ClaudeItem> Scan()
        {
            var items = new List<ClaudeItem>();
            foreach (var root in Bases())
            {
                var live = Sessions(root);

                // 1. Workspaces the app made for "No folder" sessions: scratch-workspaces\<org>\<user>\scratch-*
                string ws = Path.Combine(root, "scratch-workspaces");
                foreach (var org in FS.Dirs(ws))
                    foreach (var user in FS.Dirs(org))
                        foreach (var s in FS.Dirs(user).Where(d => Path.GetFileName(d).StartsWith("scratch-", StringComparison.OrdinalIgnoreCase)))
                        {
                            var owner = live.Where(kv => FS.Same(kv.Key, s) || FS.IsUnder(kv.Key, s)).Select(kv => kv.Value).FirstOrDefault();
                            var inside = FS.Children(s).Select(Path.GetFileName).Where(n => !n.StartsWith(".")).Take(3).ToList();
                            string what = inside.Count == 0 ? L.T("খালি", "empty") : string.Join(", ", inside);
                            if (owner != null)
                            {
                                string when = owner.Last.HasValue ? owner.Last.Value.ToString("d MMM yyyy") : "?";
                                items.Add(new ClaudeItem { Path = s, Kind = ClaudeItem.ItemKind.Session,
                                    Title = owner.Title == "" ? L.T("নাম ছাড়া session", "Untitled session") : owner.Title,
                                    Detail = L.T("এই session এখনো আছে (শেষ কাজ " + when + ")" + (owner.Archived ? ", archived" : "") + " — মুছলে এর ফাইল হারাবে। কাজ শেষ হলে Claude app থেকে session টাই delete করুন।",
                                                 "This session still exists (last used " + when + ")" + (owner.Archived ? ", archived" : "") + " — deleting loses its files. When you're done, delete the session itself in the Claude app.") + "  ·  " + what,
                                    Size = FS.Size(s) });
                            }
                            else
                                items.Add(new ClaudeItem { Path = s, Kind = ClaudeItem.ItemKind.Leftover, Title = what,
                                    Detail = L.T("এই folder এর session আর নেই — মুছে ফেলা নিরাপদ।", "Its session is gone — safe to delete."), Size = FS.Size(s) });
                        }

                // 2. Browser caches and logs — Claude rebuilds them
                foreach (var n in CacheNames.Concat(new[] { "logs" }))
                {
                    string p = Path.Combine(root, n);
                    if (!Directory.Exists(p)) continue;
                    long size = FS.Size(p);
                    if (size < 1000000) continue;
                    bool logs = n == "logs";
                    items.Add(new ClaudeItem { Path = p, Kind = ClaudeItem.ItemKind.Cache, Title = logs ? "Claude logs" : "Claude " + n, Size = size,
                        Detail = logs ? L.T("পুরনো log ফাইল — মুছলে কোন সমস্যা নেই।", "Old log files — safe to delete.")
                                      : L.T("অস্থায়ী cache — Claude নিজেই আবার বানিয়ে নেয়। Claude বন্ধ থাকলে মোছা যায়।", "Temporary cache — Claude rebuilds it. Can be cleared while Claude is closed.") });
                }

                // 3. For information only
                string vm = Path.Combine(root, "vm_bundles");
                if (Directory.Exists(vm))
                    items.Add(new ClaudeItem { Path = vm, Kind = ClaudeItem.ItemKind.Info, Title = L.T("Claude এর virtual computer", "Claude's virtual computer"), Size = FS.Size(vm),
                        Detail = L.T("Claude এর কাজ চালানোর জন্য দরকার — মোছা যাবে না (মুছলেও Claude আবার download করে নেয়)।", "Claude needs this to run tasks — not deletable (Claude would just download it again).") });
            }
            return items.OrderBy(i => (int)(i.Kind == ClaudeItem.ItemKind.Leftover ? 0 : i.Kind == ClaudeItem.ItemKind.Cache ? 1 : i.Kind == ClaudeItem.ItemKind.Session ? 2 : 3))
                        .ThenByDescending(i => i.Size).ToList();
        }

        /// Deletes for good (not to the Recycle Bin): folders are removed, caches are emptied.
        public static void Clean(IEnumerable<ClaudeItem> items)
        {
            foreach (var i in items)
            {
                if (i.Kind == ClaudeItem.ItemKind.Info) continue;
                if (i.Kind == ClaudeItem.ItemKind.Cache) { foreach (var c in FS.Children(i.Path)) FS.Nuke(c); }
                else FS.Nuke(i.Path);
            }
            Settings.SetDate("ClaudeLastClean", DateTime.Now);
        }
    }

    class ClaudeModel
    {
        public List<ClaudeItem> Items = new List<ClaudeItem>();
        public HashSet<string> Picked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public bool Scanning, Loaded, Running;
        public string Message;

        public bool Usable(ClaudeItem i) { return i.Kind != ClaudeItem.ItemKind.Info && !(i.Kind == ClaudeItem.ItemKind.Cache && Running); }
        public List<ClaudeItem> PickedItems { get { return Items.Where(i => Picked.Contains(i.Path) && Usable(i)).ToList(); } }

        public void Scan()
        {
            if (Scanning) return;
            Scanning = true; Running = ClaudeFiles.ClaudeRunning; App.Invalidate();
            Bg.Run(() => ClaudeFiles.Scan(), found =>
            {
                Items = found ?? new List<ClaudeItem>();
                Picked = new HashSet<string>(Items.Where(i => i.Safe && Usable(i)).Select(i => i.Path), StringComparer.OrdinalIgnoreCase);
                Scanning = false; Loaded = true;
                App.Invalidate();
            });
        }

        public void Clean()
        {
            var list = PickedItems;
            if (list.Count == 0) return;
            long size = list.Sum(i => i.Size);
            int risky = list.Count(i => i.Kind == ClaudeItem.ItemKind.Session);
            string text = string.Join("\n", list.Take(12).Select(i => "• " + i.Title + " — " + FS.Pretty(i.Size)));
            if (risky > 0) text += "\n\n" + L.T("⚠️ " + risky + " টি folder এখনো একটা session এর — ওই session এর ফাইল চিরতরে মুছে যাবে।", "⚠️ " + risky + " folder(s) still belong to a session — that session's files are deleted for good.");
            text += "\n\n" + L.T("এগুলো Recycle Bin এ যাবে না, সরাসরি মুছে যাবে।", "These are deleted directly, not moved to the Recycle Bin.");
            if (!Dialogs.Confirm(L.T(FS.Pretty(size) + " মুছে ফেলবেন?", "Delete " + FS.Pretty(size) + "?"), text, L.T("মুছে ফেলুন", "Delete"), true)) return;
            Scanning = true; App.Invalidate();
            Bg.Run(() => ClaudeFiles.Clean(list), () =>
            {
                Scanning = false;
                Message = L.T("✅ " + FS.Pretty(size) + " খালি হয়েছে", "✅ Freed " + FS.Pretty(size));
                Scan();
            });
        }
    }

    class ClaudePage : Page
    {
        static readonly ClaudeModel M = new ClaudeModel();
        readonly ContentControl head = Views.Holder(), body = Views.Holder(), foot = Views.Holder();
        readonly ScrollList list = new ScrollList();

        public ClaudePage()
        {
            var g = UI.Rows(body, head, body, foot);
            body.Margin = new Thickness(0, 12, 0, 10); g.Margin = new Thickness(16);
            Root = g;
        }

        public override void Shown() { M.Message = null; M.Scan(); }

        public override void Refresh()
        {
            long total = M.Items.Where(i => i.Kind != ClaudeItem.ItemKind.Info).Sum(i => i.Size);
            var refresh = UI.IconButton(Glyph.Refresh, () => { M.Message = null; M.Scan(); }, L.T("আবার খুঁজুন", "Scan again"));
            refresh.IsEnabled = !M.Scanning;
            var top = UI.V(
                UI.Dock(new Border(), new FrameworkElement[] { UI.Text(L.T("Claude পরিষ্কার", "Claude cleanup"), 14, null, true, false) },
                    new FrameworkElement[] { UI.Text(L.T("মোট " + FS.Pretty(total), FS.Pretty(total) + " in total"), 13, Theme.Sub, false, false).M(0, 0, 10, 0), refresh }),
                UI.Text(L.T("Claude app এর যে ফাইল আর দরকার নেই সেগুলো এখানে দেখায়। প্রতিদিন একবার খুলে \"মুছে ফেলুন\" চাপলেই হবে।",
                            "Shows the Claude app files you no longer need. Open it once a day and press Delete."), 12, Theme.Sub).M(0, 4, 0, 0));
            if (M.Running)
                top.Children.Add(UI.Text(L.T("Claude খোলা আছে, তাই cache মোছা যাবে না। পুরনো folder গুলো এখনই মোছা যাবে। cache মুছতে Claude বন্ধ করে আবার খুঁজুন।",
                                             "Claude is open, so its caches can't be cleared. Old folders can be deleted now. To clear caches, quit Claude and scan again."), 12, Theme.B(Theme.Amber)).M(0, 6, 0, 0));
            DateTime last;
            if (Settings.GetDate("ClaudeLastClean", out last))
                top.Children.Add(UI.Text(L.T("শেষ পরিষ্কার: ", "Last cleaned: ") + last.ToString("d MMM yyyy, HH:mm"), 11, Theme.Sub).M(0, 4, 0, 0));
            head.Content = UI.Card(top);

            if (!M.Loaded) body.Content = UI.Busy(L.T("Claude এর ফাইল খোঁজা হচ্ছে…", "Looking at Claude's files…"));
            else if (M.Items.Count == 0) body.Content = UI.Center(UI.Text(L.T("এই PC তে Claude app এর কোনো ফাইল পাওয়া যায়নি", "No Claude app files found on this PC"), 13, Theme.Sub));
            else
            {
                list.Clear();
                AddGroup(L.T("মুছে ফেলা নিরাপদ", "Safe to delete"), M.Items.Where(i => i.Safe));
                AddGroup(L.T("এখনো ব্যবহার হচ্ছে — সাবধানে", "Still in use — careful"), M.Items.Where(i => i.Kind == ClaudeItem.ItemKind.Session));
                AddGroup(L.T("শুধু জানার জন্য", "For your information"), M.Items.Where(i => i.Kind == ClaudeItem.ItemKind.Info));
                body.Content = list.Take();
            }

            var sel = M.PickedItems;
            long selSize = sel.Sum(i => i.Size);
            long safe = M.Items.Where(i => i.Safe && M.Usable(i)).Sum(i => i.Size);
            var left = M.Message != null ? UI.Text(M.Message, 13, Theme.Safe, true, false)
                                         : UI.Text(L.T("নিরাপদে খালি করা যাবে: " + FS.Pretty(safe), "Safe to free: " + FS.Pretty(safe)), 12, Theme.Sub, false, false);
            var go = UI.Button(L.T("মুছে ফেলুন (" + FS.Pretty(selSize) + ")", "Delete (" + FS.Pretty(selSize) + ")"), () => M.Clean(), Theme.Teal, Glyph.Trash);
            go.IsEnabled = sel.Count > 0 && !M.Scanning;
            foot.Content = UI.Dock(new Border(), new FrameworkElement[] { left }, new FrameworkElement[] { go });
        }

        void AddGroup(string title, IEnumerable<ClaudeItem> items)
        {
            var rows = items.ToList();
            if (rows.Count == 0) return;
            list.Add(UI.Text(title, 12, Theme.Sub, true, false).M(4, list.Count == 0 ? 0 : 14, 0, 6));
            foreach (var item in rows)
            {
                var i = item;
                bool usable = M.Usable(i);
                var tint = i.Kind == ClaudeItem.ItemKind.Info ? Theme.Sub : i.Safe ? Theme.Safe : Theme.Risk;
                FrameworkElement mark;
                if (i.Kind == ClaudeItem.ItemKind.Info) mark = UI.Icon(Glyph.Lock, 13, Theme.Sub).W(18);
                else
                {
                    var c = UI.Check(M.Picked.Contains(i.Path), on => { if (on) M.Picked.Add(i.Path); else M.Picked.Remove(i.Path); App.Invalidate(); });
                    c.IsEnabled = usable; mark = c;
                }
                var row = UI.Dock(UI.V(UI.Text(i.Title, 13, null, false, false), UI.Text(i.Detail, 12, Theme.Sub)).M(10, 0, 10, 0),
                    new FrameworkElement[] { mark, UI.Dot(tint).M(10, 0, 0, 0) },
                    new FrameworkElement[] { UI.Text(FS.Pretty(i.Size), 13, null, true, false).M(0, 0, 10, 0),
                                             UI.IconButton(Glyph.Folder, () => Shell.Reveal(i.Path), L.T("Explorer এ দেখুন", "Show in Explorer")) });
                var r = ScrollList.Row(row);
                if (!usable && i.Kind != ClaudeItem.ItemKind.Info) r.Opacity = 0.5;
                list.Add(r);
            }
        }
    }
}
