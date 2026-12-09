<div align="center">

<img src="docs/logo.png" width="140" alt="Easy Uninstall logo">

# Easy Uninstall

**Uninstall apps completely, find out where your disk space went, and free it safely — in one click.**

**Software পুরোপুরি uninstall করুন, disk এর জায়গা কোথায় গেল দেখুন, আর নিরাপদে এক click এ জায়গা খালি করুন।**

[![Latest release](https://img.shields.io/github/v/release/shakilnextive-beep/Easy-Uninstall?label=latest&color=7F77DD)](https://github.com/shakilnextive-beep/Easy-Uninstall/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/shakilnextive-beep/Easy-Uninstall/total?color=1D9E75)](https://github.com/shakilnextive-beep/Easy-Uninstall/releases)
![macOS](https://img.shields.io/badge/macOS-13%2B-26215C)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4)
![Language](https://img.shields.io/badge/language-বাংলা%20%7C%20English-EF9F27)
[![License: MIT](https://img.shields.io/badge/license-MIT-B4B2A9)](LICENSE)

</div>

<p align="center">
  <img src="docs/screenshot-home-en.png" width="860" alt="Easy Uninstall home screen">
</p>

---

## ⬇️ Download

| Platform | Download | Status |
| --- | --- | --- |
| 🍎 **macOS** (Apple Silicon + Intel, macOS 13 or later) | [**Download for Mac**](https://github.com/shakilnextive-beep/Easy-Uninstall/releases/latest/download/Easy-Uninstall-mac.zip) | ✅ Available |
| 🪟 **Windows** (10 and 11, 64-bit) | [**Download for Windows**](https://github.com/shakilnextive-beep/Easy-Uninstall/releases/download/v1.4.0/Easy-Uninstall-windows.zip) | ✅ Available — new! |

> 🎉 **Easy Uninstall is now on Windows too!** / **Easy Uninstall এখন Windows এও পাওয়া যাচ্ছে!**
>
> All versions: [Releases page](https://github.com/shakilnextive-beep/Easy-Uninstall/releases)

### Install on Windows

1. Download **Easy-Uninstall-windows.zip**, right-click it and choose **Extract All**.
2. Double-click **Easy Uninstall.exe**. There is nothing to install — keep the file anywhere you like (Desktop, Documents…).
3. The first time, Windows may show a blue box saying *Windows protected your PC*, because the app is free and not sold through the Microsoft Store. Click **More info**, then **Run anyway**.
4. When you remove a program or a protected file, Windows may ask *Do you want to allow this app to make changes?* — click **Yes**.

### Windows এ কিভাবে চালাবেন

1. **Easy-Uninstall-windows.zip** download করে right-click → **Extract All** দিন।
2. **Easy Uninstall.exe** তে double-click করুন। কিছু install করতে হয় না — ফাইলটা যেখানে খুশি রাখুন।
3. প্রথমবার Windows নীল box এ *Windows protected your PC* দেখাতে পারে, কারণ app টি free, Microsoft Store এর বাইরে থেকে দেওয়া হচ্ছে। **More info** চেপে **Run anyway** দিন।
4. কোন software বা protected ফাইল মুছার সময় Windows অনুমতি চাইলে **Yes** দিন।

### Install on Mac

1. Download **Easy-Uninstall-mac.zip** and double-click it to unzip.
2. Drag **Easy Uninstall.app** into your **Applications** folder.
3. Open it. The first time, macOS may say it *can't verify the developer*, because the app is free and not sold through the App Store:
   - Open **System Settings → Privacy & Security**, scroll down and click **Open Anyway**.
   - Or run this once in Terminal:
     ```bash
     xattr -dr com.apple.quarantine "/Applications/Easy Uninstall.app"
     ```
4. When macOS asks to access Documents, Downloads or Desktop, click **Allow**. The app needs this to measure folder sizes.

### Mac এ কিভাবে install করবেন

1. **Easy-Uninstall-mac.zip** download করে double-click করুন।
2. **Easy Uninstall.app** কে **Applications** ফোল্ডারে টেনে নিন।
3. খুলুন। প্রথমবার macOS বলতে পারে *developer যাচাই করা যায়নি*, কারণ app টি free, App Store এর বাইরে থেকে দেওয়া হচ্ছে।
   - **System Settings → Privacy & Security** খুলুন, নিচে গিয়ে **Open Anyway** চাপুন।
   - অথবা Terminal এ উপরের command টা একবার চালান।
4. Documents, Downloads বা Desktop দেখার অনুমতি চাইলে **Allow** দিন। ফোল্ডারের size মাপতে এটা দরকার।

---

## ✨ Features

| | English | বাংলা |
| --- | --- | --- |
| 🗑️ | **Uninstall** — see all your apps in a grid or list, tick one or many, and remove them together — or just **drag an app from Finder onto the window or the Dock icon**. Use the **Duplicate** tab to find extra copies of the same app (old builds, backups, Downloads) and **Recently installed** to see what was added in the last 30 days. Choose *Only uninstall* (just the app) or *Full uninstall* (app + cache, preferences, logs and every leftover file). | **Uninstall** — সব app Grid বা List এ দেখুন, এক বা একাধিক app টিক দিয়ে একসাথে মুছুন — অথবা **Finder থেকে app টেনে এনে window বা Dock icon এ ছেড়ে দিন**। **Duplicate** tab এ একই app এর বাড়তি কপি (পুরনো build, backup, Downloads) আর **নতুন install** tab এ গত ৩০ দিনে install করা app দেখুন। *শুধু Uninstall* অথবা *Full Uninstall* (সব related ফাইল সহ) বেছে নিন। |
| 🖥️ | **Your Mac at a glance** — the home page shows a picture of your exact Mac model, its chip, memory and free space. | **এক নজরে আপনার Mac** — হোম পেজে আপনার Mac এর মডেলের ছবি, chip, RAM আর খালি জায়গা। |
| ✨ | **Smart Clean** — finds only what's safe to delete (caches, logs, old updates, installers, Trash), shows you the list, then cleans everything in one click. | **Smart Clean** — শুধু নিরাপদে মুছা যায় এমন ফাইল খুঁজে তালিকা দেখায়, তারপর এক click এ সব মুছে Trash ও খালি করে। |
| 📂 | **Where did my space go?** — browse folders sorted by size. | **জায়গা কোথায় গেল?** — কোন ফোল্ডার কত জায়গা নিচ্ছে দেখুন। |
| 🐘 | **Big files** — every file over 500 MB, each marked 🟢 safe or 🔴 careful with a plain explanation. | **বড় ফাইল** — 500 MB এর বড় সব ফাইল, প্রতিটায় 🟢 নিরাপদ / 🔴 সাবধান আর ব্যাখ্যা। |
| 🧹 | **Claude cleanup** — shows the Claude desktop app's leftover session folders, caches and logs, and deletes what is no longer needed in one click. Folders that still belong to a session are marked 🔴. | **Claude পরিষ্কার** — Claude app এর পুরনো session folder, cache আর log দেখায়, আর অদরকারি গুলো এক ক্লিকে মুছে দেয়। এখনো ব্যবহার হওয়া session এর folder 🔴 চিহ্ন দেওয়া থাকে। |
| 💡 | **Suggestions** — old app versions (e.g. Premiere 2026 + 2027), Adobe Media Cache, leftover folders, Time Machine snapshots. | **পরামর্শ** — পুরোনো version, Adobe Media Cache, অবশিষ্ট ফোল্ডার, snapshot। |
| 📦 | **Unused software** — apps you haven't opened in months, and background items you can turn off. | **অপ্রয়োজনীয় Software** — অনেকদিন খোলা হয়নি এমন app আর background এ চলা জিনিস বন্ধ করুন। |
| 🧠 | **RAM** — right on the home page: see which app uses how much memory and quit it, or press **Clean** to quit every safe app at once. | **RAM** — হোম পেজেই: কোন app কত RAM নিচ্ছে দেখুন ও বন্ধ করুন, অথবা **Clean** চেপে সব নিরাপদ app একসাথে বন্ধ করুন। |
| 🔄 | **One-click updates** — the app tells you when a new version is out and updates itself. | **এক click এ Update** — নতুন version আসলে app নিজেই জানাবে আর update করে নেবে। |
| 🌐 | **বাংলা and English** — switch any time from the sidebar. | **বাংলা ও English** — sidebar থেকে যেকোনো সময় বদলান। |

**Green and red everywhere:** 🟢 green means safe to remove; 🔴 red means it could cause problems, so check first.
**সবুজ মানে নিরাপদ, লাল মানে সাবধান।** Everything you uninstall goes to the Trash first, so you can get it back if needed.

---

## 📸 Screenshots

| Home (বাংলা) | Smart Clean |
| --- | --- |
| <img src="docs/screenshot-home-bn.png" alt="Home in Bangla"> | <img src="docs/screenshot-smart.png" alt="Smart Clean"> |
| **RAM** | **About and updates** |
| <img src="docs/screenshot-ram.png" alt="RAM"> | <img src="docs/screenshot-about.png" alt="About"> |

---

## 💬 Review and suggestions / মতামত ও পরামর্শ

Your feedback makes Easy Uninstall better. আপনার মতামত আমাকে জানান!

- 💬 **Review, ideas and suggestions:** [Discussions](https://github.com/shakilnextive-beep/Easy-Uninstall/discussions)
- 🐞 **Report a bug / সমস্যা জানান:** [New issue](https://github.com/shakilnextive-beep/Easy-Uninstall/issues/new/choose)
- ⭐ If you like it, give the project a star!

You can also open these from inside the app: **sidebar → About and updates**.

---

## 🛠️ Build from source

Needs only the Xcode Command Line Tools (`xcode-select --install`).

```bash
git clone https://github.com/shakilnextive-beep/Easy-Uninstall.git
cd Easy-Uninstall
./build.sh          # builds "Easy Uninstall.app"
./build.sh zip      # also makes dist/Easy-Uninstall-mac.zip for a release
```

### Windows

The Windows version lives in [`windows/`](windows). It is one small `.exe` with nothing to install: it uses the .NET Framework 4.8 that is already part of Windows 10 and 11, and it builds with the C# compiler that ships with Windows — no Visual Studio or SDK needed.

```bat
git clone https://github.com/shakilnextive-beep/Easy-Uninstall.git
cd Easy-Uninstall\windows
build.cmd          &:: builds dist\Easy Uninstall.exe
build.cmd zip      &:: also makes dist\Easy-Uninstall-windows.zip for a release
```

How it differs from the Mac app:

- **Uninstall** runs the program's own uninstaller (like Windows Settings does). **Full Uninstall** then finds what it left behind — program folder, AppData, shortcuts, registry settings — and removes what you tick. Files go to the Recycle Bin; registry settings are backed up first.
- **Several at once**: tick apps in the grid or list and they are uninstalled one after another (Windows runs only one uninstaller at a time), then all their leftovers are shown in one list.
- **Drag and drop**: drop a desktop shortcut, a program's `.exe` or its folder onto the window (or onto `Easy Uninstall.exe` itself) to open its uninstall window.
- **Home page** shows your PC's maker, model, processor and Windows version instead of a picture of the Mac.
- **Smart Clean** covers app and browser caches, old Temp files, crash dumps, developer caches, installers in Downloads and the Recycle Bin.
- **Runs in background** lists startup items and uses the same on/off switch as Task Manager.
- **Store and Windows apps** (under Unused software) lists the apps Windows installs by itself — Xbox, Clipchamp, Solitaire, Teams and so on — and the ones you added from the Microsoft Store, each marked safe or careful. Tick several and remove them together; anything removed can be installed again from the Store. The Store itself, codecs and system components are never listed.
- Dry runs from a terminal, nothing is deleted: `"Easy Uninstall.exe" --smart | more` (also `--apps`, `--scan "name"`, `--drop "path"`, `--store`, `--suggest`, `--big`, `--bloat`, `--ram`).

### Publishing a new version

1. Put the new version number in `VERSION` (for example `1.1.0`).
2. Run `./build.sh zip` on a Mac and `windows\build.cmd zip` on Windows.
3. Create a GitHub release tagged `v1.1.0` and attach `dist/Easy-Uninstall-mac.zip` and `windows/dist/Easy-Uninstall-windows.zip`. Keep the file names exactly the same — each app finds its own update by that name.

```bash
gh release create v1.1.0 dist/Easy-Uninstall-mac.zip --title "Easy Uninstall 1.1.0" --notes "What's new…"
```

Everyone's app checks the latest release on launch and offers a one-click update.

---

## 👤 Creator

<table>
  <tr>
    <td><img src="docs/logo.png" width="64" alt=""></td>
    <td>
      <b>Md. Shakil</b><br>
      ✉️ <a href="mailto:shakil.nextive@gmail.com">shakil.nextive@gmail.com</a>
    </td>
  </tr>
</table>

Released under the [MIT License](LICENSE).
