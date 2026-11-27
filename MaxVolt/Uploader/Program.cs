// MaxVolt Workshop uploader.
//   MaxVolt.Uploader.exe            -> create/update the items in items.json as PRIVATE (only the owner sees them)
//   MaxVolt.Uploader.exe --dry      -> only convert the texts and print what would be sent (no Steam needed)
// Needs the Steam client running and logged in with an account that owns Esports Manager 2026.
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Steamworks;

static class Program
{
    // hub language code -> Steam API language name (Steam has no Croatian, Kazakh or Slovak: those players see English)
    static readonly (string code, string steam)[] Langs =
    {
        ("en", "english"), ("uk", "ukrainian"), ("ru", "russian"), ("fr", "french"), ("de", "german"), ("es", "spanish"),
        ("pl", "polish"), ("pt", "brazilian"), ("zh", "schinese"), ("sv", "swedish"), ("tr", "turkish"), ("nl", "dutch"),
        ("hu", "hungarian"), ("it", "italian"), ("ja", "japanese"), ("ko", "koreana"), ("ro", "romanian"),
    };

    static int Main(string[] args)
    {
        bool dry = args.Contains("--dry");
        // --files-only: new mod files + change note; titles, descriptions and the main image stay untouched
        // (any description change sends the item back to Steam's content check, which hides it for hours)
        bool filesOnly = args.Contains("--files-only");
        bool textsOnly = args.Contains("--texts"); // update titles/descriptions only: no files, preview, tags or gallery
        // --only hub,rewind -> send only these items (the others stay untouched on Steam)
        int oi = Array.IndexOf(args, "--only");
        var only = oi >= 0 && oi + 1 < args.Length ? new HashSet<string>(args[oi + 1].Split(',', StringSplitOptions.RemoveEmptyEntries)) : null;
        // --preview-only "<change note>" -> update only the main image of each item, nothing else
        int pi = Array.IndexOf(args, "--preview-only");
        string? previewOnly = pi >= 0 && pi + 1 < args.Length ? args[pi + 1] : null;
        // --langs uk,ru -> besides English, send only these languages (others stay as they are on Steam)
        int li = Array.IndexOf(args, "--langs");
        var langsOnly = li >= 0 && li + 1 < args.Length ? new HashSet<string>(args[li + 1].Split(',', StringSplitOptions.RemoveEmptyEntries)) : null;
        var cfgPath = Path.Combine(AppContext.BaseDirectory, "items.json");
        var cfg = JsonNode.Parse(File.ReadAllText(cfgPath))!;
        string root = cfg["root"]!.GetValue<string>();
        string idsPath = Path.Combine(root, cfg["idsFile"]!.GetValue<string>());
        var ids = File.Exists(idsPath) ? JsonSerializer.Deserialize<Dictionary<string, ulong>>(File.ReadAllText(idsPath))! : new();
        string changeNote = cfg["changeNote"]!.GetValue<string>();

        // Guard: no item goes to Steam unless EVERY Steam language has its own title and description.
        // An English title over a translated page lost players (2026-11-24). Override only with --allow-missing-langs.
        if (previewOnly == null && !filesOnly && !args.Contains("--allow-missing-langs"))
        {
            var problems = new List<string>();
            foreach (var item in cfg["items"]!.AsArray())
            {
                string key = item!["key"]!.GetValue<string>();
                if (only != null && !only.Contains(key)) continue;
                var pattern = Path.Combine(root, item["texts"]!.GetValue<string>());
                foreach (var (code, steam) in Langs)
                {
                    if (item["titles"]?[code] == null) problems.Add($"[{key}] no {code} title (\"titles\" in items.json)");
                    if (!File.Exists(pattern.Replace("{lang}", code))) problems.Add($"[{key}] no {code} description ({pattern.Replace("{lang}", code)})");
                }
            }
            if (problems.Count > 0)
            {
                Console.WriteLine("NOT UPLOADED: every Steam language needs its own title and description:");
                foreach (var p in problems) Console.WriteLine("  " + p);
                return 2;
            }
        }

        // --download <id>: fetch a Workshop item into steamapps\workshop without subscribing (for studying other mods)
        int di = Array.IndexOf(args, "--download");
        if (di >= 0 && di + 1 < args.Length)
        {
            if (!SteamAPI.Init()) { Console.WriteLine("Steam is not running or not logged in."); return 1; }
            var fid = new PublishedFileId_t(ulong.Parse(args[di + 1]));
            Console.WriteLine($"download {fid}: {SteamUGC.DownloadItem(fid, true)}");
            for (int t = 0; t < 600; t++)
            {
                SteamAPI.RunCallbacks();
                if (SteamUGC.GetItemInstallInfo(fid, out ulong size, out string folder, 1024, out _) &&
                    ((EItemState)SteamUGC.GetItemState(fid) & EItemState.k_EItemStateDownloading) == 0)
                {
                    Console.WriteLine($"installed: {folder} ({size / 1024} KB)");
                    SteamAPI.Shutdown();
                    return 0;
                }
                Thread.Sleep(500);
            }
            Console.WriteLine("timeout");
            SteamAPI.Shutdown();
            return 1;
        }

        if (!dry)
        {
            if (!SteamAPI.Init()) { Console.WriteLine("Steam is not running or not logged in. Start Steam and try again."); return 1; }
            Console.WriteLine($"Steam user: {SteamFriends.GetPersonaName()}");
            if (args.Contains("--check"))
            {
                // read-only: proves the Steam API and the UGC interface work, changes nothing
                Console.WriteLine($"subscribed Workshop items for this game: {SteamUGC.GetNumSubscribedItems()}");
                SteamAPI.Shutdown();
                return 0;
            }
        }

        try
        {
            var created = new HashSet<string>();
            foreach (var item in cfg["items"]!.AsArray())
            {
                string key = item!["key"]!.GetValue<string>();
                if (only != null && !only.Contains(key)) continue;
                if (!ids.ContainsKey(key))
                {
                    created.Add(key);
                    if (previewOnly != null) continue; // never create items when only swapping images
                    if (dry) { ids[key] = 0; continue; }
                    ids[key] = Create();
                    File.WriteAllText(idsPath, JsonSerializer.Serialize(ids, new JsonSerializerOptions { WriteIndented = true }));
                    Console.WriteLine($"[{key}] created item {ids[key]}");
                }
            }

            foreach (var item in cfg["items"]!.AsArray())
            {
                string key = item!["key"]!.GetValue<string>();
                if (only != null && !only.Contains(key)) { Console.WriteLine($"[{key}] skipped (--only)"); continue; }
                if (!ids.ContainsKey(key)) { Console.WriteLine($"[{key}] skipped: no item yet"); continue; }
                ulong id = ids[key];
                string title = item["title"]!.GetValue<string>();
                // optional per-language titles ("titles": {"uk": "...", ...}); the English "title" is the fallback
                string TitleFor(string code) => item["titles"]?[code]?.GetValue<string>() ?? title;
                string folder = Path.Combine(root, item["folder"]!.GetValue<string>());
                string preview = Path.Combine(root, item["preview"]!.GetValue<string>());
                string textsPattern = Path.Combine(root, item["texts"]!.GetValue<string>());
                var tags = item["tags"]!.AsArray().Select(t => t!.GetValue<string>()).ToList();

                // --preview-only "<change note>": replace only the main image; files, texts, tags, gallery and visibility stay as they are
                if (previewOnly != null)
                {
                    if (created.Contains(key) || !File.Exists(preview)) { Console.WriteLine($"[{key}] preview-only skipped: {(File.Exists(preview) ? "item does not exist yet" : "no file " + preview)}"); continue; }
                    Console.WriteLine($"[{key}] {id}: ONLY preview <- {preview} ({new FileInfo(preview).Length / 1024} KB), change note \"{previewOnly}\"");
                    if (!dry)
                    {
                        var ph = SteamUGC.StartItemUpdate(SteamUtils.GetAppID(), new PublishedFileId_t(id));
                        SteamUGC.SetItemPreview(ph, preview);
                        Submit(ph, previewOnly, key + " preview");
                        Console.WriteLine($"[{key}] done: https://steamcommunity.com/sharedfiles/filedetails/?id={id}");
                    }
                    continue;
                }

                string Text(string code)
                {
                    var p = textsPattern.Replace("{lang}", code);
                    if (!File.Exists(p)) return null;
                    var md = File.ReadAllText(p);
                    foreach (var kv in ids) md = md.Replace("{" + kv.Key.ToUpperInvariant() + "_ID}", kv.Value.ToString());   // {HUB_ID}, {AUTOSPONSORS_ID}...
                    if (System.Text.RegularExpressions.Regex.IsMatch(md, @"\{[A-Z]+_ID\}")) { Console.WriteLine($"  {code}: a {{..._ID}} link has no published item"); Environment.Exit(2); }
                    return ToBBCode(md);
                }

                // 1) content, preview, tags, English text
                var en = Text("en") ?? throw new Exception($"no English text for {key}");
                Console.WriteLine($"[{key}] {id}: content {folder}");
                // --texts --langs without "en": leave the English page alone. Every description change sends the
                // item back to Steam's content check, which blocks further updates until it is done.
                bool skipEnglish = textsOnly && langsOnly != null && !langsOnly.Contains("en");
                if (dry) Console.WriteLine(skipEnglish ? "(english untouched)" : en);
                else if (!skipEnglish)
                {
                    var h = SteamUGC.StartItemUpdate(SteamUtils.GetAppID(), new PublishedFileId_t(id));
                    SteamUGC.SetItemUpdateLanguage(h, "english");
                    if (!filesOnly)
                    {
                        SteamUGC.SetItemTitle(h, TitleFor("en"));
                        SteamUGC.SetItemDescription(h, en);
                    }
                    if (!textsOnly)
                    {
                    SteamUGC.SetItemContent(h, folder);
                    if (filesOnly) { }
                    else if (File.Exists(preview)) SteamUGC.SetItemPreview(h, preview);
                    else Console.WriteLine($"[{key}] no preview image yet: {preview}");
                    SteamUGC.SetItemTags(h, tags);
                    // a new item starts private; an existing one keeps whatever visibility its owner gave it
                    if (created.Contains(key))
                        SteamUGC.SetItemVisibility(h, ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPrivate);
                    // gallery screenshots: only once per item, so re-running the uploader doesn't duplicate them
                    string galleryKey = key + ":gallery";
                    if (item["gallery"] is JsonArray gal && !ids.ContainsKey(galleryKey))
                    {
                        var files = gal.Select(g => Path.Combine(root, g!.GetValue<string>())).ToList();
                        var missing = files.Where(f => !File.Exists(f)).ToList();
                        if (missing.Count > 0) Console.WriteLine($"[{key}] gallery skipped, missing: {string.Join(", ", missing)}");
                        else
                        {
                            foreach (var gp in files) SteamUGC.AddItemPreviewFile(h, gp, EItemPreviewType.k_EItemPreviewType_Image);
                            ids[galleryKey] = 1;
                        }
                    }
                    }
                    string note = item["changeNote"]?.GetValue<string>() ?? changeNote;
                    Submit(h, textsOnly ? null : note, key + (textsOnly ? " english" : " english + files"));
                    File.WriteAllText(idsPath, JsonSerializer.Serialize(ids, new JsonSerializerOptions { WriteIndented = true }));
                }

                // 2) the other languages (text only)
                foreach (var (code, steam) in Langs.Skip(1))
                {
                    if (filesOnly) break;
                    if (langsOnly != null && !langsOnly.Contains(code)) continue;
                    var text = Text(code);
                    if (text == null) { Console.WriteLine($"[{key}] {steam}: no text, English will be shown"); continue; }
                    if (dry) { Console.WriteLine($"[{key}] {steam}: \"{TitleFor(code)}\", {text.Length} chars"); continue; }
                    var h = SteamUGC.StartItemUpdate(SteamUtils.GetAppID(), new PublishedFileId_t(id));
                    SteamUGC.SetItemUpdateLanguage(h, steam);
                    SteamUGC.SetItemTitle(h, TitleFor(code));
                    SteamUGC.SetItemDescription(h, text);
                    Submit(h, null, $"{key} {steam}");
                }

                // 3) required items (Steam offers to subscribe to them together with this one)
                if (item["requires"] is JsonArray req && !dry)
                    foreach (var r in req)
                        AddDependency(id, ids[r!.GetValue<string>()]);

                if (!dry) Console.WriteLine($"[{key}] done: https://steamcommunity.com/sharedfiles/filedetails/?id={id}{(created.Contains(key) ? "  (new, private)" : "")}");
            }
        }
        finally { if (!dry) SteamAPI.Shutdown(); }
        return 0;
    }

