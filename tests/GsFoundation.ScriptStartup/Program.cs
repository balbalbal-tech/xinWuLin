using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Recovered.GS.ScriptStartup;
using Recovered.GS.ConfigurationSelector;
using Catalog = Recovered.GS.ScriptStartup.Recovered_ScriptStartupCatalog;
using Input = Recovered.GS.ScriptStartup.Recovered_TableObservation;
using Obs = Recovered.GS.ConfigurationSelector.Recovered_SelectorObservation;
using Selector = Recovered.GS.ConfigurationSelector.Recovered_TableSelector;
using Route = Recovered.GS.ConfigurationSelector.Recovered_LoadRoute;
using Status = Recovered.GS.ScriptStartup.Recovered_CatalogStatus;
using Pak = Jianxia2.GS.Recovered_KapkArchive;

internal static class Program
{
    private static int _checks;
    private static byte[] B(string s) => Encoding.ASCII.GetBytes(s); // Synthetic text only; never decode original tables.
    private static byte[] H(string hex) => Convert.FromHexString(hex);
    private static string Hex(byte[] b) => Convert.ToHexString(b).ToLowerInvariant();
    private static string Sha(byte[] b) => Hex(SHA256.HashData(b));
    private static Selector Cold() => new(Recovered_InitialState.ProvenColdStart);
    private static Obs Config(byte[] bytes) => Obs.Recovered_FromOpenedBytes(bytes, Sha(bytes));
    private static Obs Off() => Config("[Main]\nSwitch=0"u8.ToArray());
    private static Obs On(byte[] path) => Config(B("[Main]\nSwitch=1\n[FilePath_X]\nCount=1\nX_1=").Concat(path).ToArray());
    private static Input Source(byte[] bytes) => Input.Recovered_FromVerifiedBytes(bytes, "synthetic", Sha(bytes));
    private static byte[] Sample() => B("Script\tFuncName\tEnable\ncomment\ns\tf\t-1");
    private static void Check(bool value, string label)
    { if (!value) throw new InvalidOperationException("FAIL: " + label); _checks++; }
    private static void Reject<T>(Action action, string label) where T : Exception
    { try { action(); } catch (T) { _checks++; return; } throw new InvalidOperationException("FAIL: expected " + typeof(T).Name + ": " + label); }

