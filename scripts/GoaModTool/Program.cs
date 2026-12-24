// Offline build and validation tool for the Ground of Aces God Mode mod.
//
//   GoaModTool generate <project> <game>   rewrite the "every row" command files from the game's own tables
//   GoaModTool build    <project> <game>   merge enabled modules into mod/
//   GoaModTool validate <project> <game>   run mod/ through the game's own table editor and check the manifest
//   GoaModTool split    <project> <game>   write every module as its own mod into mods/, then check them alone and stacked
//
// The tool contains no game code. It loads Blindflug.Source.dll and Blind.DataManagement.dll from the installed
// game and calls the same ModTableEditor / ModCsvRowValidator the game uses when it loads a mod.

using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

static class Program
{
    const int RowLimit = 200;           // game limit: commands per JSON file, rows per CSV file
    const int PreviewLimit = 1024 * 1024;

    // Tables this mod touches, plus the two the game's validator cross-checks.
    static readonly string[] TableNames =
    {
        "AirBaseData", "AirstripTiers", "AttacksComposition", "Biomes", "BuildingComponents", "CharacterStatsCheck",
        "GardeningData", "GrowingData", "MapObjects", "MoraleInfluenceValues", "MoraleValues", "ResourceCost",
        "ResourceData", "ScrambleData", "ShipmentData", "TaskValues", "Variables", "VehicleData", "WorkbenchProjectData"
    };

