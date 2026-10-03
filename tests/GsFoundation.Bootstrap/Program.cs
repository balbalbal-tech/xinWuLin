using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Bootstrap;

internal static class Program
{
    private static int _checks, _scenarios;
    private static readonly List<string> Passed = [];
    private static byte[] B(string s) => Encoding.ASCII.GetBytes(s);
    private static void Check(bool ok, string text) { _checks++; if (!ok) throw new Exception(text); Passed.Add(text); }
    private static void Test(string name, Action action) { action(); _scenarios++; Console.WriteLine("PASS " + name); }
    private static SuppliedInput Loose(string path, string text, string label = "fixture-loose") => new(SuppliedInputKind.LooseIni, B(path), B(text), label);
    private static SuppliedInput Config(string text = "[Package]\nPath=\\data\n0=settings_s.pak\n") => Loose("/server_package.ini", text, "fixture-package-config");
    private static SuppliedInput Version(string value = "309") => Loose("/settings/gs_version.ini", "[version]\nGameSvrVerion=" + value + "\n", "fixture-version");
    private static byte[] Package(string path, string text, bool corrupt = false)
    {
        byte[] content = corrupt ? [0] : B(text); int index = 32 + content.Length; var bytes = new byte[index + 16];
        "KAPK"u8.CopyTo(bytes); Put(bytes, 4, 1); Put(bytes, 8, (uint)index); Put(bytes, 12, 32); content.CopyTo(bytes, 32);
        Put(bytes, index, Recovered_KapkArchive.FilenameHash(B(path))); Put(bytes, index + 4, 32);
        Put(bytes, index + 8, corrupt ? 3U : (uint)content.Length); Put(bytes, index + 12, (uint)content.Length | (corrupt ? Recovered_KapkArchive.CompressedMethod : 0));
        Put(bytes, 16, Recovered_KapkArchive.Crc32(bytes.AsSpan(index))); return bytes;
    }
    private static void Put(byte[] bytes, int offset, uint value) => BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(offset), value);
    private static SuppliedInput Pak(string name = "settings_s.pak", string value = "309", bool corrupt = false) =>
        new(SuppliedInputKind.Package, B("/data/" + name), Package("/settings/gs_version.ini", "[version]\nGameSvrVerion=" + value + "\n", corrupt), name);
    private static void Reject(Action action, string text) { bool threw = false; try { action(); } catch (ArgumentException) { threw = true; } Check(threw, text); }
    private static void Synthetic()
    {
        Test("required version success is not ServerReady", () => {
            var r = Recovered_ConfigBootstrap.Inspect([Config(), Pak()]);
            Check(r.ConfigurationReadSuccess && !r.ServerReady, "read success separate from readiness");
            Check(r.RequiredGsVersion.Value == 309 && r.RequiredGsVersion.Key == "GameSvrVerion", "exact typo key and original numeric value");
            Check(r.RequiredGsVersion.File.Origin?.ConfigurationKey == 0 && r.Mounts[0].MountIndex == 0, "package origin traced");
            Check(!r.LifecycleFidelity.ExternalServiceProtocolsImplemented && r.Unsupported.Contains("lifecycle_not_started"), "mechanical unsupported boundaries");
        });
        Test("missing required config and version zero", () => {
            var absent = Recovered_ConfigBootstrap.Inspect([]);
            Check(!absent.ConfigurationReadSuccess && absent.RequiredGsVersion.File.Status == "not_found_in_supplied_sources", "missing inputs fail closed");
            var configAbsent = Recovered_ConfigBootstrap.Inspect([Version()]);
            Check(!configAbsent.ConfigurationReadSuccess && configAbsent.RequiredGsVersion.Value == 309, "package config absence is separate NEW inspection failure");
            foreach (var value in new[] { "0", "", "nonnumeric" }) {
                var r = Recovered_ConfigBootstrap.Inspect([Config(), Version(value)]);
                Check(!r.ConfigurationReadSuccess && r.RequiredGsVersion.File.Status == "required_version_zero", "zero/blank/nonnumeric required value rejected");
            }
            var neg = Recovered_ConfigBootstrap.Inspect([Config(), Version("-1")]);
            Check(neg.ConfigurationReadSuccess && neg.RequiredGsVersion.Value == -1, "original rejects zero, not every nonpositive value");
            var wrong = Recovered_ConfigBootstrap.Inspect([Config(), Loose("/settings/gs_version.ini", "[Version]\nGameSvrVersion=309\n")]);
            Check(!wrong.ConfigurationReadSuccess && wrong.RequiredGsVersion.GetterStatus == 0, "case and misspelling are not silently corrected");
        });
        Test("mount missing/rejected continue and do not alone fail reads", () => {
            var bytes = new byte[32]; "PACK"u8.CopyTo(bytes);
            var r = Recovered_ConfigBootstrap.Inspect([Config("[Package]\nPath=\\data\n0=missing.pak\n1=bad.pak\n2=settings_s.pak\n"),
                new(SuppliedInputKind.Package, "/data/bad.pak"u8, bytes, "rejected-fixture"), Pak()]);
            Check(r.ConfigurationReadSuccess && !r.AllNamedPackagesMounted, "mount completeness separate from read success");
            Check(r.Mounts.Select(m => m.Status).SequenceEqual(new[] { "not_supplied_in_explicit_catalog", "rejected_original_kapk_signature", "mounted" }), "failure then later mount order");
            Check(r.Mounts[2].ConfigurationKey == 2 && r.Mounts[2].MountIndex == 0, "successful mount index excludes failures");
        });
        Test("package enumeration stops at gap/blank and caps at32", () => {
            foreach (var middle in new[] { "", "1=\n" }) {
                var r = Recovered_ConfigBootstrap.Inspect([Config("[Package]\nPath=\\data\n0=settings_s.pak\n" + middle + "2=later.pak\n"), Pak()]);
                Check(r.Mounts.Count == 1 && r.EnumerationStoppedAtKey == 1, "gap/blank does not skip onward");
            }
            string config = "[Package]\nPath=\\data\n" + string.Concat(Enumerable.Range(0, 33).Select(i => i + "=same.pak\n"));
            var full = Recovered_ConfigBootstrap.Inspect([Config(config), Version()]);
            Check(full.Mounts.Count == 32 && full.Mounts[^1].ConfigurationKey == 31 && full.EnumerationStoppedAtKey is null, "exact32 slot bound");
            var repeated = Recovered_ConfigBootstrap.Inspect([Config(config), Pak("same.pak")]);
            Check(repeated.Mounts.Count == 32 && repeated.UniqueMountedArchiveCount == 1 && repeated.AllNamedPackagesMounted, "32 repeated mounts reuse one immutable archive, not32 copies");
            Check(repeated.RequiredGsVersion.File.Origin?.ConfigurationKey == 0, "reuse preserves first mounted key precedence");
        });
        Test("caller labels never determine archive identity", () => {
            var first = new SuppliedInput(SuppliedInputKind.Package, "/data/first.pak"u8, Package("/other.ini", "[unused]\nvalue=1\n"), "duplicate-label");
            var second = new SuppliedInput(SuppliedInputKind.Package, "/data/second.pak"u8, Package("/settings/gs_version.ini", "[version]\nGameSvrVerion=202\n"), "duplicate-label");
            var r = Recovered_ConfigBootstrap.Inspect([Config("[Package]\nPath=\\data\n0=first.pak\n1=second.pak\n"), first, second]);
            Check(r.ConfigurationReadSuccess && r.RequiredGsVersion.Value == 202 && r.RequiredGsVersion.File.Origin?.ConfigurationKey == 1, "same caller SourceId with different paths/bytes cannot alias archives");
            Check(r.UniqueMountedArchiveCount == 2 && r.Mounts[0].Sha256 != r.Mounts[1].Sha256 && r.Mounts[0].SourceId == r.Mounts[1].SourceId, "archive cache keys immutable input identity, not caller label");
        });
        Test("original getter truncation uses63 data bytes", () => {
            string name = new('a', 63);
            var r = Recovered_ConfigBootstrap.Inspect([Config("[Package]\nPath=\\data\n0=" + name + "ignored\n"), Pak(name)]);
            Check(r.ConfigurationReadSuccess && r.Mounts[0].ConfiguredNameHex == Convert.ToHexString(B(name)), "package name64-byte buffer truncates to63");
            string dir = "\\" + new string('b', 62);
            var p = new SuppliedInput(SuppliedInputKind.Package, B(dir + "/settings_s.pak"), Package("/settings/gs_version.ini", "[version]\nGameSvrVerion=309\n"), "long-path");
            var path = Recovered_ConfigBootstrap.Inspect([Config("[Package]\nPath=" + dir + "ignored\n0=settings_s.pak\n"), p]);
            Check(path.ConfigurationReadSuccess && path.PackagePathHex == Convert.ToHexString(B(dir)), "Package Path buffer also truncates to63");
        });
        Test("parse/decode failure never silently falls back", () => {
            var r = Recovered_ConfigBootstrap.Inspect([Config(), Pak(), Loose("/settings/gs_version.ini", "accepted_key_without_equals")]);
            Check(!r.ConfigurationReadSuccess && r.RequiredGsVersion.File.Status == "parse_rejected_no_fallback", "malformed loose selected source not replaced");
            Check(r.RequiredGsVersion.File.Origin?.SourceId == "fixture-loose", "rejected loose provenance retained");
            var decode = Recovered_ConfigBootstrap.Inspect([Config("[Package]\nPath=\\data\n0=broken.pak\n1=settings_s.pak\n"), Pak("broken.pak", corrupt: true), Pak()]);
            Check(!decode.ConfigurationReadSuccess && decode.RequiredGsVersion.File.Status == "selected_source_decode_rejected_no_fallback", "selected corrupt first package cannot use later package");
            var malformed = Recovered_ConfigBootstrap.Inspect([Config("bad_ini_without_equals"), Version()]);
            Check(!malformed.ConfigurationReadSuccess && malformed.PackageConfiguration.Status == "parse_rejected_no_fallback", "malformed package list not silently defaulted");
            var overflow = Recovered_ConfigBootstrap.Inspect([Config(), Version("2147483648")]);
            Check(overflow.RequiredGsVersion.File.Status == "parse_rejected_no_fallback", "NEW bounded atoi overflow rejection");
        });
        Test("source edits change actual value and hash", () => {
            var a = Recovered_ConfigBootstrap.Inspect([Config(), Version("309")]); var b = Recovered_ConfigBootstrap.Inspect([Config(), Version("410")]);
            Check(a.RequiredGsVersion.Value == 309 && b.RequiredGsVersion.Value == 410, "source edit flows to report");
            Check(a.RequiredGsVersion.File.Sha256 != b.RequiredGsVersion.File.Sha256, "source edit changes byte hash");
            Check(b.RequiredGsVersion.File.Origin?.Kind == Jianxia2.Server.GS.Files.Recovered_FileOriginKind.LooseMemory, "loose override reported, no original-authority claim");
        });
        Test("bounded virtual paths and immutable catalog", () => {
            Reject(() => new SuppliedInput(SuppliedInputKind.LooseIni, "/servercfg.ini"u8, [], "forbidden"), "servercfg forbidden before parse");
            Reject(() => Recovered_ConfigBootstrap.Inspect([Config(), Config()]), "duplicate catalog rejected");
            int yielded = 0;
            IEnumerable<SuppliedInput> Infinite() { var item = Config(); while (true) { yielded++; yield return item; } }
            Reject(() => Recovered_ConfigBootstrap.Inspect(Infinite()), "infinite input enumerable fails bounded");
            Check(yielded == 35, "no more than35 input objects consumed before rejecting");
            var raw = B("[version]\nGameSvrVerion=309\n"); var input = new SuppliedInput(SuppliedInputKind.LooseIni, "/settings/gs_version.ini"u8, raw, "immutable"); raw[0] = 0;
            Check(Recovered_ConfigBootstrap.Inspect([Config(), input]).RequiredGsVersion.Value == 309, "catalog defensive ownership");
            foreach (string path in new[] { "", "data", "\\data\\", "\\data\\..\\secret" }) {
                var r = Recovered_ConfigBootstrap.Inspect([Config("[Package]\nPath=" + path + "\n0=settings_s.pak\n"), Pak(), Version()]);
                Check(r.Mounts[0].Status == "unsupported_virtual_path", "unsafe/ambiguous package path is unsupported");
            }
            var missingPath = Recovered_ConfigBootstrap.Inspect([Config("[Package]\n0=settings_s.pak\n"), Pak(), Version()]);
            Check(missingPath.Mounts[0].Status == "unsupported_virtual_path", "missing Path does not invent getcwd fallback");
        });
    }
    public static int Main(string[] args)
    {
        try {
            Synthetic(); object? original = null;
            if (args.Length == 5) {
                var before = args.Take(4).Select(p => SHA256.HashData(File.ReadAllBytes(p))).ToArray();
                var inputs = new[] { new SuppliedInput(SuppliedInputKind.LooseIni, "/server_package.ini"u8, File.ReadAllBytes(args[0]), "original-server-package"),
                    new(SuppliedInputKind.Package, "/data/settings_s.pak"u8, File.ReadAllBytes(args[1]), "original-settings"),
                    new(SuppliedInputKind.Package, "/data/maps_s.pak"u8, File.ReadAllBytes(args[2]), "original-maps"),
                    new(SuppliedInputKind.Package, "/data/serverlist.pak"u8, File.ReadAllBytes(args[3]), "original-serverlist") };
                Test("original explicit package/config inputs", () => {
                    var r = Recovered_ConfigBootstrap.Inspect(inputs); original = r;
                    Check(inputs[0].Sha256 == "7b698beadf13a51bd1e78b2e165e9cc7efb72532a703d974960d74a08ab79b01", "original package config hash");
                    Check(inputs[1].Sha256 == "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0", "original settings hash");
                    Check(inputs[2].Sha256 == "97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585", "original maps hash");
                    Check(inputs[3].Sha256 == "a71eee3d221b7213da36b4755352789d3c7f0fe960b0cd790299e64faa8f760d", "original rejected serverlist hash");
                    Check(r.ConfigurationReadSuccess && !r.ServerReady && r.RequiredGsVersion.Value == 309, "original version read without server startup");
                    Check(r.RequiredGsVersion.File.Sha256 == "9eafb14d3875150aecca7bc03277d8f0c33a87e2de46d2d3c930bac4ed88e586", "exact original gs_version bytes");
                    Check(r.RequiredGsVersion.File.Origin?.ConfigurationKey == 2 && r.RequiredGsVersion.File.Origin.MountIndex == 0, "required version belongs to settings key2/mount0");
                    Check(r.Mounts.Select(m => m.Status).SequenceEqual(new[] { "rejected_original_kapk_signature", "not_supplied_in_explicit_catalog", "mounted", "mounted", "not_supplied_in_explicit_catalog" }), "actual configured5/present3/mounted2/rejected1/not-supplied2");
                    Check(r.EnumerationStoppedAtKey == 5, "first missing original key5 stops scan");
                    for (int i = 0; i < 4; i++) Check(before[i].SequenceEqual(SHA256.HashData(File.ReadAllBytes(args[i]))), "original bytes unchanged " + i);
                });
            } else if (args.Length != 1) throw new ArgumentException("Supply output only, or package-config/settings/maps/serverlist/output explicit filenames");
            File.WriteAllText(args[^1], JsonSerializer.Serialize(new { Passed = true, Scenarios = _scenarios, Checks = _checks, Assertions = Passed, Original = original,
                OriginalGsExecuted = false, WorlddbRead = false, ServerReady = false }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Console.WriteLine($"GS_BOOTSTRAP PASS scenarios={_scenarios} checks={_checks} original_gs_executed=false worlddb_read=false"); return 0;
        } catch (Exception e) { Console.Error.WriteLine(e); return 1; }
    }
}
