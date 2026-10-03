using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.Bootstrap;

internal static class Program
{
    private static int _checks, _scenarios; private static readonly List<string> Assertions = [];
    private static byte[] B(string s) => Encoding.ASCII.GetBytes(s);
    private static string Sha(byte[] b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static readonly byte[] ResourcePath = Convert.FromHexString("5c73657474696e67735c6e70637265735cc6d5cda86e7063d7cad4b42e747874");
    private static void Check(bool value, string why) { _checks++; if (!value) throw new Exception(why); Assertions.Add(why); }
    private static void Test(string name, Action action) { action(); _scenarios++; Console.WriteLine("PASS " + name); }
    private static void Reject(Action action, string why) { bool caught = false; try { action(); } catch (ArgumentException) { caught = true; } Check(caught, why); }
    private static SuppliedInput[] Base() => [new(SuppliedInputKind.LooseIni, "/server_package.ini"u8, "[Package]\nPath=\\data\n"u8, "config"), new(SuppliedInputKind.LooseIni, "/settings/gs_version.ini"u8, "[version]\nGameSvrVerion=309\n"u8, "version")];
    private static SuppliedInput Map(string path, byte[] bytes) => new(SuppliedInputKind.MapLooseBytes, B(path), bytes, path);
    private static SuppliedInput[] MapFiles() => MapFilesForNames([("Draw", "Traw")]);
    private static SuppliedInput[] MapFilesForNames((string Display, string Template)[] names)
    {
        var region = new byte[64 + names.Length * 80]; BinaryPrimitives.WriteUInt32LittleEndian(region, 6); BinaryPrimitives.WriteUInt32LittleEndian(region.AsSpan(24), (uint)(12 + names.Length * 80)); BinaryPrimitives.WriteUInt32LittleEndian(region.AsSpan(52), (uint)names.Length);
        for (int i = 0; i < names.Length; i++) { int at = 64 + i * 80; B(names[i].Template).CopyTo(region, at); B(names[i].Display).CopyTo(region, at + 32); BinaryPrimitives.WriteInt32LittleEndian(region.AsSpan(at + 64), 519); BinaryPrimitives.WriteInt32LittleEndian(region.AsSpan(at + 68), 2057); }
        return [Map("/maps/map_list.ini", "[List]\n100=place\n"u8.ToArray()), Map("/maps/worldset_1.ini", "[WorldList]\nWorld_100=1\n"u8.ToArray()), Map("/maps/place.wor", "[MAIN]\nrect=1,2,1,2\n"u8.ToArray()), Map("/maps/place/v_002/001_Region_S.dat", region)];
    }
    private static byte[] Templates(int count = 1, bool collision = false)
    {
        var text = new StringBuilder("name\t2\t3\t4\t5\t6\t7\t8\t9\t10\tNpcResType\n");
        for (int i = 0; i < count; i++) text.Append(collision && i == 1 ? "TEFFECTIVE" : "Teffective").Append(new string('\t', 10)).Append("R").Append('\n');
        return B(text.ToString());
    }
    private static byte[] Selector(string mode = "0", string path = "\\settings\\npcs.txt") => B("[Main]\nSwitch=" + mode + "\nNeverExport=PRIVATE_SELECTOR_MARKER\n[FilePath_X]\nCount=1\nX_1=" + path + "\n");
    private static SuppliedInput Npc(byte[] path, byte[] bytes) => new(SuppliedInputKind.NpcLooseBytes, path, bytes, Convert.ToHexString(path));
    private static SuppliedInput[] Definitions(byte[]? selector = null, byte[]? templates = null, byte[]? resources = null) => [
        Npc("\\settings\\xx_config.ini"u8.ToArray(), selector ?? Selector()), Npc("\\settings\\npcs.txt"u8.ToArray(), templates ?? Templates()),
        Npc("\\settings\\npc\\npc_replace_name_old.txt"u8.ToArray(), "display\ttemplate\nDraw\tTraw\n"u8.ToArray()),
        Npc("\\settings\\npc\\npc_replace_name_new.txt"u8.ToArray(), "display\ttemplate\nDeffective\tTeffective\n"u8.ToArray()),
        Npc(ResourcePath, resources ?? "key\tmodel\tmaterial\tanimation\nR\t001.mesh\t001.Mtl\t001.Ani\n"u8.ToArray())];
    private static NpcDefinitionInspectionReport Inspect(SuppliedInput[]? definitions = null, string? expected = null) => Recovered_ConfigBootstrap.Inspect(Base(), new(100, 1, [1]), MapFiles(), new(expected ?? Sha(Selector())), definitions ?? Definitions()).NpcDefinitionInspection!;
    private static void Synthetic()
    {
        Test("selector gate and paired raw lookup", () => {
            var r = Inspect(); Check(r.NpcInspectionSucceeded && r.Complete && r.ProcessedRecordCount == 1 && r.ReplacementMatches == 1 && r.NamesChanged == 1, "paired replacement followed by complete reference lookup");
            Check(r.UniqueTemplateHashes == 1 && r.UniqueResourceKeys == 1 && r.Records[0].EffectiveTemplateHex == Convert.ToHexString("Teffective"u8), "name bytes/hash/resource group, not source row as ID");
            Check(r.CandidateGroups[0].Candidates[0].ResourceCellsHex[1] == Convert.ToHexString("001.mesh"u8) && r.CandidateGroups[0].Candidates[0].ResourceCellsHex.Count == 10, "all ten raw resource cells retained");
            Check(!r.NpcCreated && !r.ScriptsValidatedOrExecuted && r.Selector?.FinalState?.InitializationAttempts == 1, "isolated selector caches once without NPC/Lua execution");
            string json = JsonSerializer.Serialize(r);
            Check(!json.Contains("PRIVATE_SELECTOR_MARKER") && !json.Contains(Convert.ToHexString("PRIVATE_SELECTOR_MARKER"u8), StringComparison.OrdinalIgnoreCase), "selector body/unrelated fields never appear as text or hex");
        });
        Test("unsupported transform exact path and empty table", () => {
            var selector = Selector("1"); var transformed = Inspect(Definitions(selector, [0]), Sha(selector));
            Check(!transformed.NpcInspectionSucceeded && transformed.CandidateGroups.Count == 0 && transformed.Tables[0].Status == "UnsupportedTransform", "no plaintext parser even for malformed transform-required bytes");
            var slash = Selector("1", "/settings/npcs.txt"); Check(Inspect(Definitions(slash), Sha(slash)).NpcInspectionSucceeded, "selector uses exact original path bytes without slash normalization");
            var empty = Inspect(Definitions(templates: [])); Check(!empty.NpcInspectionSucceeded && empty.Tables[0].Status == "EmptyTableSuccess", "empty stream does not fabricate complete definitions");
        });
        Test("unknown missing malformed and hash-mismatched selector", () => {
            var missing = Inspect(Definitions().Skip(1).ToArray()); Check(!missing.NpcInspectionSucceeded && missing.Status.Contains("selector_observation_unavailable") && missing.Selector!.ObservationStatus == "Unknown", "missing selector not invented KnownOpenFailure/plain fallback");
            var mismatch = Inspect(expected: new string('0', 64)); Check(!mismatch.NpcInspectionSucceeded && mismatch.Tables.Count == 0 && mismatch.Status.Contains("hash"), "hash mismatch is not absent or fallback");
            var bad = "accepted_key_without_equals"u8.ToArray(); Check(Inspect(Definitions(bad), Sha(bad)).Status.Contains("projection"), "malformed selector rejected without tables");
            var absent = Inspect(Definitions().Where(x => x.VirtualPathHex != Convert.ToHexString("/settings/npcs.txt"u8)).ToArray()); Check(!absent.Complete && absent.Tables[0].File.Status == "not_found_in_supplied_sources" && absent.CandidateGroups.Count == 0, "required table unavailable scoped to selected catalog");
        });
        Test("ambiguous and missing references do not invent winners", () => {
            var ambiguous = Inspect(Definitions(templates: Templates(2, true)));
            Check(ambiguous.Complete && !ambiguous.NpcInspectionSucceeded && ambiguous.CandidateGroups.Single().Candidates.Count == 2 && ambiguous.Records[0].ResolutionStatus.Contains("ambiguous"), "hash collisions retain all candidates and remain unresolved");
            var missing = Inspect(Definitions(templates: "name\nother\n"u8.ToArray())); Check(missing.Complete && !missing.NpcInspectionSucceeded && missing.Records[0].ResolutionStatus.Contains("template_not_found"), "template miss limited to complete selected table");
            var resource = Inspect(Definitions(resources: "key\nother\n"u8.ToArray())); Check(resource.Complete && !resource.NpcInspectionSucceeded && resource.Records[0].ResolutionStatus.Contains("resource_not_found"), "resource miss is not a fabricated model");
        });
        Test("catalog and report resource limits", () => {
            Reject(() => Npc("/settings/unreviewed.txt"u8.ToArray(), []), "unknown NPC loose table denied");
            Reject(() => Npc("/servercfg.ini"u8.ToArray(), []), "servercfg denied");
            Reject(() => Npc("/settings/xx_config.ini"u8.ToArray(), new byte[65537]), "selector64KiB bound");
            int yielded = 0; IEnumerable<SuppliedInput> Infinite() { var file = Definitions()[0]; while (true) { yielded++; yield return file; } }
            Reject(() => Recovered_ConfigBootstrap.Inspect(Base(), new(100, 1, [1]), MapFiles(), new(Sha(Selector())), Infinite()), "NPC input enumerable bounded"); Check(yielded == 6, "sixth observation rejects without unbounded enumeration");
            var budget = Inspect(Definitions(templates: Templates(65))); Check(!budget.Complete && budget.Status.Contains("candidate_budget") && budget.Records.Count == 0, "candidate budget rejects without choosing/truncating winner");
            var giant = B("key\tmodel\nR\t" + new string('a', 4097) + "\n"); Check(!Inspect(Definitions(resources: giant)).Complete, "raw cell output budget enforced");
            var resource = B("key\tmodel\tmaterial\tanimation\t5\t6\t7\t8\t9\t10\nR\t" + string.Join('\t', Enumerable.Repeat(new string('a', 4096), 9)) + "\n");
            var expanded = Inspect(Definitions(templates: Templates(64), resources: resource));
            Check(!expanded.Complete && expanded.Status.Contains("aggregate budget") && expanded.ProcessedRecordCount == 0 && expanded.ReplacementMatches == 0 && expanded.UniqueResourceKeys == 0 && expanded.CandidateGroups.Count == 0, "candidate-expanded cell bytes stop at512KiB without partial record success counters");
        });
        Test("budget failure preserves only completed group/record prefix", () => {
            var templates = B(Encoding.ASCII.GetString(Templates()) + string.Concat(Enumerable.Repeat("Uraw" + new string('\t', 10) + "R2\n", 64)));
            var resources = B("key\tmodel\tmaterial\tanimation\t5\t6\t7\t8\t9\t10\nR\t001.mesh\nR2\t" + string.Join('\t', Enumerable.Repeat(new string('a', 4096), 9)) + "\n");
            var r = Recovered_ConfigBootstrap.Inspect(Base(), new(100, 1, [1]), MapFilesForNames([("Draw", "Traw"), ("Eraw", "Uraw")]), new(Sha(Selector())), Definitions(templates: templates, resources: resources)).NpcDefinitionInspection!;
            Check(!r.Complete && r.Status.Contains("aggregate budget") && r.ProcessedRecordCount == 1 && r.CandidateGroups.Count == 1, "failed second candidate group does not enter completed prefix");
            Check(r.UniqueResourceKeys == 1 && r.ReplacementMatches == 1 && r.NamesChanged == 1, "prefix counters exclude uncommitted resource key and record");
            var header = "name\t2\t3\t4\t5\t6\t7\t8\t9\t10\tNpcResType\n";
            var many = B(header + string.Concat(Enumerable.Range(0, 17).SelectMany(i => Enumerable.Repeat("H" + i + new string('\t', 10) + "R\n", 64))));
            var names = Enumerable.Range(0, 17).Select(i => ("D" + i, "H" + i)).ToArray();
            var total = Recovered_ConfigBootstrap.Inspect(Base(), new(100, 1, [1]), MapFilesForNames(names), new(Sha(Selector())), Definitions(templates: many)).NpcDefinitionInspection!;
            Check(!total.Complete && total.Status.Contains("candidate_budget") && total.ProcessedRecordCount == 16 && total.CandidateGroups.Count == 16, "17th64-candidate hash hits1024 total limit without truncating earlier candidates");
            Check(total.CandidateGroups.Sum(g => g.Candidates.Count) == 1024 && total.UniqueResourceKeys == 1, "all1024 retained candidates remain intact at aggregate rejection");
        });
    }
    public static int Main(string[] args)
    {
        try
        {
            Synthetic(); if (args.Length != 9) throw new ArgumentException("Four explicit bootstrap files, four NPC table files, output required");
            var data = args.Take(8).Select(File.ReadAllBytes).ToArray(); string[] hashes = data.Select(Sha).ToArray();
            SuppliedInput[] baseInputs = [new(SuppliedInputKind.LooseIni, "/server_package.ini"u8, data[0], "original-config"), new(SuppliedInputKind.Package, "/data/settings_s.pak"u8, data[1], "original-settings"),
                new(SuppliedInputKind.Package, "/data/maps_s.pak"u8, data[2], "original-maps"), new(SuppliedInputKind.Package, "/data/serverlist.pak"u8, data[3], "original-serverlist")];
            SuppliedInput[] loose = [Npc("\\settings\\npcs.txt"u8.ToArray(), data[4]), Npc(ResourcePath, data[5]), Npc("\\settings\\npc\\npc_replace_name_old.txt"u8.ToArray(), data[6]), Npc("\\settings\\npc\\npc_replace_name_new.txt"u8.ToArray(), data[7])];
            var profiles = new List<NpcDefinitionInspectionReport>();
            Test("two actual source profiles with runtime Map100 records", () => {
                string[] expectedLoose = ["914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47", "79d0c7dd395821abbc19ff4cc85f947ef3c82cefcf3736d779171fc0e9ea3955", "d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7", "d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7"];
                for (int i = 0; i < 4; i++) Check(hashes[4 + i] == expectedLoose[i], "explicit original loose table fingerprint " + i);
                foreach (bool useLoose in new[] { false, true }) {
                    var report = Recovered_ConfigBootstrap.Inspect(baseInputs, new(100, 1, [1]), npcRequest: new(), npcLooseInputs: useLoose ? loose : null);
                    var r = report.NpcDefinitionInspection!; profiles.Add(r);
                    Check(report.ConfigurationReadSuccess && !report.ServerReady && r.NpcInspectionSucceeded && r.Complete, "actual profile succeeds without server readiness");
                    Check(report.MapInspection!.RawFixedRecordDigest == "1e284d7c516a527de429cbada69a7003d1fc664af80a023981670d5d10731391" && r.FixedRecordCount == 38 && r.ProcessedRecordCount == 38, "38 fixed records came from current map source query");
                    Check(r.UniqueTemplateHashes == 20 && r.UniqueResourceKeys == 20 && r.ReplacementMatches == 38 && r.NamesChanged == (useLoose ? 0 : 38), "two distinct source profiles20 keys / paired replacement effects");
                    Check(r.AllTableAmbiguousHashGroups == (useLoose ? 26 : 36) && r.CandidateGroups.All(g => g.Candidates.Count == 1), "global ambiguity retained while these38 queries each have one candidate");
                    Check(r.Selector?.SwitchValue == 0 && r.Selector.KeptPathCount == 38 && r.Selector.File.Sha256 == NpcDefinitionInspectionRequest.PinnedOriginalSelectorSha256, "actual selector allowed-fields projection/classification");
                    Check(r.Tables.All(t => t.Status == "PlainParserSelected" && t.File.Origin?.Kind == (useLoose ? Jianxia2.Server.GS.Files.Recovered_FileOriginKind.LooseMemory : Jianxia2.Server.GS.Files.Recovered_FileOriginKind.Package)), "profile derived from actual selected source metadata");
                }
                Check(profiles[0].Tables[0].File.Sha256 != profiles[1].Tables[0].File.Sha256, "pack and loose templates cannot silently be called same version");
                for (int i = 0; i < 8; i++) Check(Sha(File.ReadAllBytes(args[i])) == hashes[i], "source input remains unchanged " + i);
            });
            File.WriteAllText(args[8], JsonSerializer.Serialize(new { Passed = true, Scenarios = _scenarios, Checks = _checks, Assertions, Profiles = profiles, InputSha256 = hashes, OriginalGsExecuted = false, WorlddbRead = false }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Console.WriteLine($"GS_NPC_INSPECTION PASS scenarios={_scenarios} checks={_checks}; two actual profiles38 records/20 keys"); return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }
}