    private static void Oracle(string path)
    {
        var raw = File.ReadAllBytes(path);
        Check(Sha(raw) == "adf9aabf620aef359fb91647afc42ffe475fa9e1bdffbfb16b715cc6ca8a0410", "pinned oracle bytes");
        using var document = JsonDocument.Parse(raw); var root = document.RootElement;
        Check(root.GetProperty("referenceSha256").GetString() == "b07c8b768615f6d22ed45d273975fd0d91ab8e716cf0472998f13a5d1909a9c1", "pinned own Python reference");
        Check(root.GetProperty("cases").GetArrayLength() == 49, "finite oracle inventory");
        foreach (var c in root.GetProperty("cases").EnumerateArray())
        {
            var bytes = H(c.GetProperty("rawHex").GetString()!);
            var input = Input.Recovered_FromVerifiedBytes(bytes, c.GetProperty("profile").GetString()!,
                c.GetProperty("sha256").GetString()!, c.GetProperty("gitBlobSha1").GetString()!);
            var expected = c.GetProperty("expected");
            if (expected.TryGetProperty("error", out _))
            { Reject<ArgumentException>(() => Catalog.Recovered_ReadScriptInit(input, Cold(), [Off()]), "unsafe input rejected: " + c.GetProperty("id")); continue; }
            if (c.GetProperty("kind").GetString() == "script")
            {
                var got = Catalog.Recovered_ReadScriptInit(input, Cold(), [Off()]);
                Common(got, expected, input);
                var rows = got.Recovered_CopyRows(); int i = 0;
                foreach (var row in expected.GetProperty("rows").EnumerateArray())
                {
                    var r = rows[i++];
                    Check(r.Row == row.GetProperty("row").GetInt32(), "original one-based row including skipped header");
                    Check(r.EnableStatus == row.GetProperty("enableStatus").GetInt32() && r.Enable == row.GetProperty("enable").GetInt32(), "32-byte named integer getter status/value");
                    Check(r.ScriptStatus == row.GetProperty("scriptStatus").GetInt32() && Hex(r.Recovered_CopyScriptBytes()) == row.GetProperty("scriptHex").GetString(), "128-byte Script preview");
                    Check(r.FunctionStatus == row.GetProperty("functionStatus").GetInt32() && Hex(r.Recovered_CopyFunctionBytes()) == row.GetProperty("functionHex").GetString(), "64-byte FuncName preview");
                    Check(r.IsCallCandidate == row.GetProperty("candidate").GetBoolean(), "nonzero-only candidate gate");
                }
                if (c.GetProperty("id").GetString() == "original-loose")
                    Check(got.RowCount == 2 && got.CandidateCount == 0 && got.SourceSha256 == "1451eca5343a5ec271ac054ebd0e9612361825c199685e177087b2d39859ee72", "loose original profile: no table-driven candidates");
                if (c.GetProperty("id").GetString() == "original-settings-package")
                    Check(got.RowCount == 2 && got.CandidateCount == 2 && got.SourceSha256 == "5cff54e112ce8bd35648e7c003bb46f22a1c124b438d9a4d43b27496872e9bb8", "package original profile: two table-driven candidates");
            }
            else
            {
                var got = Catalog.Recovered_ReadManifest(input, Cold(), [Off()]); Common(got, expected, input);
                var rows = got.Recovered_CopyRows(); int i = 0;
                foreach (var row in expected.GetProperty("rows").EnumerateArray())
                {
                    var r = rows[i++];
                    Check(r.Row == row.GetProperty("row").GetInt32() && r.CellStatus == row.GetProperty("cellStatus").GetInt32(), "manifest column4 status/order");
                    Check(Hex(r.Recovered_CopyNameBytes()) == row.GetProperty("nameHex").GetString(), "manifest capacity256 bytes");
                    Check(r.IsRegistrationCandidate == row.GetProperty("candidate").GetBoolean(), "literal prefix, no suffix or segment-boundary policy");
                }
            }
        }
    }
    private static void Common<T>(Recovered_CatalogResult<T> got, JsonElement expected, Input input) where T : class
    {
        Check(got.Status.ToString() == expected.GetProperty("status").GetString(), "parse outcome");
        Check(got.RowCount == expected.GetProperty("rows").GetArrayLength() && got.CandidateCount == expected.GetProperty("candidates").GetInt32(), "catalogue row/candidate count");
        Check(got.SourceRowCount == expected.GetProperty("sourceRows").GetInt32() && got.SourceColumnCount == expected.GetProperty("sourceColumns").GetInt32(), "original dense shape");
        Check(got.Profile == input.Profile && got.SourceSha256 == input.SourceSha256 && got.SourceByteCount == input.ByteCount && got.CalculatedGitBlobSha1 == input.CalculatedGitBlobSha1, "source identity preserved");
        Check(got.SelectorDecision?.Route == (input.ByteCount == 0 ? Route.EmptyTableSuccess : Route.PlainParserSelected), "selector verified before parser");
        Check(got.Recovered_CopySelectorSourceHashes().SequenceEqual(new[] { Off().Recovered_SourceSha256! }), "selector source identity preserved");
    }

