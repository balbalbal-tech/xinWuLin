using System.Text;
using Recovered.GS.Configuration;
int checks = 0;
void Check(bool value) { if (!value) throw new Exception($"check {checks + 1}"); checks++; }
byte[] B(string s) => Encoding.ASCII.GetBytes(s);
var path = New_VnChangeIniCache.OriginalPath;
using var cache = new New_VnChangeIniCache(args[0]);
Check(cache.Unload(path) == 0);
Check(cache.GetData(path, B("72Chg1"), B("nPrizeCount")).Length == 0);
Check(cache.Load(path) == 1 && cache.InspectReferenceCount(path) == 1);
Check(cache.GetData(path, B("72Chg1"), B("nPrizeCount")).SequenceEqual(B("2")));
Check(cache.GetData(path, B("72Chg1"), B("nProbability1")).SequenceEqual(B("0.5")));
Check(cache.GetData(path, B("72Chg1"), B("PrizeElement1")).SequenceEqual(new byte[] { 105,116,101,109,44,50,44,49,44,51,48,52,52,52,44,49,44,44,32,78,173,237,99,32,72,111,97,32,75,104,171,32,49,44,49 }));
Check(cache.Load(path) == 1 && cache.InspectReferenceCount(path) == 2);
Check(cache.Unload(path) == 1 && cache.InspectReferenceCount(path) == 1);
Check(cache.GetData(path, B("72Chg1"), B("nPrizeCount")).SequenceEqual(B("2")));
Check(cache.GetData(path, B("absent"), B("absent")).Length == 0);
Check(cache.Load(path.ToUpperInvariant()) == 0);
Check(cache.Unload(path) == 1 && cache.Unload(path) == 0);
using var absent = new New_VnChangeIniCache(Path.Combine(args[0], "absent-directory"));
Check(absent.Load(path) == 0 && absent.InspectReferenceCount(path) == 0);
cache.Dispose();
try { cache.Load(path); throw new Exception("disposed accepted"); } catch (ObjectDisposedException) { checks++; }
Console.WriteLine($"PASS {checks} actual Ini/cache checks; no Lua handlers executed");
