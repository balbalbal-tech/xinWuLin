using Recovered.GS.Configuration;
using System.Text;
int checks = 0;
void Check(bool value) { if (!value) throw new Exception($"check {checks + 1}"); checks++; }
string original = args[0], output = args[1];
if (Directory.Exists(output)) throw new IOException("fresh test directory required");
Directory.CreateDirectory(output);
var actual = New_ServerRealmConfiguration.Load(original);
Check(actual.FileLoaded && actual.SourceSha256 == "8546c40e0c831407ad6cf0cb3d680c33ddce038189a0898d936160b12f34a40e");
Check(actual.GetRealmType() == (0, 0) && actual.RealmTypeReadStatus == 0 && actual.IsMatchRealmReadStatus == 0);
var missing = New_ServerRealmConfiguration.Load(Path.Combine(output, "absent.ini"));
Check(!missing.FileLoaded && missing.SourceSha256 is null && missing.FileReadFailure is not null && missing.GetRealmType() == (0, 0));
foreach (var entry in new[] { ("TrUe", 1), ("FALSE", 0), ("1", 1), ("0", 0), ("yEs", 1), ("No", 0) })
{
    var ini = new KIniFile(Encoding.ASCII.GetBytes($"[Server]\nIsMatchRealm={entry.Item1}\n"));
    int result = 73;
    Check(ini.Recovered_GetBoolean("Server"u8, "IsMatchRealm"u8, ref result) == 1 && result == entry.Item2);
}
foreach (string value in new[] { "2", " true", "true trailing", "trueeeeeeeeeeeeeeeee" })
{
    var ini = new KIniFile(Encoding.ASCII.GetBytes($"[Server]\nIsMatchRealm={value}\n"));
    int result = 73;
    Check(ini.Recovered_GetBoolean("Server"u8, "IsMatchRealm"u8, ref result) == 0 && result == 73);
}
string config = Path.Combine(output, "servercfg.ini");
File.WriteAllText(config, "[Server]\nRealmType=-27suffix\nIsMatchRealm=YES\n", new UTF8Encoding(false));
var configured = New_ServerRealmConfiguration.Load(config);
Check(configured.FileLoaded && configured.GetRealmType() == (-27, 1) && configured.RealmTypeReadStatus == 1 && configured.IsMatchRealmReadStatus == 1);
File.WriteAllText(config, "[Server]\nRealmType=14\nIsMatchRealm=2\n", new UTF8Encoding(false));
Check(configured.GetRealmType() == (-27, 1)); // immutable startup snapshot
Check(New_ServerRealmConfiguration.Load(config).GetRealmType() == (14, 0));
Console.WriteLine($"PASS {checks} realm configuration checks; no Lua or business handler executed");
