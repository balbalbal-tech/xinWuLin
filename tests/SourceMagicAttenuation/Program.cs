using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Recovered.GsSourceMagicAttenuation;

int checks = 0;
void Check(bool ok) { checks++; if (!ok) throw new InvalidOperationException($"assertion {checks}"); }
string json = """
{"schemaVersion":1,"operation":"state_fetter","effectId":103,
"sourceTableSha256":"9024823eb1a87e65056641c008ca037f458c1a46331316f348287efdf9873eea",
"sourceRowSha256":"290c71f542f43ab04bc1098ce25d4481f51d8f7922af69fc359f4ac74824ae8b","sourcePhysicalLine":5,
"parameters":{"beginCount":1,"stableCount":4,"valueBeginPercent":15,"valueStablePercent":75,
"timeBeginPercent":0,"timeStablePercent":75,"validSeconds":5,"minimumFrames":18}}
""";
SourceMagicAttenuationPolicy policy = SourceMagicAttenuationPolicy.Parse(Encoding.UTF8.GetBytes(json));
Check(policy.EffectId == 103 && policy.ValidSeconds == 5 && policy.MinimumFrames == 18);
void Reject(string input)
{
    bool rejected = false;
    try { SourceMagicAttenuationPolicy.Parse(Encoding.UTF8.GetBytes(input)); }
    catch (Exception e) when (e is JsonException or InvalidDataException) { rejected = true; }
    Check(rejected);
}
JsonObject Root() => JsonNode.Parse(json)!.AsObject();
foreach (string name in Root().Select(x => x.Key).ToArray())
{
    var o = Root(); o.Remove(name); Reject(o.ToJsonString());
}
foreach (string name in Root()["parameters"]!.AsObject().Select(x => x.Key).ToArray())
{
    var o = Root(); o["parameters"]!.AsObject().Remove(name); Reject(o.ToJsonString());
    o = Root(); o["parameters"]![name] = o["parameters"]![name]!.GetValue<int>() + 1; Reject(o.ToJsonString());
}
foreach (var pair in new (string Name, JsonNode? Value)[] {
    ("operation",JsonValue.Create("state_freeze")),("effectId",JsonValue.Create(104)),
    ("sourceTableSha256",JsonValue.Create(new string('0',64))),
    ("sourceRowSha256",JsonValue.Create(new string('0',64))),
    ("sourcePhysicalLine",JsonValue.Create(4)),("parameters",null),("operation",null),
    ("schemaVersion",JsonValue.Create(2)),("effectId",JsonValue.Create(103.5)) })
{ var o = Root(); o[pair.Name] = pair.Value; Reject(o.ToJsonString()); }
var extra = Root(); extra["unknown"] = true; Reject(extra.ToJsonString());
extra = Root(); extra["parameters"]!["unknown"] = true; Reject(extra.ToJsonString());
Reject(json.Replace("\"schemaVersion\":1", "\"schemaVersion\":1,\"schemaVersion\":1"));
Reject(json.Replace("\"beginCount\":1", "\"beginCount\":1,\"beginCount\":1"));
Reject(json.Replace("\"beginCount\":1", "\"beginCount\":\"1\""));
Reject("null"); Reject("{}"); Reject(""); Reject(new string(' ',4097));
Reject(json + "false"); Reject(json.Replace("\"effectId\":103", "\"EffectId\":103"));

