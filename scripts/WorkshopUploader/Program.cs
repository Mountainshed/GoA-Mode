// Updates the files of the existing God Mode Workshop items for Ground of Aces (app 2308690)
// without touching their title, description, preview, tags or visibility.
//   WorkshopUploader check  <repoDir> [mod ids...]   -> owner/title checks only, uploads nothing
//   WorkshopUploader upload <repoDir> <changeNoteFile> <mod ids...>
//   WorkshopUploader getdesc <outDir> [keys...]       -> saves each live description to <key>.txt
//   WorkshopUploader setdesc <inDir> <keys...>         -> sends only <key>.txt as the description
// Keys are the mod ids above plus "collection".
using Steamworks;
using Steamworks.Ugc;
using System.Text.Json;

const uint AppId = 2308690;

// mod id -> (Workshop item, folder relative to the repo)
var items = new Dictionary<string, (ulong Id, string Dir)>
{
    ["goa_god_mode"] = (3845024369, "mod"),
    ["goa_god_mode_instant_build"] = (3845039562, "mods/goa_god_mode_instant_build"),
    ["goa_god_mode_free_building"] = (3845040098, "mods/goa_god_mode_free_building"),
    ["goa_god_mode_fast_economy"] = (3845040907, "mods/goa_god_mode_fast_economy"),
    ["goa_god_mode_big_storage"] = (3845054137, "mods/goa_god_mode_big_storage"),
    ["goa_god_mode_no_degradation"] = (3845073813, "mods/goa_god_mode_no_degradation"),
    ["goa_god_mode_super_crew"] = (3845073976, "mods/goa_god_mode_super_crew"),
    ["goa_god_mode_super_aircraft"] = (3845074161, "mods/goa_god_mode_super_aircraft"),
    ["goa_god_mode_safe_base"] = (3845077711, "mods/goa_god_mode_safe_base"),
    ["goa_god_mode_easy_hq"] = (3845077890, "mods/goa_god_mode_easy_hq"),
    ["goa_god_mode_auto_upkeep"] = (3845078020, "mods/goa_god_mode_auto_upkeep"),
};

if (args.Length >= 2 && (args[0] == "getdesc" || args[0] == "setdesc"))
    return await Descriptions(args[0] == "setdesc", Path.GetFullPath(args[1]), args.Length > 2 ? args[2..] : items.Keys.Append("collection").ToArray());

if (args.Length < 2 || (args[0] != "check" && args[0] != "upload"))
{
    Console.Error.WriteLine("usage: check <repoDir> [mod ids] | upload <repoDir> <changeNoteFile> <mod ids>");
    return 2;
}
bool upload = args[0] == "upload";
string repo = Path.GetFullPath(args[1]);
string? note = null;
string[] ids;
if (upload)
{
    if (args.Length < 4) { Console.Error.WriteLine("upload needs a change note file and at least one mod id"); return 2; }
    note = File.ReadAllText(args[2]).Trim();
    ids = args[3..];
}
else ids = args.Length > 2 ? args[2..] : items.Keys.ToArray();

foreach (var id in ids)
    if (!items.ContainsKey(id)) { Console.Error.WriteLine($"unknown mod id {id}"); return 2; }

File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "steam_appid.txt"), AppId.ToString());
try { SteamClient.Init(AppId, true); }
catch (Exception e) { Console.Error.WriteLine("Steam init failed (is Steam running and signed in?): " + e.Message); return 1; }

int failures = 0;
try
{
    var me = SteamClient.SteamId;
    foreach (var id in ids)
    {
        var (itemId, rel) = items[id];
        string dir = Path.GetFullPath(Path.Combine(repo, rel));
        var cfg = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "config.json"))).RootElement;
        string name = cfg.GetProperty("Name").GetString()!;
        string version = cfg.GetProperty("Version").GetString()!;
        if (cfg.GetProperty("Id").GetString() != id) { Console.WriteLine($"FAIL {id}: config Id mismatch"); failures++; continue; }

        var item = await SteamUGC.QueryFileAsync(itemId);
        if (item is null) { Console.WriteLine($"FAIL {id}: item {itemId} not found"); failures++; continue; }
        var it = item.Value;
        bool owner = it.Owner.Id == me;
        bool titleOk = string.Equals(it.Title?.Trim(), name.Trim(), StringComparison.Ordinal);
        string vis = it.IsPublic ? "public" : it.IsFriendsOnly ? "friends" : it.IsPrivate ? "private" : "other";
        Console.WriteLine($"{(owner && titleOk ? "OK  " : "FAIL")} {id} -> {itemId} \"{it.Title}\" ({vis}, updated {it.Updated:yyyy-MM-dd HH:mm}) local {name} v{version}{(owner ? "" : " NOT OWNER")}{(titleOk ? "" : " TITLE MISMATCH")}");
        if (!owner || !titleOk) { failures++; continue; }

        if (!upload) continue;
        var result = await new Editor(itemId).WithContent(dir).WithChangeLog(note!).SubmitAsync();
        Console.WriteLine($"     upload: success={result.Success} result={result.Result} needsAgreement={result.NeedsWorkshopAgreement}");
        if (!result.Success) { failures++; break; }
    }
}
finally { SteamClient.Shutdown(); }
return failures == 0 ? 0 : 1;

async Task<int> Descriptions(bool set, string folder, string[] keys)
{
    const ulong CollectionId = 3845079062;
    var map = items.ToDictionary(k => k.Key, v => v.Value.Id);
    map["collection"] = CollectionId;
    foreach (var k in keys)
        if (!map.ContainsKey(k)) { Console.Error.WriteLine($"unknown key {k}"); return 2; }
    if (set && keys.Length == 0) { Console.Error.WriteLine("setdesc needs keys"); return 2; }
    Directory.CreateDirectory(folder);
    File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "steam_appid.txt"), AppId.ToString());
    try { SteamClient.Init(AppId, true); }
    catch (Exception e) { Console.Error.WriteLine("Steam init failed: " + e.Message); return 1; }
    int bad = 0;
    try
    {
        foreach (var k in keys)
        {
            var page = await Query.All.WithFileId(map[k]).WithLongDescription(true).GetPageAsync(1);
            var found = page?.Entries.Where(e => e.Id.Value == map[k]).ToList();
            if (found is null || found.Count == 0) { Console.WriteLine($"FAIL {k}: not found"); bad++; continue; }
            var it = found[0];
            if (it.Owner.Id != SteamClient.SteamId) { Console.WriteLine($"FAIL {k}: not owner"); bad++; continue; }
            string file = Path.Combine(folder, k + ".txt");
            if (!set)
            {
                File.WriteAllText(file, it.Description ?? "");
                Console.WriteLine($"saved {k} \"{it.Title}\" ({(it.Description ?? "").Length} chars)");
                continue;
            }
            string text = File.ReadAllText(file).Replace("\r\n", "\n").Trim();
            var r = await new Editor(map[k]).WithDescription(text).SubmitAsync();
            Console.WriteLine($"{k} \"{it.Title}\": success={r.Success} result={r.Result}");
            if (!r.Success) { bad++; break; }
        }
    }
    finally { SteamClient.Shutdown(); }
    return bad == 0 ? 0 : 1;
}