    private static void SelectorAndAvailability()
    {
        var input = Source(Sample()); var path = Catalog.Recovered_CopyScriptInitPath(); var missing = Obs.Recovered_KnownOpenFailure();
        var unknown = new Selector(Recovered_InitialState.UnknownWarmState);
        var r = Catalog.Recovered_ReadScriptInit(input, unknown, [Off()]);
        Check(r.Status == Status.UnsupportedSelector && r.SelectorDecision?.Route == Route.UnsupportedUnknownState && r.RowCount == 0, "unknown warm state never treated as plain");
        r = Catalog.Recovered_ReadScriptInit(input, Cold(), [Obs.Recovered_Unknown()]);
        Check(r.Status == Status.UnsupportedSelector && r.SelectorDecision?.Route == Route.UnsupportedUnknownObservation, "unknown selector observation");
        r = Catalog.Recovered_ReadScriptInit(input, Cold(), []);
        Check(r.Status == Status.UnsupportedSelector && r.SelectorDecision?.Route == Route.UnsupportedObservationBudget, "missing selector evidence is not missing config");
        r = Catalog.Recovered_ReadScriptInit(input, Cold(), [missing]);
        Check(r.Status == Status.UnsupportedSelector && r.SelectorDecision?.ObservationsConsumed == 1, "missing factory evidence requires explicit retry");
        r = Catalog.Recovered_ReadScriptInit(input, Cold(), [missing, missing]);
        Check(r.Status == Status.ParsedPlain && !r.SelectorStateAfter.Initialized && r.SelectorDecision?.ObservationsConsumed == 2, "two known failures: source-backed cold default plain");
        r = Catalog.Recovered_ReadScriptInit(input, Cold(), [On(path)]);
        Check(r.Status == Status.UnsupportedSelector && r.SelectorDecision?.Route == Route.UnsupportedTransform && r.RowCount == 0, "matched transform not parsed");
        Check(r.SourceSha256 == input.SourceSha256, "unsupported transform still preserves table hash");
        var binary = Source([0, 255, 0]);
        Check(Catalog.Recovered_ReadScriptInit(binary, Cold(), [On(path)]).Status == Status.UnsupportedSelector, "transform is classified before unsafe plaintext check");
        Reject<ArgumentException>(() => Catalog.Recovered_ReadScriptInit(binary, Cold(), [Off()]), "plain embedded NUL rejected");
        r = Catalog.Recovered_ReadScriptInit(input, Cold(), [On("\\settings\\another.txt"u8.ToArray())]);
        Check(r.Status == Status.ParsedPlain, "extension does not determine selector route");
        r = Catalog.Recovered_ReadScriptInit(input, Cold(), [On("/settings/script_init.txt"u8.ToArray())]);
        Check(r.Status == Status.ParsedPlain, "selector exact path does not hash-normalize slashes");
        var s = Cold(); r = Catalog.Recovered_ReadScriptInit(input, s, [missing, On(path)]);
        Check(r.Status == Status.ParsedPlain && r.SelectorDecision?.SelectedTransform == false && r.SelectorStateAfter.DecodeMode, "stream retry cannot change current factory flag");
        r = Catalog.Recovered_ReadScriptInit(input, s, []);
        Check(r.Status == Status.UnsupportedSelector && r.SelectorDecision?.ObservationsConsumed == 0, "next request sees cached on state");
        s = Cold(); Catalog.Recovered_ReadScriptInit(input, s, [Off()]);
        r = Catalog.Recovered_ReadScriptInit(input, s, [On(path)]);
        Check(r.Status == Status.ParsedPlain && r.SelectorDecision?.ObservationsConsumed == 0, "no automatic reload");
        var e = Catalog.Recovered_ReadScriptInit(Source([]), Cold(), [On(path)]);
        Check(e.Status == Status.EmptyTable && e.SelectorDecision?.SelectedTransform == true && e.RowCount == 0, "empty success bypasses parser, not a plain assertion");
        e = Catalog.Recovered_ReadScriptInit(Source([]), Cold(), [missing]);
        Check(e.Status == Status.EmptyTable && e.SelectorDecision?.ObservationsConsumed == 1, "empty source has no stream retry");
        s = Cold(); var manifest = Catalog.Recovered_ReadManifest(Input.Recovered_NotSupplied("pinned-manifest-not-supplied"), s, []);
        Check(manifest.Status == Status.NotSupplied && manifest.SelectorDecision is null && !s.Recovered_GetState().Initialized && manifest.SourceSha256 is null, "absent manifest is explicit NotSupplied, not invented table");
        manifest = Catalog.Recovered_ReadManifest(Input.Recovered_KnownOpenFailure("observed-open-failure"), unknown, []);
        Check(manifest.Status == Status.KnownOpenFailure && manifest.SelectorDecision?.Route == Route.TableOpenFailed, "known open failure precedes selector");
        manifest = Catalog.Recovered_ReadManifest(Input.Recovered_Unknown("unknown"), Cold(), [Off()]);
        Check(manifest.Status == Status.UnsupportedUnknownInput && manifest.SelectorDecision is null, "unknown source isn't absent or empty");
        var mr = Source(B("a\tb\tc\td\nignored\n1\t2\t3\t\\settings\\static_script\\a.lua"));
        s = Cold(); manifest = Catalog.Recovered_ReadManifest(mr, s, [On(Catalog.Recovered_CopyManifestPath())]);
        Check(manifest.Status == Status.UnsupportedSelector && manifest.RowCount == 0, "manifest uses its own exact selector path");
        s = Cold(); Catalog.Recovered_ReadManifest(mr, s, [Off()]);
        r = Catalog.Recovered_ReadScriptInit(input, s, []);
        Check(r.Status == Status.ParsedPlain && r.SelectorDecision?.ObservationsConsumed == 0, "explicit original-order manifest then init reuses cached selector");
    }