    static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args.Length < 3) { Console.Error.WriteLine("usage: GoaModTool generate|build|validate|split <project> <game>"); return 2; }
        try
        {
            var game = new Game(args[2]);
            switch (args[0])
            {
                case "generate": return Generate(args[1], game);
                case "build": return Build(args[1], game);
                case "validate": return Validate(args[1], game);
                case "split": return Split(args[1], args[2], game);
                default: Console.Error.WriteLine("unknown command " + args[0]); return 2;
            }
        }
        catch (Exception e)
        {
            while (e is TargetInvocationException && e.InnerException != null) e = e.InnerException;
            Console.Error.WriteLine("ERROR: " + e.Message);
            return 1;
        }
    }

    // ------------------------------------------------------------------ generate

    static int Generate(string project, Game game)
    {
        var buildings = game.Table("BuildingComponents");
        var rows = new SortedRows();
        foreach (var id in buildings.Ids)
            if (int.TryParse(buildings.First(id, "Build Time"), out var t) && t > 1) rows.Set(id, "Build Time", "1");
        WriteCommands(Path.Combine(project, "modules", "instant_build", "CSV", "BuildingComponents.json"), rows);

        var costs = game.Table("ResourceCost");
        rows = new SortedRows();
        foreach (var id in costs.Ids)
        {
            var keep = KeptMaterial(game, id);
            foreach (var h in costs.Headers)
                if (int.TryParse(costs.First(id, h), out var c) && c > 0) rows.Set(id, h, h == keep ? "1" : "0");
        }
        WriteCommands(Path.Combine(project, "modules", "free_building", "CSV", "ResourceCost.json"), rows);
        return 0;
    }

    // Objects that HQ delivers or that the player moves travel in a crate holding their build cost, and the game deletes a
    // crate that holds nothing. The delivery is then lost, and a moved object stays an unfinished site forever.
    // So these keep a cost of 1 of one material. The crate itself pays it when the object is placed again.
    static bool NeedsCrate(Game game, string id) => Delivered(game, id) || Movable(game, id);

    static bool Delivered(Game game, string id)
    {
        var t = game.Table("ShipmentData");
        return t.Has(id) && t.First(id, "Shipment Type") == "Prop";
    }

    // Placed on tile edges; the game's move tool refuses these. WoodenFenceSturdy is one too now, but older saves hold movable ones.
    static readonly HashSet<string> EdgePieces = new() { "MetalFenceEdge", "WoodenFenceSturdyEdge" };

    // The move tool takes every prop, workbench and training object. Walls, floors, roofs, doors, windows, ground surfaces
    // and parking spots are not such objects, and DestroyedObject is rubble.
    static bool Movable(Game game, string id) =>
        game.Table("BuildingComponents").Has(id) && !EdgePieces.Contains(id) && id != "DestroyedObject"
        && !Regex.IsMatch(id, "^(wall|door|bigdoor|floor|roof|window)_|^Parking");

    // Basic materials first, so a moved or placed object never asks for something rare when it also uses something common.
    static readonly string[] CommonFirst = { "Planks", "Wood", "Stone", "Metal", "Tarp", "Cement", "Bricks", "Sandbags" };

    static string KeptMaterial(Game game, string id)
    {
        if (!NeedsCrate(game, id)) return null;
        var costs = game.Table("ResourceCost");
        // The game skips the first cost column, so it cannot fill a crate.
        var used = costs.Headers.Skip(1).Where(h => int.TryParse(costs.First(id, h), out var c) && c > 0).ToList();
        return CommonFirst.FirstOrDefault(used.Contains) ?? used.FirstOrDefault();
    }

    static void CheckCrates(string label, Game game, List<string> problems)
    {
        var costs = game.Table("ResourceCost");
        int delivered = 0, movable = 0;
        foreach (var id in game.Table("ShipmentData").Ids.Concat(costs.Ids).Distinct().Where(x => NeedsCrate(game, x)))
        {
            if (Delivered(game, id)) delivered++; else movable++;
            if (!costs.Has(id) || !costs.Headers.Skip(1).Any(h => int.TryParse(costs.First(id, h), out var n) && n > 0))
                problems.Add($"{label}: '{id}' costs nothing, so the game would delete its crate when it is delivered or moved");
        }
        if (delivered == 0 || movable == 0) problems.Add($"{label}: no delivered or movable objects found; the game's tables have changed");
    }

    static void WriteCommands(string path, SortedRows rows)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, CommandsJson(rows.Order, rows), new UTF8Encoding(false));
        Console.WriteLine($"{path}: {rows.Order.Count} rows");
    }

    static string CommandsJson(IEnumerable<string> ids, SortedRows rows)
    {
        var opt = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        var lines = new List<string>();
        foreach (var id in ids)
        {
            var cells = new JsonObject();
            foreach (var kv in rows.Cells[id]) cells[kv.Key] = kv.Value;
            var cmd = new JsonObject { ["Command"] = "Replace", ["Id"] = id, ["Cells"] = cells };
            lines.Add("    " + cmd.ToJsonString(opt));
        }
        return "{\n  \"Commands\": [\n" + string.Join(",\n", lines) + "\n  ]\n}\n";
    }

    // ------------------------------------------------------------------ build

    static int Build(string project, Game game)
    {
        var switches = JsonNode.Parse(File.ReadAllText(Path.Combine(project, "modules.json")))["modules"].AsObject();
        foreach (var dir in Directory.GetDirectories(Path.Combine(project, "modules")))
            if (!switches.ContainsKey(Path.GetFileName(dir)))
                throw new Exception($"modules/{Path.GetFileName(dir)} is not listed in modules.json");

        var tables = new SortedDictionary<string, SortedRows>(StringComparer.Ordinal);
        var owner = new Dictionary<string, string>();
        var scripts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var enabled = new List<string>();

        foreach (var sw in switches)
        {
            var root = Path.Combine(project, "modules", sw.Key);
            if (!Directory.Exists(root)) throw new Exception($"modules.json lists '{sw.Key}' but modules/{sw.Key} does not exist");
            if (!sw.Value.GetValue<bool>()) continue;
            enabled.Add(sw.Key);
            var csv = Path.Combine(root, "CSV");
            if (Directory.Exists(csv))
                foreach (var file in Directory.GetFiles(csv, "*.json"))
                    ReadModuleTable(sw.Key, file, tables, owner);
            var missions = Path.Combine(root, "Missions");
            if (Directory.Exists(missions))
                foreach (var file in Directory.GetFiles(missions, "*.py"))
                    if (!scripts.TryAdd(Path.GetFileName(file), file))
                        throw new Exception($"two modules contain Missions/{Path.GetFileName(file)}");
        }
        if (enabled.Count == 0) throw new Exception("no module is enabled in modules.json");

        var mod = Path.Combine(project, "mod");
        foreach (var sub in new[] { "CSV", "Missions" })
            if (Directory.Exists(Path.Combine(mod, sub))) Directory.Delete(Path.Combine(mod, sub), true);
        Directory.CreateDirectory(mod);

        int total = 0;
        foreach (var t in tables)
        {
            Directory.CreateDirectory(Path.Combine(mod, "CSV"));
            total += EmitTable(Path.Combine(mod, "CSV"), t.Key, t.Value, game.Table(t.Key));
        }
        foreach (var s in scripts)
        {
            Directory.CreateDirectory(Path.Combine(mod, "Missions"));
            File.Copy(s.Value, Path.Combine(mod, "Missions", s.Key), true);
        }
        File.Copy(Path.Combine(project, "assets", "config.json"), Path.Combine(mod, "config.json"), true);
        File.Copy(Path.Combine(project, "assets", "preview.png"), Path.Combine(mod, "preview.png"), true);
        Console.WriteLine($"Built mod/ from {enabled.Count} modules: {string.Join(", ", enabled)}");
        Console.WriteLine($"{tables.Count} tables, {total} rows changed, {scripts.Count} scripts");
        return 0;
    }

    static void ReadModuleTable(string module, string file, IDictionary<string, SortedRows> tables, Dictionary<string, string> owner)
    {
        var table = Path.GetFileNameWithoutExtension(file);
        if (!TableNames.Contains(table)) throw new Exception($"{module}: {table} is not a table this tool knows");
        if (!tables.TryGetValue(table, out var rows)) tables[table] = rows = new SortedRows();
        foreach (var cmd in JsonNode.Parse(File.ReadAllText(file))["Commands"].AsArray())
        {
            if ((string)cmd["Command"] != "Replace") throw new Exception($"{module}/{table}: only Replace is used by this mod");
            var id = (string)cmd["Id"];
            foreach (var cell in cmd["Cells"].AsObject())
            {
                var key = $"{table}\u0001{id}\u0001{cell.Key}";
                var value = (string)cell.Value;
                if (owner.TryGetValue(key, out var other))
                    throw new Exception($"{module} and {other} both set {table}.{id}.{cell.Key}; a cell may belong to one module only");
                owner[key] = module;
                rows.Set(id, cell.Key, value);
            }
        }
    }

    // Commands first; rows a command cannot express (multi-line rows) and rows past the 200-command limit go to a whole-row CSV.
    static int EmitTable(string dir, string name, SortedRows rows, Table live)
    {
        var csvIds = new List<string>();
        var cmdIds = new List<string>();
        foreach (var id in rows.Order)
        {
            if (!live.Has(id)) throw new Exception($"{name}: the game has no row '{id}'");
            (live.IsMultiLine(id) ? csvIds : cmdIds).Add(id);
        }
        for (int i = cmdIds.Count - 1; i >= 0 && cmdIds.Count > RowLimit; i--)
        {
            // Only move rows with no empty cell, so the whole-row copy is exact.
            if (!live.Headers.All(h => live.First(cmdIds[i], h).Length > 0)) continue;
            csvIds.Add(cmdIds[i]);
            cmdIds.RemoveAt(i);
        }
        if (cmdIds.Count > RowLimit || csvIds.Count > RowLimit) throw new Exception($"{name}: too many rows for one mod");

        if (cmdIds.Count > 0) File.WriteAllText(Path.Combine(dir, name + ".json"), CommandsJson(cmdIds, rows), new UTF8Encoding(false));
        if (csvIds.Count > 0)
        {
            var sb = new StringBuilder();
            sb.Append(string.Join(",", new[] { "ID" }.Concat(live.Headers).Select(Quote))).Append('\n');
            foreach (var id in csvIds)
                sb.Append(string.Join(",", new[] { id }.Concat(live.Headers.Select(h =>
                    rows.Cells[id].TryGetValue(h, out var v) ? v : live.First(id, h))).Select(Quote))).Append('\n');
            File.WriteAllText(Path.Combine(dir, name + ".csv"), sb.ToString(), new UTF8Encoding(false));
        }
        Console.WriteLine($"  {name}: {cmdIds.Count} commands" + (csvIds.Count > 0 ? $", {csvIds.Count} whole rows" : ""));
        return rows.Order.Count;
    }

    static string Quote(string s) => s.IndexOfAny(new[] { ',', '"', '\n' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;

    // ------------------------------------------------------------------ validate

    static int Validate(string project, Game game)
    {
        var problems = new List<string>();
        var mod = Path.Combine(project, "mod");
        if (!Directory.Exists(mod)) throw new Exception("mod/ does not exist; run build first");

        SelfTest(game, problems);
        CheckManifest(mod, problems);
        CheckLayout(mod, problems);

        int cellsChecked = 0;
        int applied = ApplyMod(game, mod, problems, ref cellsChecked);
        Coverage(project, game, problems);
        CheckCrates("all-in-one", game, problems);

        Console.WriteLine($"Tables: {applied} rows accepted by the game's own table editor, {cellsChecked} cells read back");
        if (problems.Count == 0) { Console.WriteLine("VALIDATION PASSED"); return 0; }
        foreach (var p in problems) Console.WriteLine("PROBLEM: " + p);
        Console.WriteLine($"VALIDATION FAILED: {problems.Count} problem(s)");
        return 1;
    }

    // Same order as the game: every .csv of a mod, then every .json.
    static int ApplyMod(Game game, string mod, List<string> problems, ref int cellsChecked)
    {
        int applied = 0;
        var csvDir = Path.Combine(mod, "CSV");
        if (!Directory.Exists(csvDir)) return 0;
        foreach (var file in Directory.GetFiles(csvDir, "*.csv").OrderBy(x => x, StringComparer.Ordinal))
            applied += ApplyCsv(game, file, problems, ref cellsChecked);
        foreach (var file in Directory.GetFiles(csvDir, "*.json").OrderBy(x => x, StringComparer.Ordinal))
            applied += ApplyJson(game, file, problems, ref cellsChecked);
        return applied;
    }

    // ------------------------------------------------------------------ split

    static int Split(string project, string install, Game game)
    {
        var modules = JsonNode.Parse(File.ReadAllText(Path.Combine(project, "modules.json")))["modules"].AsObject();
        var meta = JsonNode.Parse(File.ReadAllText(Path.Combine(project, "assets", "split.json")));
        var root = Path.Combine(project, "mods");
        if (Directory.Exists(root)) Directory.Delete(root, true);
        var problems = new List<string>();
        var dirs = new Dictionary<string, string>();

        foreach (var m in modules)
        {
            var info = meta["modules"][m.Key] ?? throw new Exception($"assets/split.json has no entry for {m.Key}");
            var id = (string)meta["idPrefix"] + m.Key;
            var dir = Path.Combine(root, id);
            Directory.CreateDirectory(dir);
            dirs[m.Key] = dir;
            var tables = new SortedDictionary<string, SortedRows>(StringComparer.Ordinal);
            var csv = Path.Combine(project, "modules", m.Key, "CSV");
            if (Directory.Exists(csv))
                foreach (var f in Directory.GetFiles(csv, "*.json")) ReadModuleTable(m.Key, f, tables, new Dictionary<string, string>());
            Console.WriteLine($"{id}: {(string)info["name"]}");
            foreach (var t in tables)
            {
                Directory.CreateDirectory(Path.Combine(dir, "CSV"));
                EmitTable(Path.Combine(dir, "CSV"), t.Key, t.Value, game.Table(t.Key));
            }
            var missions = Path.Combine(project, "modules", m.Key, "Missions");
            if (Directory.Exists(missions))
                foreach (var f in Directory.GetFiles(missions, "*.py"))
                {
                    Directory.CreateDirectory(Path.Combine(dir, "Missions"));
                    File.Copy(f, Path.Combine(dir, "Missions", Path.GetFileName(f)));
                }
            var cfg = new JsonObject
            {
                ["Id"] = id, ["Name"] = (string)info["name"], ["Author"] = (string)meta["author"], ["Version"] = (string)meta["version"],
                ["SupportedGameVersions"] = meta["supportedGameVersions"].DeepClone(), ["LoadOrder"] = (int)meta["loadOrder"]
            };
            File.WriteAllText(Path.Combine(dir, "config.json"),
                cfg.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }) + "\n", new UTF8Encoding(false));
            File.Copy(Path.Combine(project, "assets", "split", m.Key + ".png"), Path.Combine(dir, "preview.png"));
        }

        // Each mod alone, on a fresh copy of the game's tables.
        int cells = 0;
        foreach (var d in dirs)
        {
            var before = problems.Count;
            CheckManifest(d.Value, problems);
            CheckLayout(d.Value, problems);
            var alone = new Game(install);
            int rows = ApplyMod(alone, d.Value, problems, ref cells);
            CheckCrates(d.Key, alone, problems);
            if (rows == 0 && !Directory.Exists(Path.Combine(d.Value, "Missions"))) problems.Add($"{d.Key}: the mod does nothing");
            if (problems.Count > before) problems.Add($"{d.Key}: fails alone");
        }
        Console.WriteLine($"Alone: {dirs.Count} mods checked, {cells} cells read back");

        // Stacked: the modules that make up the all-in-one, against the all-in-one itself, in two load orders.
        string State(IEnumerable<string> mods)
        {
            var g = new Game(install);
            foreach (var d in mods) ApplyMod(g, d, problems, ref cells);
            return g.Dump();
        }
        var on = modules.Where(m => m.Value.GetValue<bool>()).Select(m => dirs[m.Key]).OrderBy(x => x, StringComparer.Ordinal).ToList();
        var whole = State(new[] { Path.Combine(project, "mod") });
        var stacked = State(on);
        if (stacked == State(Array.Empty<string>())) problems.Add("self-test: stacking changed nothing");
        if (stacked != whole) problems.Add("stacked mods differ from the all-in-one mod; run build.ps1 first");
        if (State(Enumerable.Reverse(on)) != stacked) problems.Add("stacked mods depend on load order");
        if (State(on.Append(Path.Combine(project, "mod"))) != whole) problems.Add("stacked mods clash with the all-in-one mod");
        var all = dirs.Values.OrderBy(x => x, StringComparer.Ordinal).ToList();
        if (State(Enumerable.Reverse(all)) != State(all)) problems.Add("all mods together depend on load order");
        // Leaving any one out must change only what that one mod does, so no mod silently relies on another.
        foreach (var d in on)
            if (Directory.Exists(Path.Combine(d, "CSV")) && State(on.Where(x => x != d)) == stacked) problems.Add($"{Path.GetFileName(d)} has no effect when stacked");
        Console.WriteLine($"Stacked: {on.Count} mods compared with the all-in-one, in both load orders, and with each one left out");

        if (problems.Count == 0) { Console.WriteLine("SPLIT VALIDATION PASSED"); return 0; }
        foreach (var p in problems) Console.WriteLine("PROBLEM: " + p);
        return 1;
    }

    // Negative controls: if the validator accepts any of these, a pass below would mean nothing.
    static void SelfTest(Game game, List<string> problems)
    {
        var bad = new (string table, string id, string col, string val)[]
        {
            ("BuildingComponents", "wall_wood", "Build Time", "abc"),
            ("BuildingComponents", "wall_wood", "BuildTime", "1"),
            ("BuildingComponents", "no_such_building", "Build Time", "1"),
            ("ResourceCost", "wall_wood", "Wood", "-1"),
            ("TaskValues", "RepairAirplane", "Value", "1"),
            ("VehicleData", "spitfire", "Fight Power", "100-80"),
            ("AirstripTiers", "2", "Material", "dirt"),
            ("AttacksComposition", "1", "LowAttacks", "77"),
        };
        int rejected = 0;
        foreach (var (table, id, col, val) in bad)
        {
            if (game.TryReplace(table, id, new Dictionary<string, string> { [col] = val }) == null)
                problems.Add($"self-test: the validator accepted {table}.{id}.{col}={val}");
            else rejected++;
        }
        Console.WriteLine($"Self-test: {rejected} of {bad.Length} deliberately bad commands rejected");
    }

    static void CheckManifest(string mod, List<string> problems)
    {
        var cfg = JsonNode.Parse(File.ReadAllText(Path.Combine(mod, "config.json"))).AsObject();
        if (!Regex.IsMatch((string)cfg["Id"] ?? "", "^[a-z0-9][a-z0-9_.-]{2,63}$")) problems.Add("config.json: invalid Id");
        foreach (var k in new[] { "Name", "Author", "Version" })
            if (string.IsNullOrWhiteSpace((string)cfg[k])) problems.Add($"config.json: {k} is empty");
        if (cfg["LoadOrder"] == null) problems.Add("config.json: LoadOrder is missing");
        foreach (var k in cfg)
            if (!new[] { "Id", "Name", "Author", "Version", "SupportedGameVersions", "LoadOrder" }.Contains(k.Key))
                problems.Add($"config.json: the game does not read '{k.Key}'");

        var png = File.ReadAllBytes(Path.Combine(mod, "preview.png"));
        if (png.Length > PreviewLimit) problems.Add("preview.png is larger than 1 MiB");
        if (png.Length < 8 || png[0] != 0x89 || png[1] != 'P' || png[2] != 'N' || png[3] != 'G') problems.Add("preview.png is not a PNG");
    }

    static void CheckLayout(string mod, List<string> problems)
    {
        var allowed = new HashSet<string> { "config.json", "preview.png" };
        foreach (var f in Directory.GetFiles(mod, "*", SearchOption.AllDirectories))
        {
            var rel = Path.GetRelativePath(mod, f).Replace('\\', '/');
            bool ok = allowed.Contains(rel) || Regex.IsMatch(rel, @"^CSV/[A-Za-z]+\.(json|csv)$") || Regex.IsMatch(rel, @"^Missions/[a-z0-9_]+\.py$");
            if (!ok) problems.Add($"unexpected file in mod/: {rel} (the whole folder is uploaded)");
        }
    }

    static int ApplyJson(Game game, string file, List<string> problems, ref int cellsChecked)
    {
        var name = Path.GetFileNameWithoutExtension(file);
        JsonArray cmds;
        try { cmds = JsonNode.Parse(File.ReadAllText(file))["Commands"].AsArray(); }
        catch (Exception e) { problems.Add($"{name}.json: {e.Message}"); return 0; }
        if (cmds.Count == 0 || cmds.Count > RowLimit) problems.Add($"{name}.json: {cmds.Count} commands (limit {RowLimit})");
        int ok = 0;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var cmd in cmds)
        {
            var id = (string)cmd["Id"];
            if (!seen.Add(id)) problems.Add($"{name}.json: '{id}' appears twice");
            var cells = cmd["Cells"].AsObject().ToDictionary(k => k.Key, k => (string)k.Value);
            if (game.Baseline(name).Has(id))
                foreach (var c in cells) CheckKind(name, id, c.Key, game.Baseline(name).First(id, c.Key), c.Value, problems);
            var err = game.TryReplace(name, id, cells);
            if (err != null) { problems.Add($"{name}.json '{id}': {err}"); continue; }
            ok++;
            foreach (var c in cells)
            {
                cellsChecked++;
                if (game.Table(name).First(id, c.Key) != c.Value) problems.Add($"{name}.{id}.{c.Key} did not take the value {c.Value}");
            }
        }
        return ok;
    }

    static int ApplyCsv(Game game, string file, List<string> problems, ref int cellsChecked)
    {
        var name = Path.GetFileNameWithoutExtension(file);
        var patch = game.ParsePatch(name, File.ReadAllText(file));
        var live = game.Table(name);
        if (!live.Headers.OrderBy(x => x, StringComparer.Ordinal).SequenceEqual(patch.Headers.OrderBy(x => x, StringComparer.Ordinal)))
        {
            problems.Add($"{name}.csv: columns differ from the game's");
            return 0;
        }
        if (patch.Ids.Count > RowLimit) problems.Add($"{name}.csv: {patch.Ids.Count} rows (limit {RowLimit})");
        int ok = 0;
        foreach (var id in patch.Ids)
        {
            var err = game.TryOverride(name, patch, id);
            if (err != null) { problems.Add($"{name}.csv '{id}': {err}"); continue; }
            ok++;
            foreach (var h in patch.Headers)
            {
                cellsChecked++;
                var want = patch.First(id, h);
                if (want.Length > 0 && live.First(id, h) != want) problems.Add($"{name}.{id}.{h} did not take the value {want}");
            }
        }
        return ok;
    }

    // The game's Variables and TaskValues tables accept any text, so a wrong kind would silently become 0. Catch that here.
    static void CheckKind(string table, string id, string col, string before, string after, List<string> problems)
    {
        bool Int(string s) => int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _);
        bool Num(string s) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        bool Range(string s) => Regex.IsMatch(s, @"^\d+-\d+$");
        if (before.Length == 0) return;
        if (Int(before) ? !Num(after) || (!Int(after) && table != "CharacterStatsCheck") : Num(before) ? !Num(after) : Range(before) && !Range(after))
            problems.Add($"{table}.{id}.{col}: '{after}' is a different kind of value than the built-in '{before}'");
    }

    // After a game update new props appear; say so instead of silently leaving them slow or expensive.
    static void Coverage(string project, Game game, List<string> problems)
    {
        var on = JsonNode.Parse(File.ReadAllText(Path.Combine(project, "modules.json")))["modules"];
        if (on["instant_build"].GetValue<bool>())
        {
            var t = game.Table("BuildingComponents");
            foreach (var id in t.Ids)
                if (int.TryParse(t.First(id, "Build Time"), out var n) && n > 1) problems.Add($"instant_build misses '{id}': run build.ps1 -Regenerate");
        }
        if (on["free_building"].GetValue<bool>())
        {
            var t = game.Table("ResourceCost");
            foreach (var id in t.Ids)
                foreach (var h in t.Headers)
                    if (int.TryParse(t.First(id, h), out var n) && n > (h == KeptMaterial(game, id) ? 1 : 0)) problems.Add($"free_building misses '{id}' {h}: run build.ps1 -Regenerate");
        }
    }

    // ------------------------------------------------------------------ types

    sealed class SortedRows
    {
        public readonly List<string> Order = new();
        public readonly Dictionary<string, Dictionary<string, string>> Cells = new(StringComparer.OrdinalIgnoreCase);
        public void Set(string id, string col, string val)
        {
            if (!Cells.TryGetValue(id, out var c)) { Cells[id] = c = new(); Order.Add(id); }
            c[col] = val;
        }
    }

    // Thin wrapper over the game's ITable.
    sealed class Table
    {
        public readonly object Raw;
        readonly MethodInfo _read;
        public Table(object raw) { Raw = raw; _read = Find(raw, "ReadValues", 2); }
        public List<string> Ids => ((IEnumerable<string>)Prop(Raw, "Instances")).ToList();
        public List<string> Headers => ((IEnumerable<string>)Prop(Raw, "ValueHeaders")).ToList();
        public string Canonical(string id) => Ids.FirstOrDefault(x => string.Equals(x, id, StringComparison.OrdinalIgnoreCase));
        public bool Has(string id) => Canonical(id) != null;
        public List<string> Values(string id, string h)
        {
            var rec = _read.Invoke(Raw, new object[] { Canonical(id), h });
            return ((IEnumerable)Prop(rec, "Values")).Cast<string>().ToList();
        }
        public string First(string id, string h) { var v = Values(id, h); return v.Count > 0 ? v[0] : ""; }
        public bool IsMultiLine(string id) => Headers.Any(h => Values(id, h).Count > 1);
    }

    static object Prop(object o, string name)
    {
        var p = o.GetType().GetProperty(name);
        if (p != null) return p.GetValue(o);
        var f = o.GetType().GetField(name);
        if (f != null) return f.GetValue(o);
        foreach (var i in o.GetType().GetInterfaces()) if (i.GetProperty(name) is { } ip) return ip.GetValue(o);
        throw new Exception($"{o.GetType().Name} has no {name}; the game's code has changed");
    }

    static MethodInfo Find(object o, string name, int args)
    {
        foreach (var t in new[] { o.GetType() }.Concat(o.GetType().GetInterfaces()))
            foreach (var m in t.GetMethods())
                if (m.Name == name && !m.IsGenericMethod && m.GetParameters().Length == args && m.GetParameters()[0].ParameterType == typeof(string)) return m;
        throw new Exception($"{o.GetType().Name} has no {name}; the game's code has changed");
    }

    sealed class Game
    {
        readonly string _data;
        readonly Type _repoType;
        readonly MethodInfo _parse;
        readonly object _repo, _editor, _baseline;
        readonly MethodInfo _replace, _override;

        public Game(string install)
        {
            _data = Path.Combine(install, "GroundOfAces_Data");
            var managed = Path.Combine(_data, "Managed");
            if (!File.Exists(Path.Combine(managed, "Blindflug.Source.dll"))) throw new Exception($"Ground of Aces was not found in {install}");
            var alc = AssemblyLoadContext.Default;
            alc.Resolving += (c, n) => { var p = Path.Combine(managed, n.Name + ".dll"); return File.Exists(p) ? c.LoadFromAssemblyPath(p) : null; };
            var src = alc.LoadFromAssemblyPath(Path.Combine(managed, "Blindflug.Source.dll"));
            var dm = alc.LoadFromAssemblyPath(Path.Combine(managed, "Blind.DataManagement.dll"));
            _repoType = dm.GetType("Blind.DataManagement.DataRepository", true);
            _parse = dm.GetType("Blind.DataManagement.Parsers.CsvDataParser", true).GetMethod("Parse");
            _repo = Activator.CreateInstance(_repoType);
            _baseline = Activator.CreateInstance(_repoType);
            var validator = Activator.CreateInstance(src.GetType("Blindflug.Modding.ModCsvRowValidator", true));
            var edType = src.GetType("Blindflug.Modding.ModTableEditor", true);
            _editor = Activator.CreateInstance(edType, validator);
            _replace = edType.GetMethod("TryReplaceCells") ?? throw new Exception("ModTableEditor.TryReplaceCells is gone; the game's code has changed");
            _override = edType.GetMethod("TryOverrideRow") ?? throw new Exception("ModTableEditor.TryOverrideRow is gone; the game's code has changed");

            var assets = File.ReadAllBytes(Path.Combine(_data, "sharedassets0.assets"));
            foreach (var t in TableNames)
            {
                var text = Extract(assets, t) ?? throw new Exception($"table {t} was not found in sharedassets0.assets");
                Parse(_repo, t, text);
                Parse(_baseline, t, text);
            }
        }

        // A TextAsset is stored as: int32 name length, name, padding to 4, int32 text length, text.
        static string Extract(byte[] d, string table)
        {
            foreach (var name in new[] { table, table + "Data" })
            {
                var key = BitConverter.GetBytes(name.Length).Concat(Encoding.ASCII.GetBytes(name)).ToArray();
                int from = 0;
                while (true)
                {
                    int at = d.AsSpan(from).IndexOf(key);
                    if (at < 0) break;
                    int p = from + at + key.Length;
                    p += (4 - p % 4) % 4;
                    if (p + 4 <= d.Length)
                    {
                        int len = BitConverter.ToInt32(d, p);
                        if (len > 10 && len < 200000 && p + 4 + len <= d.Length)
                        {
                            var text = Encoding.UTF8.GetString(d, p + 4, len);
                            if (text.AsSpan(0, Math.Min(200, text.Length)).Contains(',')) return text.TrimStart('﻿');
                        }
                    }
                    from += at + 1;
                }
            }
            return null;
        }

        void Parse(object repo, string name, string text)
        {
            var status = _parse.Invoke(null, new object[] { repo, name, text }).ToString();
            if (status != "Ok") throw new Exception($"the game's CSV parser returned {status} for {name}");
        }

        static object Get(object repo, string name) => Find(repo, "GetTable", 1).Invoke(repo, new object[] { name });
        public Table Table(string name) => new(Get(_repo, name));
        public Table Baseline(string name) => new(Get(_baseline, name));

        // Every cell of every table, for comparing two results.
        public string Dump()
        {
            var sb = new StringBuilder();
            foreach (var name in TableNames)
            {
                var t = Table(name);
                foreach (var id in t.Ids)
                    foreach (var h in t.Headers)
                        sb.Append(name).Append('|').Append(id).Append('|').Append(h).Append('=').Append(string.Join("/", t.Values(id, h))).Append('\n');
            }
            return sb.ToString();
        }

        public Table ParsePatch(string name, string text)
        {
            var r = Activator.CreateInstance(_repoType);
            Parse(r, name, text);
            return new Table(Get(r, name));
        }

        public string TryReplace(string table, string id, Dictionary<string, string> cells)
        {
            var r = Activator.CreateInstance(_repoType);
            var patch = Find(r, "CreateTable", 1).Invoke(r, new object[] { table });
            foreach (var c in cells) Find(patch, "CreateValueHeader", 1).Invoke(patch, new object[] { c.Key });
            Find(patch, "CreateInstance", 1).Invoke(patch, new object[] { id });
            dynamic dyn = patch;
            foreach (var c in cells) if (!string.IsNullOrWhiteSpace(c.Value)) dyn.CreateValues(id, c.Key, c.Value);
            return (string)_replace.Invoke(_editor, new[] { Get(_repo, table), patch, id });
        }

        public string TryOverride(string table, Table patch, string id) =>
            (string)_override.Invoke(_editor, new[] { Get(_repo, table), patch.Raw, id });
    }
}
