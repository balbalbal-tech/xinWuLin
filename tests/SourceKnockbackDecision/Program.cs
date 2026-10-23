using Jianxia2.Gs.SourceKnockbackDecision;
using System.Text.Json;

int checks = 0;
void Check(bool condition, string label) { checks++; if (!condition) throw new Exception(label); }
// Oracle uses an independently expressed unsigned ordering and floor division,
// not a copied C# branch body or the production helpers.
bool SignedLess(int a, int b) => unchecked((uint)(a ^ int.MinValue)) < unchecked((uint)(b ^ int.MinValue));
int Floor(int n, int divisor) => (int)Math.Floor((double)n / divisor);
int[] bounds = [int.MinValue, int.MinValue + 1, -129, -128, -1, 0, 1, 2, 3, 4, 7, 8, 9, 15, 16, 31, 32, 63, 64, 127, 128, 255, int.MaxValue - 1, int.MaxValue];
foreach (int value in bounds)
foreach (int immunity in bounds)
foreach (uint seed in new uint[] { 0, 1, 99, 100, 65535, 0x80000000, uint.MaxValue })
foreach (byte direction in new byte[] { 0, 31, 63, 127, 128, 255 })
{
    var actual = KnockbackStepDecision.InspectImmunity(value, immunity, seed, direction);
    if (!SignedLess(0, value))
    {
        Check(actual == new KnockbackImmunityTrace(KnockbackImmunityResult.NonPositiveValue, seed, 0, null, null, null, null), "nonpositive/no RNG or event");
        continue;
    }
    uint after = (uint)(((ulong)seed * 0xf25UL + 0x7385UL) % 4294967296UL);
    int draw = (int)(after % 100);
    int clamp = immunity < 0 ? 0 : immunity > 100 ? 100 : immunity;
    bool immune = SignedLess(draw, clamp);
    Check(actual.StateAfter == after && actual.DrawCount == 1 && actual.Draw == draw && actual.ClampedImmunity == clamp, "exact uint32 random trace");
    Check(actual.Result == (immune ? KnockbackImmunityResult.Immune : KnockbackImmunityResult.RequestEvent10), "strict probability boundary");
    Check(actual.RequestedValue == (immune ? null : value) && actual.RequestedDirectionByte == (immune ? null : (int)(direction < 128 ? direction : direction - 256)), "event raw arguments only");
}
// Every draw value must occur; threshold equality must NOT suppress the request.
var seeds = new Dictionary<int,uint>();
for (uint seed = 0; seed < 10000 && seeds.Count < 100; seed++)
    seeds.TryAdd((int)((((ulong)seed * 3877 + 29573) % 4294967296UL) % 100), seed);
Check(seeds.Count == 100, "all probability residues");
foreach(var pair in seeds)
{
    Check(KnockbackStepDecision.InspectImmunity(9,pair.Key,pair.Value,63).Result == KnockbackImmunityResult.RequestEvent10, "draw == probability");
    Check(KnockbackStepDecision.InspectImmunity(9,pair.Key+1,pair.Value,63).Result == KnockbackImmunityResult.Immune, "draw < probability");
}
foreach(int value in bounds)
foreach(int counter in bounds)
foreach(int kind in new[] { 0, 3, 5, int.MinValue })
foreach(int direction in new[] { 0, 63, 128, 255, 256, -1, int.MinValue, int.MaxValue })
{
    var actual = KnockbackStepDecision.SelectMovement(true,kind,counter,value,direction);
    var selection = kind == 3 ? KnockbackMovementSelection.SuppressedKind3
        : !SignedLess(counter,value) ? KnockbackMovementSelection.CounterReachedEventValue : KnockbackMovementSelection.RequestRawStep;
    int? raw = selection != KnockbackMovementSelection.RequestRawStep ? null
        : SignedLess(Floor(value,4),counter) ? 7 : SignedLess(Floor(value,2),counter) ? 15 : 30;
    int low = direction & 255;
    int? signedByte = raw == null ? null : low < 128 ? low : low-256;
    Check(actual.Selection == selection && actual.StepParameter == raw && actual.DirectionByte == signedByte,"raw movement instruction oracle");
    Check(KnockbackStepDecision.SelectMovement(false,kind,counter,value,direction) == new KnockbackRawStep(KnockbackMovementSelection.NotState9,null,null),"replaced state not evaluated");
}
foreach(int limit in bounds)
foreach(int counter in bounds)
foreach(bool flag in new[]{false,true})
foreach(int kind in new[]{3,5,7})
foreach(int eventType in new[]{10,11,0})
{
    var expected = SignedLess(counter,limit) || flag && kind==5 ? KnockbackTerminalSelection.KeepState
        : flag ? KnockbackTerminalSelection.Call5Ba0E0
        : eventType==11 ? KnockbackTerminalSelection.Call5Ba460 : KnockbackTerminalSelection.Call5B6276;
    Check(KnockbackStepDecision.SelectTerminal(true,counter,limit,flag,kind,eventType)==expected,"post-movement terminal oracle");
    Check(KnockbackStepDecision.SelectTerminal(false,counter,limit,flag,kind,eventType)==KnockbackTerminalSelection.NotState9,"canceled callback not resurrected");
}
// Source52's 9 is a raw counter limit, NOT nine metres/milliseconds.
int[] expected9 = [30,30,30,7,7,7,7,7,7];
for(int count=0;count<=9;count++)
{
    Check(KnockbackStepDecision.SelectMovement(true,0,count,9,63).StepParameter == (count==9?null:expected9[count]),"raw nine-count path");
    Check(KnockbackStepDecision.SelectTerminal(true,count,9,false,0,10)==(count==9?KnockbackTerminalSelection.Call5B6276:KnockbackTerminalSelection.KeepState),"exact terminal equality");
}
// Preserve unreachable half-speed branch for positive values; do not repair it.
for(int value=1;value<=512;value++)
for(int count=0;count<value;count++)
    Check(KnockbackStepDecision.SelectMovement(true,0,count,value,0).StepParameter!=15,"positive-value shadowed branch retained");
// Movement can change the post-call state. Deliberately feed different snapshots.
Check(KnockbackStepDecision.SelectMovement(true,0,9,15,0).Selection==KnockbackMovementSelection.RequestRawStep,"movement request before side effect");
Check(KnockbackStepDecision.SelectTerminal(false,9,15,false,0,10)==KnockbackTerminalSelection.NotState9,"post-call replacement honored independently");
Check(KnockbackStepDecision.SelectTerminal(true,9,9,true,5,10)==KnockbackTerminalSelection.KeepState,"flag5 kind5 does not falsely retire");
Console.WriteLine(JsonSerializer.Serialize(new { checks, passed=true, scope="Pure supplied-input decisions; no original GS execution, queue, movement, terrain or skill activation" }));
