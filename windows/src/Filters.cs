// "Duplicate" and "Recently installed" views of the app list (same idea as the Mac app).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EasyUninstall
{
    enum AppFilter { All, Duplicates, Recent }

    static class AppFilters
    {
        public const int RecentDays = 30;

        /// The program's name without year, version and bitness: "Adobe Photoshop 2026" -> "adobe photoshop".
        public static string BaseName(InstalledApp a)
        {
            string n = a.Name.ToLowerInvariant();
            n = Regex.Replace(n, @"\([^)]*\)", " ");
            n = Regex.Replace(n, @"\b(19|20)\d{2}\b", " ");
            n = Regex.Replace(n, @"\bv?\d+(\.\d+)+\S*", " ");
            n = Regex.Replace(n, @"\b(x64|x86|64-bit|32-bit|amd64|arm64)\b", " ");
            n = Regex.Replace(n, @"[\s\-_]+", " ").Trim();
            return n;
        }

        /// Programs installed more than once (e.g. two versions of the same app), newest version first in each group.
        public static List<InstalledApp> Duplicates(List<InstalledApp> apps)
        {
            return apps.Where(a => !a.IsProtected)
                .GroupBy(BaseName)
                .Where(g => g.Key.Length >= 3 && g.Count() > 1)
                .OrderBy(g => g.Key)
                .SelectMany(g => g.OrderByDescending(a => a.Name, StringComparer.OrdinalIgnoreCase).ThenByDescending(a => a.Version, VersionCompare.Instance))
                .ToList();
        }

        /// Programs installed in the last 30 days, newest first.
        public static List<InstalledApp> Recent(List<InstalledApp> apps)
        {
            var since = DateTime.Today.AddDays(-RecentDays);
            return apps.Where(a => a.Installed.HasValue && a.Installed.Value >= since)
                .OrderByDescending(a => a.Installed.Value).ToList();
        }

        /// In the Duplicate view: is this the newest copy of its group?
        public static bool IsNewest(InstalledApp a, List<InstalledApp> duplicates)
        {
            string b = BaseName(a);
            return duplicates.FirstOrDefault(x => BaseName(x) == b) == a;
        }
    }

    class VersionCompare : IComparer<string>
    {
        public static readonly VersionCompare Instance = new VersionCompare();
        public int Compare(string x, string y)
        {
            var a = Regex.Matches(x ?? "", @"\d+").Cast<Match>().Select(m => { long v; long.TryParse(m.Value, out v); return v; }).ToList();
            var b = Regex.Matches(y ?? "", @"\d+").Cast<Match>().Select(m => { long v; long.TryParse(m.Value, out v); return v; }).ToList();
            for (int i = 0; i < Math.Max(a.Count, b.Count); i++)
            {
                long p = i < a.Count ? a[i] : 0, q = i < b.Count ? b[i] : 0;
                if (p != q) return p.CompareTo(q);
            }
            return 0;
        }
    }
}
