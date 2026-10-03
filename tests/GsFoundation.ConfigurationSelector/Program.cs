using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Recovered.GS.ConfigurationSelector;
using Obs = Recovered.GS.ConfigurationSelector.Recovered_SelectorObservation;
using Selector = Recovered.GS.ConfigurationSelector.Recovered_TableSelector;
using Route = Recovered.GS.ConfigurationSelector.Recovered_LoadRoute;
using Pak = Jianxia2.GS.Recovered_KapkArchive;

internal static class Program
{
    private static int _checks;
    private static byte[] P => "\\settings\\npcs.txt"u8.ToArray();
    private static byte[] A(string s) => Encoding.ASCII.GetBytes(s); // synthetic literals/metadata only
    private static string Hex(byte[] b) => Convert.ToHexString(b).ToLowerInvariant();
    private static string Sha(byte[] b) => Hex(SHA256.HashData(b));
    private static byte[] H(string s) => Convert.FromHexString(s);
    private static Selector Cold() => new(Recovered_InitialState.ProvenColdStart);
    private static Obs Present(byte[] b) => Obs.Recovered_FromOpenedBytes(b, Sha(b));
    private static byte[] Config(int? mode = 1, int count = 1, string path = "\\settings\\npcs.txt") =>
        A("[Main]\n" + (mode.HasValue ? "Switch=" + mode + "\n" : "") + "[FilePath_X]\nCount=" + count + "\nX_1=" + path);
    private static void Check(bool value, string label) { if (!value) throw new InvalidOperationException("FAIL: " + label); _checks++; }
    private static void Reject<T>(Action action, string label) where T:Exception
    {
        try { action(); } catch(T) { _checks++; return; }
        throw new InvalidOperationException("FAIL: expected " + typeof(T).Name + ": " + label);
    }
    private static Obs Observation(JsonElement j) => j.GetProperty("kind").GetString() == "missing"
        ? Obs.Recovered_KnownOpenFailure()
        : Obs.Recovered_FromOpenedBytes(H(j.GetProperty("rawHex").GetString()!), j.GetProperty("sha256").GetString()!);
    private static Route Expected(string route) => route switch
    {
        "plain-parser" => Route.PlainParserSelected, "unsupported-transform" => Route.UnsupportedTransform,
        "table-open-failed" => Route.TableOpenFailed, "empty-table-success" => Route.EmptyTableSuccess,
        "stream-read-failed" => Route.StreamReadFailed, "writable-outside-scope" => Route.UnsupportedWritable,
        _ => throw new InvalidOperationException("Unknown oracle route")
    };
    private static void Oracle(string filename)
    {
        byte[] raw = File.ReadAllBytes(filename);
        Check(Sha(raw) == "8d8f9ee1f874552fbfd163f5cb2b86e3b1f253cbcf1650eafbf2a51181644861", "fixed oracle digest");
        using var doc = JsonDocument.Parse(raw); var root = doc.RootElement;
        Check(root.GetProperty("referenceSha256").GetProperty("selector").GetString() == "5b334e47af6fa79a1c9b4e879f03660e32be4aedaacf4c727df089798dc50917", "selector oracle identity");
        Check(root.GetProperty("referenceSha256").GetProperty("ini").GetString() == "b07c8b768615f6d22ed45d273975fd0d91ab8e716cf0472998f13a5d1909a9c1", "INI oracle identity");
        Check(root.GetProperty("cases").GetArrayLength() == 36, "case inventory");
        foreach (var c in root.GetProperty("cases").EnumerateArray())
        {
            var selector = Cold(); Check(selector.Recovered_GetState() == new Recovered_SelectorState(true,false,false,0,0), "cold initial state");
            foreach (var step in c.GetProperty("steps").EnumerateArray())
            {
                switch (step.GetProperty("op").GetString())
                {
                    case "load":
                        var observations = step.GetProperty("observations").EnumerateArray().Select(Observation).ToArray();
                        var got = selector.Recovered_EvaluateLoad(H(step.GetProperty("pathHex").GetString()!), observations,
                            !step.TryGetProperty("table_open",out var opened) || opened.GetBoolean(),
                            step.TryGetProperty("writable",out var writable) && writable.GetBoolean(),
                            step.TryGetProperty("byte_count",out var count) ? count.GetInt64() : 1,
                            !step.TryGetProperty("read_success",out var read) || read.GetBoolean());
                        var result = step.GetProperty("result");
                        Check(got.Route == Expected(result.GetProperty("route").GetString()!), "original control route");
                        Check(got.SelectedTransform == result.GetProperty("selected_transform").GetBoolean(), "factory flag fixed");
                        break;
                    case "initialize":
                        Check(selector.Recovered_InitializeKnown(Observation(step.GetProperty("observation"))) == step.GetProperty("result").GetBoolean(), "internal original init semantics");
                        break;
                    case "select-null": Check(selector.Recovered_SelectKnownPath(null) == step.GetProperty("result").GetBoolean(), "null selector path before init"); break;
                    default: throw new InvalidOperationException("Unknown oracle operation");
                }
                var state = step.GetProperty("state"); var actual = selector.Recovered_GetState();
                Check(actual.Initialized == state.GetProperty("inited").GetBoolean() && actual.DecodeMode == state.GetProperty("decodeMode").GetBoolean(), "state booleans");
                Check(actual.KeptPathCount == state.GetProperty("pathCount").GetInt32() && actual.InitializationAttempts == state.GetProperty("attempts").GetInt64(), "state path count / attempts");
            }
        }
    }
    private static void UnknownAndBudgets()
    {
        var on = Present(Config()); var off = Present(Config(0)); var missing = Obs.Recovered_KnownOpenFailure();
        var unknown = new Selector(Recovered_InitialState.UnknownWarmState);
        Check(unknown.Recovered_EvaluateLoad(P,[missing,missing]).Route == Route.UnsupportedUnknownState, "unknown warm not cold missing");
        Check(unknown.Recovered_GetState().InitializationAttempts == 0, "unknown state does not initialize");
        var s=Cold();var r=s.Recovered_EvaluateLoad(P,[]);
        Check(r.Route==Route.UnsupportedObservationBudget && r.SelectedTransform is null && r.ObservationsConsumed==0,"no observation is not missing");
        r=Cold().Recovered_EvaluateLoad(P,[missing]);Check(r.Route==Route.UnsupportedObservationBudget && r.SelectedTransform==false,"stream budget not implicit missing");
        r=Cold().Recovered_EvaluateLoad(P,[Obs.Recovered_Unknown()]);Check(r.Route==Route.UnsupportedUnknownObservation && r.SelectedTransform is null,"unknown source blocks factory classification");
        s=Cold();r=s.Recovered_EvaluateLoad(P,[missing,Obs.Recovered_Unknown()]);
        Check(r.Route==Route.UnsupportedUnknownObservation && r.SelectedTransform==false && s.Recovered_GetState().InitializationAttempts==1,"unknown stream observation distinct from known failure");
        s=Cold();s.Recovered_EvaluateLoad(P,[off]);r=s.Recovered_EvaluateLoad(P,[Obs.Recovered_Unknown()]);
        Check(r.Route==Route.PlainParserSelected && r.ObservationsConsumed==0 && s.Recovered_GetState().InitializationAttempts==1,"cached state ignores unused unknown, no refresh");
        Check(unknown.Recovered_EvaluateLoad(P,[],tableOpened:false).Route==Route.TableOpenFailed,"missing table precedes selector state");
        Check(unknown.Recovered_EvaluateLoad(P,[],writable:true).Route==Route.UnsupportedWritable,"writable does not use selector");
        Reject<ArgumentException>(()=>Present(Config(count:10001)),"Count budget");
        Reject<ArgumentException>(()=>Obs.Recovered_FromOpenedBytes(new byte[8*1024*1024+1],new string('0',64)),"input budget before copy");
        Reject<ArgumentException>(()=>Cold().Recovered_EvaluateLoad(new byte[8*1024*1024+1],[]),"query budget");
        Reject<ArgumentException>(()=>Cold().Recovered_EvaluateLoad(P,[missing,missing,missing]),"observation budget");
        Reject<ArgumentException>(()=>Cold().Recovered_EvaluateLoad(P,[null!]),"null not silently missing");
        Reject<ArgumentException>(()=>Cold().Recovered_EvaluateLoad([1,0,2],[]),"NUL query");
        Reject<ArgumentNullException>(()=>Cold().Recovered_EvaluateLoad(null!,[]),"null query rejected at new load boundary");
        Reject<ArgumentOutOfRangeException>(()=>Cold().Recovered_EvaluateLoad(P,[],byteCount:-1),"negative size");
        Reject<ArgumentOutOfRangeException>(()=>new Selector((Recovered_InitialState)99),"invalid initial state");
        Reject<ArgumentException>(()=>Obs.Recovered_FromOpenedBytes(Config(),new string('0',64)),"source mismatch is not missing");
        Reject<ArgumentException>(()=>Obs.Recovered_FromOpenedBytes(Config(),"unknown"),"unproven hash rejected");
        Reject<ArgumentException>(()=>Present(A("BadLineWithoutEquals")),"malformed INI not missing");
        Reject<ArgumentException>(()=>Present(A("[Main]\nSwitch=2147483648")),"unsafe numeric overflow");
        Reject<ArgumentException>(()=>Present([1,0,2]),"NUL config");
        Reject<ArgumentNullException>(()=>Obs.Recovered_FromOpenedBytes(null!,new string('0',64)),"null config");
        Reject<ArgumentException>(()=>unknown.Recovered_InitializeKnown(on),"unknown state internal guard");
        s=Cold();Reject<ArgumentException>(()=>s.Recovered_InitializeKnown(Obs.Recovered_Unknown()),"unknown observation internal guard");
        s=Cold();r=s.Recovered_EvaluateLoad(P,[Present([])]);
        Check(r.Route==Route.PlainParserSelected && r.ObservationsConsumed==1,"opened empty config is valid, not missing");
        Check(s.Recovered_GetState().Initialized && s.Recovered_GetState().InitializationAttempts==1,"opened empty config caches successful defaults");
        var countMissing=Present(A("[Main]\nSwitch=1\n[FilePath_X]\nX_1=listed"));
        Check(countMissing.Recovered_DeclaredCount==0 && countMissing.Recovered_KeptPathCount==0,"missing Count defaults to zero despite X_1");
        Check(Cold().Recovered_EvaluateLoad(A("listed"),[countMissing]).Route==Route.PlainParserSelected,"missing Count means no match");
        var caseKey=Present(A("[Main]\nSwitch=1\n[FilePath_X]\nCount=1\nx_1=listed"));
        Check(caseKey.Recovered_KeptPathCount==0,"path key lookup is uppercase X_ case-sensitive");
        var dense=new StringBuilder("[Main]\nSwitch=1\n[FilePath_X]\nCount=10000\n");
        for(int i=1;i<=10000;i++)dense.Append("X_").Append(i).Append("=x\n");
        var large=Present(A(dense.ToString()));s=Cold();s.Recovered_InitializeKnown(large);
        Check(s.Recovered_GetState().KeptPathCount==10000,"exact path budget supported");
        Reject<ArgumentException>(()=>s.Recovered_InitializeKnown(on),"cumulative internal path budget");
        Check(s.Recovered_GetState().KeptPathCount==10000 && s.Recovered_CopySourceHashes().Length==1,"budget rejection does not partially append source/path state");
        s=Cold();for(int i=0;i<32;i++)s.Recovered_InitializeKnown(Present(A("[Main]\nSwitch=0\n;synthetic revision "+i)));
        Reject<ArgumentException>(()=>s.Recovered_InitializeKnown(Present(A("[Main]\nSwitch=0\n;synthetic revision 33"))),"source history budget");
    }
    private static void OwnershipAndScope()
    {
        byte[] bytes=Config();string hash=Sha(bytes);var observation=Obs.Recovered_FromOpenedBytes(bytes,hash);bytes[^1]=(byte)'X';
        Check(observation.Recovered_CopyKeptPath(0).AsSpan().SequenceEqual(P),"observation owns allowed bytes");
        var path=observation.Recovered_CopyKeptPath(0);path[0]=0;
        Check(observation.Recovered_CopyKeptPath(0).AsSpan().SequenceEqual(P),"allowed path output is defensive");
        var s=Cold();var query=P;s.Recovered_EvaluateLoad(query,[observation]);query[0]=0;
        Check(s.Recovered_EvaluateLoad(P,[]).Route==Route.UnsupportedTransform,"state owns copied path");
        var hashes=s.Recovered_CopySourceHashes();hashes[0]="changed";
        Check(s.Recovered_CopySourceHashes()[0]==hash,"source hash output defensive");
        var synthetic=Present(A("[Main]\nSwitch=0\n[FilePath_X]\nCount=0\n[Ignored]\nMarker=SYNTHETIC_UNRELATED_FIELD"));
        Check(synthetic.Recovered_KeptPathCount==0,"unrelated field not projected");
        Check(!typeof(Obs).GetFields(BindingFlags.Instance|BindingFlags.NonPublic).Any(f=>f.FieldType==typeof(byte[]) || f.FieldType.FullName=="Recovered.GS.Configuration.KIniFile"),"no original bytes or complete reader retained");
        Check(!typeof(Selector).GetMethods(BindingFlags.Public|BindingFlags.Instance).Any(m=>m.Name.Contains("Initialize")||m.Name.Contains("Reset")||m.Name.Contains("Reload")),"no public hot reload");
        Check(typeof(Selector).GetFields(BindingFlags.Instance|BindingFlags.NonPublic).All(f=>!f.Name.Contains("key",StringComparison.OrdinalIgnoreCase)),"no cipher key field");
        s=Cold();var off=Present(Config(0));Parallel.For(0,100,_=>
        {
            if(s.Recovered_EvaluateLoad(P,[off]).Route!=Route.PlainParserSelected)throw new InvalidOperationException("serialized calls diverged");
        });
        Check(s.Recovered_GetState().InitializationAttempts==1 && s.Recovered_GetState().KeptPathCount==1,"NEW serialized lazy init only once");
    }
    private static void OriginalProjection(string evidencePath,string? packagePath)
    {
        var metadata=File.ReadAllBytes(evidencePath);
        Check(Sha(metadata)=="0c1e7cb6c4f6a830f0f170eacf31844f6f939b00f36a34123a85375305beaeea","committed allowed-field source evidence");
        using var doc=JsonDocument.Parse(metadata);var root=doc.RootElement;
        Check(root.GetProperty("gitBlobSha1").GetString()=="1b732fe27f3febfd19621116fbdcd190c7f61bcd","fixed loose source blob");
        Check(root.GetProperty("package").GetProperty("decodedBlobMatchesLoose").GetBoolean(),"source audit proves same loose/package bytes");
        if(packagePath is null){Console.WriteLine("Original package not supplied; actual-member test NOT RUN");return;}
        byte[] package=File.ReadAllBytes(packagePath);
        Check(Sha(package)=="3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0","original package SHA256");
        byte[] member=new Pak(package).Read("\\settings\\xx_config.ini"u8);
        string hash=Sha(member);Check(member.Length==1717 && hash==root.GetProperty("sha256").GetString(),"original config member identity");
        Check(Hex(SHA1.HashData(A("blob 1717\0").Concat(member).ToArray()))==root.GetProperty("gitBlobSha1").GetString(),"member independently matches original loose Git blob");
        var observation=Obs.Recovered_FromOpenedBytes(member,hash);
        Check(observation.Recovered_SwitchStatus==1 && observation.Recovered_SwitchValue==0 && observation.Recovered_DeclaredCount==38 && observation.Recovered_KeptPathCount==38,"original allowed control fields");
        var expected=root.GetProperty("projection").EnumerateArray().Where(x=>x.GetProperty("key").GetString()!.StartsWith("X_",StringComparison.Ordinal)).ToArray();
        for(int i=0;i<38;i++)Check(observation.Recovered_CopyKeptPath(i).AsSpan().SequenceEqual(H(expected[i].GetProperty("valueHex").GetString()!)),"original allowed path projection");
        var s=Cold();Check(s.Recovered_EvaluateLoad(P,[observation]).Route==Route.PlainParserSelected,"fixed original cold Switch0 plain selection");
        Check(s.Recovered_CopySourceHashes().SequenceEqual(new[]{hash}),"only original source hash retained");
        Array.Fill(member,(byte)0);Check(s.Recovered_GetState().KeptPathCount==38 && observation.Recovered_CopyKeptPath(0).AsSpan().SequenceEqual(P),"member mutation cannot alter projected state");
        Console.WriteLine("PASS original package member and loose blob identity; 40 allowed fields only; body never exported");
    }
    private static int Main(string[] args)
    {
        try
        {
            if(args.Length is <2 or >3)throw new ArgumentException("Provide oracle.json, committed selector-source.json, optionally original settings_s.pak.");
            Oracle(args[0]);UnknownAndBudgets();OwnershipAndScope();OriginalProjection(args[1],args.Length==3?args[2]:null);
            Console.WriteLine($"PASS: {_checks} checks; 36 pinned Python cases / 39 steps plus unknown-state, ownership, budget and source checks");
            Console.WriteLine("No cipher, keys, full selector-config export, Python subprocess, original executable/library or service execution");return 0;
        }
        catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}
