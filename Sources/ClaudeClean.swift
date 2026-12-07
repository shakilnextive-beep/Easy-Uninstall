import SwiftUI
import AppKit

// MARK: - Claude cleanup
// Finds Claude desktop files that are no longer needed:
//  • leftover session folders (the app's "No folder" workspaces whose session is gone)
//  • Claude's browser caches (rebuilt automatically; only while Claude is closed)
//  • logs
// Folders that still belong to a session are shown too (red), so the user sees where space goes.

struct ClaudeItem: Identifiable {
    enum Kind { case leftover, session, cache, info }
    var id: String { url.path }
    let url: URL
    let kind: Kind
    let title: String
    let detail: String
    let size: Int64
    let date: Date?
    var safe: Bool { kind == .leftover || kind == .cache }
}

enum ClaudeFiles {
    static let bundleID = "com.anthropic.claudefordesktop"
    static let base = FS.home.appendingPathComponent("Library/Application Support/Claude")
    static let cacheNames = ["Cache", "Code Cache", "GPUCache", "GraphiteDawnCache", "DawnGraphiteCache",
                             "DawnWebGPUCache", "Shared Dictionary"]

    static var claudeRunning: Bool {
        !NSRunningApplication.runningApplications(withBundleIdentifier: bundleID).isEmpty
    }

    struct SessionInfo { let title: String; let last: Date?; let archived: Bool }

    /// Every folder a live (not deleted) Claude session points to.
    static func sessions() -> [String: SessionInfo] {
        var out: [String: SessionInfo] = [:]
        let root = base.appendingPathComponent("claude-code-sessions")
        guard let en = FS.fm.enumerator(at: root, includingPropertiesForKeys: nil, options: [.skipsHiddenFiles]) else { return out }
        for case let f as URL in en {
            let name = f.lastPathComponent
            if name.hasPrefix("deleted_") { en.skipDescendants(); continue }
            guard f.pathExtension == "json",
                  let d = try? Data(contentsOf: f),
                  let j = try? JSONSerialization.jsonObject(with: d) as? [String: Any] else { continue }
            let title = j["title"] as? String ?? ""
            let last = (j["lastActivityAt"] as? Double).map { Date(timeIntervalSince1970: $0 / 1000) }
            let info = SessionInfo(title: title, last: last, archived: j["isArchived"] as? Bool ?? false)
            for key in ["cwd", "originCwd"] {
                if let p = j[key] as? String, !p.isEmpty { out[p] = info }
            }
        }
        return out
    }

    static func scan() -> [ClaudeItem] {
        var items: [ClaudeItem] = []
        let live = sessions()
        let df = DateFormatter(); df.dateStyle = .medium; df.timeStyle = .none

        // 1. Workspaces the app made for "No folder" sessions: scratch-workspaces/<org>/<user>/scratch-*
        let ws = base.appendingPathComponent("scratch-workspaces")
        for org in (try? FS.fm.contentsOfDirectory(at: ws, includingPropertiesForKeys: nil, options: .skipsHiddenFiles)) ?? [] {
            for user in (try? FS.fm.contentsOfDirectory(at: org, includingPropertiesForKeys: nil, options: .skipsHiddenFiles)) ?? [] {
                for s in (try? FS.fm.contentsOfDirectory(at: user, includingPropertiesForKeys: [.contentModificationDateKey], options: .skipsHiddenFiles)) ?? []
                where s.lastPathComponent.hasPrefix("scratch-") {
                    let p = s.path
                    let owner = live.first { $0.key == p || $0.key.hasPrefix(p + "/") }?.value
                    let mod = (try? s.resourceValues(forKeys: [.contentModificationDateKey]))?.contentModificationDate
                    let inside = ((try? FS.fm.contentsOfDirectory(atPath: p)) ?? []).filter { !$0.hasPrefix(".") }
                    let what = inside.isEmpty ? L("খালি", "empty") : inside.prefix(3).joined(separator: ", ")
                    if let o = owner {
                        let t = o.title.isEmpty ? L("নাম ছাড়া session", "Untitled session") : o.title
                        let when = o.last.map { df.string(from: $0) } ?? "?"
                        items.append(ClaudeItem(url: s, kind: .session, title: t,
                            detail: L("এই session এখনো আছে (শেষ কাজ \(when))\(o.archived ? ", archived" : "") — মুছলে এর ফাইল হারাবে। কাজ শেষ হলে Claude app থেকে session টাই delete করুন।",
                                      "This session still exists (last used \(when))\(o.archived ? ", archived" : "") — deleting loses its files. When you're done, delete the session itself in the Claude app.") + "  •  " + what,
                            size: FS.size(of: s), date: o.last ?? mod))
                    } else {
                        items.append(ClaudeItem(url: s, kind: .leftover, title: what,
                            detail: L("এই folder এর session আর নেই — মুছে ফেলা নিরাপদ।", "Its session is gone — safe to delete."),
                            size: FS.size(of: s), date: mod))
                    }
                }
            }
        }

        // 2. Browser caches — Claude rebuilds them
        for n in cacheNames {
            let u = base.appendingPathComponent(n)
            guard FS.fm.fileExists(atPath: u.path) else { continue }
            let sz = FS.size(of: u)
            if sz < 1_000_000 { continue }
            items.append(ClaudeItem(url: u, kind: .cache, title: "Claude \(n)",
                detail: L("অস্থায়ী cache — Claude নিজেই আবার বানিয়ে নেয়। Claude বন্ধ থাকলে মোছা যায়।", "Temporary cache — Claude rebuilds it. Can be cleared while Claude is closed."),
                size: sz, date: nil))
        }
        let logs = FS.home.appendingPathComponent("Library/Logs/Claude")
        if FS.fm.fileExists(atPath: logs.path), FS.size(of: logs) > 1_000_000 {
            items.append(ClaudeItem(url: logs, kind: .cache, title: "Claude logs",
                detail: L("পুরনো log ফাইল — মুছলে কোন সমস্যা নেই।", "Old log files — safe to delete."), size: FS.size(of: logs), date: nil))
        }

        // 3. For information only
        let vm = base.appendingPathComponent("vm_bundles")
        if FS.fm.fileExists(atPath: vm.path) {
            items.append(ClaudeItem(url: vm, kind: .info, title: L("Claude এর virtual computer", "Claude's virtual computer"),
                detail: L("Claude এর কাজ চালানোর জন্য দরকার — মোছা যাবে না (মুছলেও Claude আবার download করে নেয়)।", "Claude needs this to run tasks — not deletable (Claude would just download it again)."),
                size: FS.size(of: vm), date: nil))
        }
        let order: [ClaudeItem.Kind: Int] = [.leftover: 0, .cache: 1, .session: 2, .info: 3]
        return items.sorted { (order[$0.kind]!, -$0.size) < (order[$1.kind]!, -$1.size) }
    }