    private static void BoundsAndCopies()
    {
        var raw = Sample(); string digest = Sha(raw); var input = Input.Recovered_FromVerifiedBytes(raw,"immutable",digest);
        raw[0] = 0;
        var r = Catalog.Recovered_ReadScriptInit(input, Cold(), [Off()]);
        Check(r.CandidateCount == 1 && r.SourceSha256 == digest, "source defensive snapshot");
        var rows = r.Recovered_CopyRows(); var script = rows[0].Recovered_CopyScriptBytes(); var function = rows[0].Recovered_CopyFunctionBytes();
        script[0] = 0; function[0] = 0; rows[0] = null!;
        Check(r.Recovered_CopyRows()[0].Recovered_CopyScriptBytes().SequenceEqual("s"u8.ToArray()) && r.Recovered_CopyRows()[0].Recovered_CopyFunctionBytes().SequenceEqual("f"u8.ToArray()), "row arrays and field bytes defensive");
        var sources = r.Recovered_CopySelectorSourceHashes(); sources[0] = "changed";
        Check(r.Recovered_CopySelectorSourceHashes()[0] == Off().Recovered_SourceSha256, "selector evidence copies");
        var path = Catalog.Recovered_CopyScriptInitPath(); path[0] = 0;
        Check(Catalog.Recovered_CopyScriptInitPath()[0] == 92, "constant path accessor defensive");
        var mr = Catalog.Recovered_ReadManifest(Source(B("a\tb\tc\td\nignored\n1\t2\t3\t\\settings\\static_script\\x")), Cold(), [Off()]);
        var names = mr.Recovered_CopyRows(); var name = names[0].Recovered_CopyNameBytes(); name[0] = 0; names[0] = null!;
        Check(mr.Recovered_CopyRows()[0].Recovered_CopyNameBytes()[0] == 92, "manifest field/row copies");
        Reject<ArgumentException>(() => Input.Recovered_FromVerifiedBytes(Sample(),"p",new string('0',64)), "source SHA mismatch");
        Reject<ArgumentException>(() => Input.Recovered_FromVerifiedBytes(Sample(),"p",Sha(Sample()),new string('0',40)), "Git blob mismatch");
        Reject<ArgumentException>(() => Input.Recovered_FromVerifiedBytes(Sample(),"p","bad"), "short hash");
        Reject<ArgumentException>(() => Input.Recovered_FromVerifiedBytes(Sample(),"p",new string('g',64)), "nonhex hash");
        Reject<ArgumentException>(() => Input.Recovered_FromVerifiedBytes(new byte[Input.MaxInputBytes+1],"p",new string('0',64)), "input byte budget before allocation/hash");
        Reject<ArgumentException>(() => Input.Recovered_NotSupplied(""), "empty profile");
        Reject<ArgumentException>(() => Input.Recovered_Unknown(new string('x',129)), "profile budget");
        Reject<ArgumentException>(() => Input.Recovered_KnownOpenFailure("a\nb"), "profile control characters");
        Reject<ArgumentNullException>(() => Input.Recovered_FromVerifiedBytes(null!,"p",new string('0',64)), "null source");
        Reject<ArgumentNullException>(() => Catalog.Recovered_ReadScriptInit(null!,Cold(),[]), "null observation not missing");
        Reject<ArgumentNullException>(() => Catalog.Recovered_ReadManifest(input,null!,[]), "selector is mandatory");
        Reject<ArgumentNullException>(() => Catalog.Recovered_ReadManifest(input,Cold(),null!), "null selector sequence");
        Reject<ArgumentException>(() => Catalog.Recovered_ReadScriptInit(input,Cold(),[null!]), "null selector observation");
        Reject<ArgumentException>(() => Catalog.Recovered_ReadScriptInit(input,Cold(),[Off(),Off(),Off()]), "selector observation budget");
        var header = "Script\tFuncName\tEnable\ncomment\n";
        var maximal = Source(B(header+string.Concat(Enumerable.Repeat("s\tf\t1\n",Catalog.MaxDataRows))));
        Check(Catalog.Recovered_ReadScriptInit(maximal,Cold(),[Off()]).RowCount == Catalog.MaxDataRows,"exact row budget accepted");
        Reject<ArgumentException>(() => Catalog.Recovered_ReadScriptInit(Source(B(header+new string('\n',Catalog.MaxDataRows+1))),Cold(),[Off()]),"row budget exceeded");
        Reject<ArgumentException>(() => Catalog.Recovered_ReadScriptInit(Source(B(header+"s\tf\t2147483648")),Cold(),[Off()]),"overflow rejected without partial result");
        // 1,002 rows by 1,001 columns exceeds the inherited dense layout budget while remaining under byte cap.
        var dense = Source(B(new string('\t',1000)+"\n"+new string('\n',1001)));
        Reject<ArgumentException>(() => Catalog.Recovered_ReadScriptInit(dense,Cold(),[Off()]),"inherited dense cell budget");
        Check(Input.Recovered_FromVerifiedBytes(Sample(),"p",Sha(Sample()).ToUpperInvariant()).SourceSha256 == Sha(Sample()),"SHA letter case normalized only in metadata");
    }