    static ulong Create()
    {
        CreateItemResult_t res = default; bool done = false, fail = false;
        var cr = CallResult<CreateItemResult_t>.Create((r, io) => { res = r; fail = io; done = true; });
        cr.Set(SteamUGC.CreateItem(SteamUtils.GetAppID(), EWorkshopFileType.k_EWorkshopFileTypeCommunity));
        Pump(ref done);
        if (fail || res.m_eResult != EResult.k_EResultOK) throw new Exception("CreateItem failed: " + res.m_eResult);
        if (res.m_bUserNeedsToAcceptWorkshopLegalAgreement)
            Console.WriteLine("Steam asks to accept the Workshop legal agreement once: https://steamcommunity.com/sharedfiles/workshoplegalagreement");
        return res.m_nPublishedFileId.m_PublishedFileId;
    }

    static void Submit(UGCUpdateHandle_t h, string note, string what)
    {
        SubmitItemUpdateResult_t res = default; bool done = false, fail = false;
        var cr = CallResult<SubmitItemUpdateResult_t>.Create((r, io) => { res = r; fail = io; done = true; });
        cr.Set(SteamUGC.SubmitItemUpdate(h, note));
        var last = DateTime.MinValue;
        while (!done)
        {
            SteamAPI.RunCallbacks();
            if ((DateTime.Now - last).TotalSeconds > 2)
            {
                last = DateTime.Now;
                var st = SteamUGC.GetItemUpdateProgress(h, out ulong sent, out ulong total);
                if (total > 0) Console.WriteLine($"  {what}: {st} {sent / 1048576}/{total / 1048576} MB");
            }
            Thread.Sleep(50);
        }
        if (fail || res.m_eResult != EResult.k_EResultOK) throw new Exception($"{what}: upload failed: {res.m_eResult}");
        Console.WriteLine($"  {what}: ok");
    }