    static func clean(_ items: [ClaudeItem]) {
        for i in items {
            switch i.kind {
            case .leftover, .session: try? FS.fm.removeItem(at: i.url)
            case .cache:
                Actions.deleteContents(of: [i.url])   // keep the folder itself, empty what's inside
            case .info: break
            }
        }
        UserDefaults.standard.set(Date(), forKey: "claudeLastClean")
    }
}

final class ClaudeCleanModel: ObservableObject {
    @Published var items: [ClaudeItem] = []
    @Published var picked: Set<String> = []
    @Published var scanning = false
    @Published var running = ClaudeFiles.claudeRunning
    @Published var message: String?

    var total: Int64 { items.filter { $0.kind != .info }.reduce(0) { $0 + $1.size } }
    var safeTotal: Int64 { items.filter { usable($0) && $0.safe }.reduce(0) { $0 + $1.size } }
    var pickedItems: [ClaudeItem] { items.filter { picked.contains($0.id) && usable($0) } }

    func usable(_ i: ClaudeItem) -> Bool {
        switch i.kind {
        case .info: return false
        case .cache: return !running
        default: return true
        }
    }

    func scan() {
        if scanning { return }
        scanning = true; running = ClaudeFiles.claudeRunning
        DispatchQueue.global(qos: .userInitiated).async {
            let found = ClaudeFiles.scan()
            DispatchQueue.main.async {
                self.items = found
                // safe items are ticked by default, session folders never are
                self.picked = Set(found.filter { $0.safe && self.usable($0) }.map(\.id))
                self.scanning = false
            }
        }
    }

    func clean() {
        let list = pickedItems
        guard !list.isEmpty else { return }
        let size = list.reduce(0) { $0 + $1.size }
        let risky = list.filter { $0.kind == .session }
        var text = list.map { "• \($0.title) — \(FS.pretty($0.size))" }.prefix(12).joined(separator: "\n")
        if risky.count > 0 {
            text += "\n\n" + L("⚠️ \(risky.count) টি folder এখনো একটা session এর — ওই session এর ফাইল চিরতরে মুছে যাবে।", "⚠️ \(risky.count) folder(s) still belong to a session — that session's files are deleted for good.")
        }
        text += "\n\n" + L("এগুলো Trash এ যাবে না, সরাসরি মুছে যাবে।", "These are deleted directly, not moved to the Trash.")
        guard Actions.confirm(L("\(FS.pretty(size)) মুছে ফেলবেন?", "Delete \(FS.pretty(size))?"), text, ok: L("মুছে ফেলুন", "Delete")) else { return }
        scanning = true
        DispatchQueue.global(qos: .userInitiated).async {
            ClaudeFiles.clean(list)
            DispatchQueue.main.async {
                self.scanning = false
                self.message = L("✅ \(FS.pretty(size)) খালি হয়েছে", "✅ Freed \(FS.pretty(size))")
                self.scan()
            }
        }
    }
}