// Independent instruction model: low EAX/ECX writes and signed magic-constant division.
static int Low(long n) => unchecked((int)(uint)n);
static int Divide100(int ecx)
{
    long wide = (long)ecx * 0x51eb851f;
    int edx = unchecked((int)(wide >> 32));
    return unchecked((edx >> 5) - (ecx >> 31));
}
static SourceMagicAttenuationResult Oracle(int value, int duration, int original, int? count)
{
    if (count.HasValue && count.Value >= 1)
    {
        int clamped = count.Value > 4 ? 4 : count.Value;
        int valueSlope = (75 - 15) / (4 - 1); // IDIV occurs before IMUL in original.
        int valuePercent = Low(15L + Low((long)Low((long)clamped - 1) * valueSlope));
        value = Divide100(Low((long)value * Low(100L - valuePercent)));
        if (original > 0)
        {
            int timeSlope = (75 - 0) / (4 - 1);
            int timePercent = Low((long)Low((long)clamped - 1) * timeSlope);
            duration = Divide100(Low((long)duration * Low(100L - timePercent)));
            if (duration > 0 && duration < 18) duration = 18;
        }
    }
    return original > 0 ? new(value,duration,duration > 0) : new(value,original,true);
}
int[] extremes = [int.MinValue,int.MinValue+1,-100000000,-100,-1,0,1,2,17,18,19,35,36,72,100,int.MaxValue-1,int.MaxValue];
int?[] counts = [null,int.MinValue,-1,0,1,2,3,4,5,int.MaxValue];
foreach (int value in extremes)
foreach (int duration in extremes)
foreach (int original in new[] { int.MinValue,-1,0,1,36,int.MaxValue })
foreach (int? count in counts)
{
    SourceMagicRepeatState? state = count.HasValue ? new(count.Value,1000) : null;
    Check(SourceMagicAttenuation.Apply(policy,value,duration,original,state) == Oracle(value,duration,original,count));
}
uint seed=0x75834012;
int Next() { seed=unchecked(seed*1664525+1013904223);return unchecked((int)seed); }
for (int i=0;i<100000;i++)
{
    int value=Next(), duration=Next(), original=Next(), count=Next();
    Check(SourceMagicAttenuation.Apply(policy,value,duration,original,new(count,0)) == Oracle(value,duration,original,count));
}
int[] pct = [100,85,65,45,25,25];
int[] times = [72,72,54,36,18,18];
for (int i=0;i<6;i++) Check(SourceMagicAttenuation.Apply(policy,100,72,72,new(i,90)) == new SourceMagicAttenuationResult(pct[i],times[i],true));
Check(SourceMagicAttenuation.Apply(policy,1,1,1,new(4,90)) == new SourceMagicAttenuationResult(0,0,false));
Check(SourceMagicAttenuation.Apply(policy,1,4,4,new(4,90)) == new SourceMagicAttenuationResult(0,18,true));
Check(SourceMagicAttenuation.Apply(policy,100,999,-1,new(4,90)).DurationFrames == -1);
Check(SourceMagicAttenuation.Apply(policy,100,999,0,new(4,90)).DurationFrames == 0);
Check(SourceMagicAttenuation.Apply(policy,100,1,1,null).DurationFrames == 1); // floor only after active attenuation
foreach (int now in extremes)
foreach (int expiry in extremes)
foreach (int count in extremes)
{
    var s=new SourceMagicRepeatState(count,expiry);
    var aged=expiry>0 && expiry<=now ? new SourceMagicRepeatState(0,0) : s;
    Check(SourceMagicAttenuation.Age(s,now)==aged);
    Check(SourceMagicAttenuation.AfterApply(policy,s,now,false)==s);
    Check(SourceMagicAttenuation.AfterApply(policy,s,now,true)==new SourceMagicRepeatState(Low((long)count+1),Low((long)now+90)));
}
Check(SourceMagicAttenuation.Age(null,int.MaxValue) is null);
Check(SourceMagicAttenuation.AfterApply(policy,null,10,false) is null);
Check(SourceMagicAttenuation.AfterApply(policy,null,10,true)==new SourceMagicRepeatState(1,100));
Check(SourceMagicAttenuation.Age(new(4,100),99)==new SourceMagicRepeatState(4,100));
Check(SourceMagicAttenuation.Age(new(4,100),100)==new SourceMagicRepeatState(0,0));
Check(SourceMagicAttenuation.Age(new(4,-1),int.MaxValue)==new SourceMagicRepeatState(4,-1));
Check(SourceMagicAttenuation.AfterApply(policy,new(int.MaxValue,0),int.MaxValue,true)==new SourceMagicRepeatState(int.MinValue,unchecked(int.MaxValue+90)));
Console.WriteLine($"PASS SourceMagicAttenuation {checks} checks; pure model only, no GS/NPC execution");