    static void AddDependency(ulong parent, ulong child)
    {
        AddUGCDependencyResult_t res = default; bool done = false;
        var cr = CallResult<AddUGCDependencyResult_t>.Create((r, io) => { res = r; done = true; });
        cr.Set(SteamUGC.AddDependency(new PublishedFileId_t(parent), new PublishedFileId_t(child)));
        Pump(ref done);
        Console.WriteLine($"  required item {child}: {res.m_eResult}");
    }

    static void Pump(ref bool done)
    {
        var until = DateTime.Now.AddMinutes(2);
        while (!done && DateTime.Now < until) { SteamAPI.RunCallbacks(); Thread.Sleep(50); }
        if (!done) throw new Exception("Steam did not answer in time");
    }

    // The Markdown subset used in the store texts -> Steam BBCode.
    // Steam turns every newline into a visible line break, so headings and lists are written
    // without newlines inside them, and blocks are separated by exactly one blank line
    // (none after a heading: [h2] has its own spacing).
    static string ToBBCode(string md)
    {
        var blocks = Regex.Split(md.Replace("\r\n", "\n").Trim(), @"\n\s*\n");
        var sb = new System.Text.StringBuilder();
        bool afterHeading = true;
        foreach (var block in blocks)
        {
            var lines = block.Split('\n').Select(l => l.TrimEnd()).Where(l => l.Length > 0).ToList();
            if (lines.Count == 0) continue;
            string piece;
            bool heading = false;
            if (lines.Count == 1 && lines[0].StartsWith("## "))
            {
                piece = "[h2]" + Inline(lines[0][3..]) + "[/h2]";
                heading = true;
            }
            else if (Regex.IsMatch(lines[0], @"^(- |\d+\. )"))
            {
                bool ordered = Regex.IsMatch(lines[0], @"^\d+\. ");
                var li = new System.Text.StringBuilder(ordered ? "[olist]" : "[list]");
                foreach (var l in lines)
                {
                    var m = Regex.Match(l, @"^(?:- |\d+\. )(.*)$");
                    if (m.Success) li.Append("[*]" + Inline(m.Groups[1].Value));
                    else li.Append(l.StartsWith("[code]") ? l : " " + Inline(l)); // code or continuation of the item
                }
                li.Append(ordered ? "[/olist]" : "[/list]");
                piece = li.ToString();
            }
            else piece = string.Join("\n", lines.Select(Inline));

            if (sb.Length > 0) sb.Append(heading ? "\n" : afterHeading ? "" : "\n\n");
            sb.Append(piece);
            afterHeading = heading;
        }
        return sb.ToString();
    }

    static string Inline(string s) => Regex.Replace(
        Regex.Replace(s, @"\[([^\]]+)\]\((https?://[^)]+)\)", "[url=$2]$1[/url]"),
        @"\*\*(.+?)\*\*", "[b]$1[/b]");
}