struct ClaudeCleanView: View {
    @ObservedObject var m: ClaudeCleanModel

    var body: some View {
        VStack(spacing: 12) {
            header
            if m.scanning && m.items.isEmpty {
                Spacer(); ProgressView(L("Claude এর ফাইল খোঁজা হচ্ছে…", "Looking at Claude's files…")); Spacer()
            } else {
                List {
                    section(L("মুছে ফেলা নিরাপদ", "Safe to delete"), m.items.filter { $0.safe })
                    section(L("এখনো ব্যবহার হচ্ছে — সাবধানে", "Still in use — careful"), m.items.filter { $0.kind == .session })
                    section(L("শুধু জানার জন্য", "For your information"), m.items.filter { $0.kind == .info })
                }
                .listStyle(.inset)
            }
            footer
        }
        .padding(14)
        .onAppear { m.message = nil; m.scan() }
    }

    private var header: some View {
        VStack(alignment: .leading, spacing: 6) {
            HStack(alignment: .firstTextBaseline) {
                Text(L("Claude পরিষ্কার", "Claude cleanup")).font(.headline)
                Spacer()
                Text(L("মোট \(FS.pretty(m.total))", "\(FS.pretty(m.total)) in total")).foregroundStyle(.secondary)
                Button { m.message = nil; m.scan() } label: { Image(systemName: "arrow.clockwise") }
                    .help(L("আবার খুঁজুন", "Scan again")).disabled(m.scanning)
            }
            Text(L("Claude app এর যে ফাইল আর দরকার নেই সেগুলো এখানে দেখায়। প্রতিদিন একবার খুলে \"মুছে ফেলুন\" চাপলেই হবে।",
                   "Shows the Claude app files you no longer need. Open it once a day and press Delete."))
                .font(.caption).foregroundStyle(.secondary)
            if m.running {
                Label(L("Claude খোলা আছে, তাই cache মোছা যাবে না। পুরনো folder গুলো এখনই মোছা যাবে। cache মুছতে Claude বন্ধ করে আবার খুঁজুন।",
                        "Claude is open, so its caches can't be cleared. Old folders can be deleted now. To clear caches, quit Claude and scan again."),
                      systemImage: "info.circle").font(.caption).foregroundStyle(.orange)
            }
            if let last = UserDefaults.standard.object(forKey: "claudeLastClean") as? Date {
                Text(L("শেষ পরিষ্কার: ", "Last cleaned: ") + last.formatted(date: .abbreviated, time: .shortened))
                    .font(.caption2).foregroundStyle(.secondary)
            }
        }
        .padding(14)
        .background(Palette.tile, in: RoundedRectangle(cornerRadius: 12))
    }

    @ViewBuilder private func section(_ title: String, _ list: [ClaudeItem]) -> some View {
        if !list.isEmpty {
            SwiftUI.Section(title) { ForEach(list) { row($0) } }
        }
    }

    private func row(_ i: ClaudeItem) -> some View {
        let tint: Color = i.kind == .info ? .secondary : i.safe ? .green : .red
        let usable = m.usable(i)
        return HStack(spacing: 10) {
            if i.kind == .info {
                Image(systemName: "lock.fill").foregroundStyle(.secondary).frame(width: 16)
            } else {
                Toggle("", isOn: Binding(get: { m.picked.contains(i.id) }, set: { on in
                    if on { m.picked.insert(i.id) } else { m.picked.remove(i.id) }
                })).labelsHidden().disabled(!usable)
            }
            Circle().fill(tint).frame(width: 8, height: 8)
            VStack(alignment: .leading, spacing: 2) {
                Text(i.title).lineLimit(1)
                Text(i.detail).font(.caption).foregroundStyle(.secondary).lineLimit(2)
            }
            Spacer()
            Text(FS.pretty(i.size)).font(.callout.bold()).monospacedDigit()
            Button { Actions.reveal(i.url) } label: { Image(systemName: "magnifyingglass") }
                .buttonStyle(.borderless).help(L("Finder এ দেখুন", "Show in Finder"))
        }
        .opacity(usable || i.kind == .info ? 1 : 0.5)
        .padding(.vertical, 3)
    }

    private var footer: some View {
        HStack {
            if let msg = m.message { Text(msg).font(.callout).foregroundStyle(.green) }
            else {
                Text(L("নিরাপদে খালি করা যাবে: \(FS.pretty(m.safeTotal))", "Safe to free: \(FS.pretty(m.safeTotal))"))
                    .font(.caption).foregroundStyle(.secondary)
            }
            Spacer()
            let sel = m.pickedItems
            Button { m.clean() } label: {
                Label(L("মুছে ফেলুন (\(FS.pretty(sel.reduce(0) { $0 + $1.size })))", "Delete (\(FS.pretty(sel.reduce(0) { $0 + $1.size })))"), systemImage: "trash")
            }
            .tint(.green).disabled(sel.isEmpty || m.scanning)
        }
    }
}
