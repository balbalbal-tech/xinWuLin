using System.Buffers.Binary;
using Jianxia2.GS;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.Bootstrap;
using Recovered.GS.ConfigurationSelector;

internal static class Program
{
    private static int Checks, Scenarios; private static readonly List<string> Assertions = [];
    private static byte[] B(string s) => Encoding.ASCII.GetBytes(s);
    private static string Sha(byte[] b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static void Check(bool ok, string name) { if (!ok) throw new Exception(name); Checks++; Assertions.Add(name); }
    private static void Test(string name, Action a) { a(); Scenarios++; Console.WriteLine("PASS " + name); }
    private static void Reject(Action a, string name) { bool bad = false; try { a(); } catch (ArgumentException) { bad = true; } Check(bad, name); }
    private static SuppliedInput[] Base() => [new(SuppliedInputKind.LooseIni, "/server_package.ini"u8, "[Package]\nPath=\\data\n"u8, "config"), new(SuppliedInputKind.LooseIni, "/settings/gs_version.ini"u8, "[version]\nGameSvrVerion=309\n"u8, "version")];
    private static readonly byte[] InitPath = "\\settings\\script_init.txt"u8.ToArray(), ManifestPath = "\\data\\settings_s.pak.txt"u8.ToArray(), SelectorPath = "\\settings\\xx_config.ini"u8.ToArray();
    private static byte[] Selector(string mode = "0", string path = "\\settings\\script_init.txt") => B("[Main]\nSwitch=" + mode + "\nPrivate=DO_NOT_EXPORT_BODY\n[FilePath_X]\nCount=1\nX_1=" + path + "\n");
    private static byte[] Init(string enable = "1") => B("Enable\tScript\tFuncName\nint\tstring\tstring\n" + enable + "\t\\settings\\static_script\\a.lua\tmain\n0\tpreview\tf\n-1\t\t\n");
    private static SuppliedInput Script(byte[] path, byte[] bytes) => new(SuppliedInputKind.ScriptLooseBytes, path, bytes, "synthetic-explicit");
    private static ScriptStartupInspectionReport Inspect(byte[]? init = null, byte[]? manifest = null, byte[]? selector = null, string? expected = null, bool omitSelector = false, bool omitInit = false)
    {
        var files = new List<SuppliedInput>();
        if (!omitSelector) files.Add(Script(SelectorPath, selector ?? Selector()));
        if (!omitInit) files.Add(Script(InitPath, init ?? Init()));
        if (manifest is not null) files.Add(Script(ManifestPath, manifest));
        return Recovered_ConfigBootstrap.Inspect(Base(), scriptRequest: new(expected ?? Sha(selector ?? Selector())), scriptLooseInputs: files).ScriptStartupInspection!;
    }
    private static byte[] Package(byte[] data, bool corrupt)
    {
        int index = 32 + data.Length; var b = new byte[index + 16]; "KAPK"u8.CopyTo(b);
        void Put(int at, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(at),value);
        Put(4,1); Put(8,(uint)index); Put(12,32); data.CopyTo(b,32);
        Put(index,Recovered_KapkArchive.FilenameHash(InitPath)); Put(index+4,32);
        Put(index+8,corrupt ? 3U : (uint)data.Length); Put(index+12,(uint)data.Length | (corrupt ? Recovered_KapkArchive.CompressedMethod : 0));
        Put(16,Recovered_KapkArchive.Crc32(b.AsSpan(index))); return b;
    }
    private static void Synthetic()
    {
        Test("optional and isolated selector order", () => {
            Check(Recovered_ConfigBootstrap.Inspect(Base()).ScriptStartupInspection is null, "script inspection remains explicitly optional");
            var r = Inspect(); var m = r.Stages[0]; var i = r.Stages[1];
            Check(r.ScriptInspectionSucceeded && r.Complete && !r.LuaExecuted && !r.ScriptsRegistered && !r.CallbacksInvoked, "success means readonly inspection only");
            Check(m.Status == "NotSupplied" && m.SelectorDecision is null && m.StateBefore == m.StateAfter, "manifest absent from catalog does not invent open failure or initialize selector");
            Check(i.SelectorDecision?.ObservationsConsumed == 1 && i.StateAfter.InitializationAttempts == 1 && i.CandidateCount == 2, "init alone initializes once and nonzero including negative yields two candidates");
            Check(i.InitRows[1].DisabledFieldsAreInspectionPreview && !i.InitRows[1].IsCallCandidate && i.InitRows[2].ScriptHex == "", "disabled previews and empty enabled names retained truthfully");
            string text = JsonSerializer.Serialize(r); Check(!text.Contains("DO_NOT_EXPORT_BODY") && !text.Contains(Convert.ToHexString(B("DO_NOT_EXPORT_BODY")), StringComparison.OrdinalIgnoreCase), "unrelated selector body absent as text and hex");
        });
        Test("manifest raw rules and state shared with init", () => {
            var manifest = B("a\tb\tc\td\n1\t2\t3\t4\nx\ty\tz\t\\settings\\static_script\\a.lua\nx\ty\tz\t\\settings\\static_scriptX\nx\ty\tz\t\\Settings\\static_script\\a.lua\nx\ty\tz\t\\settings\\static_script\\a.lua\n");
            var r = Inspect(manifest: manifest); var m = r.Stages[0]; var i = r.Stages[1];
            Check(m.CandidateCount == 3 && m.DataRowCount == 4 && m.ManifestRows[0].NameHex == m.ManifestRows[3].NameHex, "raw prefix near-match accepted, case mismatch excluded, duplicates preserved");
            Check(m.SelectorDecision?.ObservationsConsumed == 1 && i.SelectorDecision?.ObservationsConsumed == 0 && i.StateBefore == m.StateAfter && i.StateAfter.InitializationAttempts == 1, "manifest precedes init on exactly one cached selector");
            var malformed = Inspect(manifest: [0]); Check(!malformed.Complete && malformed.Stages[0].Status.Contains("Parser") && malformed.Stages[1].Status == "ParsedPlain", "malformed present manifest reported while init independently parsed");
            Check(malformed.Stages[0].StateAfter.Initialized && malformed.Stages[1].SelectorDecision?.ObservationsConsumed == 0, "parser failure retains selector initialization; no rollback/reset");
        });
        Test("plain empty and unsupported paths", () => {
            var transformed = Inspect(init: [0], selector: Selector("1")); Check(!transformed.Complete && transformed.Stages[1].Status == "UnsupportedSelector" && transformed.Stages[1].SelectorDecision?.Route == Recovered_LoadRoute.UnsupportedTransform && transformed.Stages[1].InitRows.Count == 0, "transform-required bytes never reach plaintext parser");
            var empty = Inspect(init: [], selector: Selector("1")); Check(empty.Complete && empty.ScriptInspectionSucceeded && empty.Stages[1].Status == "EmptyTable" && empty.Stages[1].SelectorDecision?.SelectedTransform == true, "empty selected-transform stream retains original empty route");
            var header = Inspect(init: B("Enable\tScript\tFuncName\ntype\tstring\tstring\n")); Check(header.Stages[1].Status == "ParsedPlain" && header.Stages[1].DataRowCount == 0, "header-only parsed source distinct from empty byte stream");
            Check(Inspect(selector: Selector("1", "/settings/script_init.txt")).ScriptInspectionSucceeded, "exact original selector path comparison preserved without slash rewrite");
            var absent = Inspect(omitInit: true); Check(!absent.ScriptInspectionSucceeded && absent.Stages[1].Status == "NotSupplied" && !absent.Stages[1].StateAfter.Initialized, "missing init cannot claim startup success");
        });
        Test("unknown and rejected selector preserve source provenance", () => {
            var unknown = Inspect(omitSelector: true); Check(!unknown.Complete && unknown.Selector.ObservationStatus.StartsWith("Unknown") && unknown.Stages[1].SelectorDecision?.Route == Recovered_LoadRoute.UnsupportedUnknownObservation, "unsupplied selector is Unknown, no synthetic failure/plain fallback");
            Check(unknown.Stages[1].File.Sha256 == Sha(Init()) && unknown.Stages[1].File.Origin is not null, "unknown selector still reports actual init origin and hash");
            var mismatch = Inspect(expected: new string('0', 64)); Check(!mismatch.Complete && mismatch.Stages[1].Status.Contains("rejected_selector") && mismatch.Stages[1].CandidateCount is null, "selector mismatch never becomes absence or guessed counts");
            var bad = B("bad_key_without_equals"); Check(!Inspect(selector: bad).Complete, "malformed explicit selector rejected");
            Check(Inspect(init: [0]).Stages[1].Status.Contains("Parser"), "NUL plain input rejected without fallback");
            Check(Inspect(init: Init("2147483648")).Stages[1].Status.Contains("Parser"), "defined signed integer overflow rejected");
        });
        Test("bounds and atomic row projection", () => {
            Reject(() => Script(B("/settings/other.txt"), []), "unknown script loose path denied");
            Reject(() => Script(B("/servercfg.ini"), []), "credential virtual path denied");
            Reject(() => Script(SelectorPath, new byte[65537]), "selector preallocation cap");
            Reject(() => Script(InitPath, new byte[1048577]), "script table preallocation cap");
            Reject(() => new ScriptStartupInspectionRequest("bad"), "malformed expected hash rejected");
            int yielded = 0; IEnumerable<SuppliedInput> Infinite() { while(true) { yielded++; yield return Script(InitPath, []); } }
            Reject(() => Recovered_ConfigBootstrap.Inspect(Base(), scriptRequest: new(), scriptLooseInputs: Infinite()), "infinite script input catalog bounded"); Check(yielded == 4, "catalog stops after fourth entry");
            var tooMany = B("Enable\tScript\tFuncName\nt\tt\tt\n" + string.Concat(Enumerable.Repeat("0\t\t\n", 10001)));
            var rows = Inspect(init: tooMany); Check(!rows.Complete && rows.Stages[1].InitRows.Count == 0 && rows.Stages[1].CandidateCount is null, "row budget emits no fake partial candidate count");
            var expanded = B("Enable\tScript\tFuncName\nt\tt\tt\n" + string.Concat(Enumerable.Repeat("1\t" + new string('a',127) + "\t" + new string('b',63) + "\n", 800)));
            var output = Inspect(init: expanded); Check(!output.Complete && output.Stages[1].Status.Contains("output_raw_byte_budget") && output.Stages[1].InitRows.Count == 0 && output.Stages[1].CandidateCount is null && output.Stages[1].StateAfter.Initialized, "output cap atomic table projection preserves selector state and null counts");
            var manifest = B("a\tb\tc\td\n1\t2\t3\t4\n" + string.Concat(Enumerable.Repeat("x\ty\tz\t" + new string('m',90) + "\n",1000)));
            var init = B("Enable\tScript\tFuncName\nt\tt\tt\n" + string.Concat(Enumerable.Repeat("1\t" + new string('s',127) + "\t" + new string('f',63) + "\n",300)));
            var aggregate = Inspect(init: init, manifest: manifest);
            Check(!aggregate.Complete && aggregate.Stages[0].Complete && aggregate.Stages[0].ManifestRows.Count == 1000 && aggregate.Stages[1].InitRows.Count == 0 && aggregate.Stages[1].CandidateCount is null, "aggregate output cap retains completed manifest and atomically rejects init");
            Check(aggregate.Stages[1].SelectorDecision?.Route == Recovered_LoadRoute.PlainParserSelected && aggregate.Stages[1].SelectorDecision?.ObservationsConsumed == 0, "budget failure preserves observed selector decision as well as state");
            var count = B("[Main]\nSwitch=0\n[FilePath_X]\nCount=129\n"); Check(!Inspect(selector: count).Complete, "selector path count bounded");
        });
        Test("selected package failures do not fall back", () => {
            SuppliedInput[] Inputs(byte[] first) => [new(SuppliedInputKind.LooseIni,"/server_package.ini"u8,"[Package]\nPath=\\data\n0=first.pak\n1=later.pak\n"u8,"config"), Base()[1],
                new(SuppliedInputKind.Package,"/data/first.pak"u8,first,"same-caller-label"), new(SuppliedInputKind.Package,"/data/later.pak"u8,Package(Init(),false),"same-caller-label")];
            ScriptStartupInspectionReport Query(byte[] pak) => Recovered_ConfigBootstrap.Inspect(Inputs(pak),scriptRequest:new(Sha(Selector())),scriptLooseInputs:[Script(SelectorPath,Selector())]).ScriptStartupInspection!;
            var decode = Query(Package([0],true)); Check(!decode.Complete && decode.Stages[1].Status == "SelectedSourceDecodeRejected" && decode.Stages[1].CandidateCount is null, "first corrupt member rejected without later package fallback or false absence");
            var large = Query(Package(new byte[1048577],false)); Check(!large.Complete && large.Stages[1].Status == "NEW_table_byte_budget_rejected" && large.Stages[1].File.ByteCount == 1048577 && large.Stages[1].File.Origin is not null, "package member size rejected after bounded decode with actual metadata");
            var parser = Query(Package([0],false)); Check(!parser.Complete && parser.Stages[1].Status.Contains("Parser") && parser.Stages[1].File.Sha256 == Sha([0]), "malformed selected first member not replaced by valid later member");
        });
        Test("global loose-path collision and shared single binding", () => {
            var selector = Selector(); var npcSelector = new SuppliedInput(SuppliedInputKind.NpcLooseBytes, SelectorPath, selector, "npc");
            Reject(() => Recovered_ConfigBootstrap.Inspect(Base(), new(100,1,[1]), npcRequest:new(Sha(selector)), npcLooseInputs:[npcSelector], scriptRequest:new(Sha(selector)), scriptLooseInputs:[Script(B("/settings/xx_config.ini"), selector)]), "cross-feature normalized selector duplicate rejected independent of kind");
            var combined = Recovered_ConfigBootstrap.Inspect(Base(), new(100,1,[1]), npcRequest:new(Sha(selector)), npcLooseInputs:[npcSelector], scriptRequest:new(Sha(selector)), scriptLooseInputs:[Script(InitPath, Init())]);
            Check(combined.ScriptStartupInspection!.ScriptInspectionSucceeded && combined.ScriptStartupInspection.Selector.File.Origin is not null && !combined.MapInspection!.MapInspectionSucceeded, "one explicit selector binding visible via same FileSource while feature outcomes independent");
        });
    }
    public static int Main(string[] args)
    {
        Synthetic(); var profiles = new List<object>();
        if (args.Length == 4) Test("actual two source profiles", () => {
            var paths = args.Take(3).ToArray(); var hashes = paths.Select(p => Sha(File.ReadAllBytes(p))).ToArray();
            Check(hashes[0] == "7b698beadf13a51bd1e78b2e165e9cc7efb72532a703d974960d74a08ab79b01" && hashes[1] == "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0" && hashes[2] == "1451eca5343a5ec271ac054ebd0e9612361825c199685e177087b2d39859ee72", "original package config/package/loose init hashes verified");
            var inputs = new[] {new SuppliedInput(SuppliedInputKind.LooseIni, "/server_package.ini"u8, File.ReadAllBytes(args[0]), "original-package-config"), new SuppliedInput(SuppliedInputKind.Package, "/data/settings_s.pak"u8, File.ReadAllBytes(args[1]), "original-settings-package")};
            foreach (bool loose in new[] {false,true}) {
                var report = Recovered_ConfigBootstrap.Inspect(inputs, scriptRequest:new(), scriptLooseInputs:loose ? [Script(InitPath, File.ReadAllBytes(args[2]))] : null); var r = report.ScriptStartupInspection!;
                Check(report.ConfigurationReadSuccess && !report.ServerReady && r.ScriptInspectionSucceeded && r.Complete, "actual selected bytes inspect without server readiness");
                Check(r.Stages[0].Status == "NotSupplied" && r.Stages[1].DataRowCount == 2 && r.Stages[1].CandidateCount == (loose?0:2), "actual absent manifest and 0/2 init candidates distinct");
                Check(r.Stages[1].File.Sha256 == (loose?hashes[2]:"5cff54e112ce8bd35648e7c003bb46f22a1c124b438d9a4d43b27496872e9bb8") && r.Selector.SwitchValue == 0 && r.Selector.KeptPathCount == 38, "selected actual source hash and allowed selector projection"); profiles.Add(r);
            }
            for(int i=0;i<paths.Length;i++) Check(Sha(File.ReadAllBytes(paths[i])) == hashes[i], "original input unchanged " + Path.GetFileName(paths[i]));
        });
        var result = new { passed=true, scenarios=Scenarios, assertions=Checks, assertionNames=Assertions, profiles, originalGsExecuted=false };
        if(args.Length == 4) File.WriteAllText(args[3], JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine($"GS_SCRIPT_INSPECTION PASS scenarios={Scenarios} assertions={Checks}"); return 0;
    }
}