    private static void OriginalInputs(string packagePath, string loosePath)
    {
        var pakBytes = File.ReadAllBytes(packagePath);
        Check(pakBytes.Length == 3532496 && Sha(pakBytes) == "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0", "original settings package pin");
        var pack = new Pak(pakBytes);
        // Existing allow-field-only selector projection; unrelated configuration bytes are never output or persisted.
        var selectorConfig = pack.Read("\\settings\\xx_config.ini"u8);
        var observed = Obs.Recovered_FromOpenedBytes(selectorConfig, "56c8078171fb3578f5d9aeae90b8382eaf51428d16a9a6414fa007ee27a495e5");
        Check(observed.Recovered_SwitchValue == 0 && observed.Recovered_DeclaredCount == 38, "original allowed selector fields");
        var original = pack.Read("\\settings\\script_init.txt"u8);
        var package = Input.Recovered_FromVerifiedBytes(original,"settings-package","5cff54e112ce8bd35648e7c003bb46f22a1c124b438d9a4d43b27496872e9bb8","4293807c948f80a9ffb9b4f0357b136245fadba7");
        var p = Catalog.Recovered_ReadScriptInit(package,Cold(),[observed]);
        Check(p.Status == Status.ParsedPlain && p.CandidateCount == 2 && p.Recovered_CopyRows().All(x => x.Enable == 1), "actual package source and actual selector: two candidates");
        var loose = Input.Recovered_FromVerifiedBytes(File.ReadAllBytes(loosePath),"loose","1451eca5343a5ec271ac054ebd0e9612361825c199685e177087b2d39859ee72","0850b8135836d26a8ae7d8907ce295dc7d352851");
        var l = Catalog.Recovered_ReadScriptInit(loose,Cold(),[observed]);
        Check(l.Status == Status.ParsedPlain && l.CandidateCount == 0 && l.Recovered_CopyRows().All(x => x.Enable == 0), "actual loose source and actual selector: zero candidates");
        Check(l.Recovered_CopySelectorSourceHashes().Single() == observed.Recovered_SourceSha256 && p.Recovered_CopySelectorSourceHashes().Single() == observed.Recovered_SourceSha256,"actual selector source hash retained");
        Check(!pack.TryFind("\\data\\settings_s.pak.txt"u8,out _), "manifest absent from this original package only");
        Console.WriteLine("Original profiles: loose 2 rows / 0 call candidates; settings-package 2 rows / 2 call candidates; manifest NotSupplied");
    }

    private static int Main(string[] args)
    {
        if (args.Length is not (1 or 3)) { Console.Error.WriteLine("Usage: tests oracle.json [settings_s.pak raw-loose-script_init.txt]"); return 2; }
        Oracle(args[0]); SelectorAndAvailability(); BoundsAndCopies();
        if (args.Length == 3) OriginalInputs(args[1],args[2]);
        Console.WriteLine($"PASS: {_checks} checks; original package/loose inputs={args.Length == 3}; no GS/Lua execution or live registry claims");
        return 0;
    }
}
