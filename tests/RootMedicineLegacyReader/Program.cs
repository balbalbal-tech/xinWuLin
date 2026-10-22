using System.Text.Json;
using Jianxia2.BusinessHost;
if(args.Length!=2)throw new ArgumentException("readonly-original-v1-fixture private-v2-fixture");
var old=File.ReadAllBytes(args[0]);var newer=File.ReadAllBytes(args[1]);BusinessStore.Validate(JsonSerializer.Deserialize<OnlineState>(old,BusinessStore.Json)!);
bool rejected=false;try{BusinessStore.Validate(JsonSerializer.Deserialize<OnlineState>(newer,BusinessStore.Json)!);}catch(Exception e)when(e is InvalidDataException or JsonException){rejected=true;}
if(!rejected||!old.SequenceEqual(File.ReadAllBytes(args[0]))||!newer.SequenceEqual(File.ReadAllBytes(args[1])))throw new Exception("legacy owner downgrade or input mutation");
using var document=JsonDocument.Parse(newer);int rejectedVersion=document.RootElement.GetProperty("MobileMetricRecords").EnumerateObject().Select(p=>p.Value.TryGetProperty("RootMedicine",out var r)&&r.ValueKind==JsonValueKind.Object?r.GetProperty("Version").GetInt32():0).Max();
Console.WriteLine($"PASS actual previous Host assembly accepts original v1 and rejects v{rejectedVersion} owner; both inputs unchanged");

V1WireChecks.Print(JsonSerializer.Deserialize<OnlineState>(old,BusinessStore.Json)!);
