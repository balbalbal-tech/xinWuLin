using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using GsAiStaticRecovery.CurrentSelection;

int checks = 0, operations = 0; var rows = new List<object>();
void Eq<T>(T actual, T expected, string why)
{ checks++; if (!EqualityComparer<T>.Default.Equals(actual, expected)) throw new Exception($"{why}: {actual} != {expected}"); }
void Done(string name, string group, Script s, int? value, Actor? actor = null,
    string domain = "valid-access-observation-projection", string? exception = null)
{
    Eq(s.Remaining, 0, name + " exact script completed"); operations += s.Trace.Count;
    string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', s.Trace)))).ToLowerInvariant();
    rows.Add(new { name, group, value, word1390 = actor?.Word1390, byte1392 = actor?.Byte1392,
        operations = s.Trace.Count, traceSha256 = hash, trace = s.Trace, domain, managedException = exception });
}
// Explicit expected native-boundary observations; no source binary is run.
void Lookup(Script s, Map map, Cell cell, int key, int changedKey, int index)
{ s.E("Container.LEA(584)", map); s.E($"Lookup(Map,{key})", new Reply(cell, changedKey)); s.E(cell.Name + ".R32", index); }
foreach (int id in new[] { int.MinValue, -1, 0, 1, 65535, 65536, int.MaxValue })
foreach (int index in new[] { int.MinValue, -1, 0, 1, int.MaxValue })
{
    var s = new Script(); var c = new Container(s); var map = new Map(); var cell = new Cell(s, "Cell");
    bool valid = id is >= 1 and <= 65535;
    if (valid) Lookup(s, map, cell, id, -123, index);
    int actual = CurrentSelectionCore.OwnedSkill56D5EE(c, id, new Native(s));
    Eq(actual, valid && index > 0 ? 1 : 0, "owned canonical result");
    Done($"owned-id{id}-index{index}", "owned", s, actual);
}
foreach (int selector in new[] { 0, 1, 2, 255, 256, 257, -1, -256, int.MinValue, int.MaxValue })
{
    var s = new Script(); int actual = CurrentSelectionCore.OwnedSkillValue4F24E6(new Container(s), 0, selector, new Native(s));
    Eq(actual, 0, "value id0 no lookup"); Done("value-id0-selector" + selector, "value", s, actual);
}
// Offsets are independently specified: for index1, (1+6)*8+8=64 or+9=65.
foreach (var item in new (int Selector, long Offset)[] { (0,64), (1,65), (2,65), (255,65), (256,64), (257,65), (-1,65), (-256,64), (int.MinValue,64), (int.MaxValue,65) })
{
    var s = new Script(); var map = new Map(); var cell = new Cell(s, "Cell"); Lookup(s, map, cell, 7, 0, 1);
    s.E("Container.R8(" + item.Offset + ")", (byte)128);
    int actual = CurrentSelectionCore.OwnedSkillValue4F24E6(new Container(s), 7, item.Selector, new Native(s));
    Eq(actual, 128, "unsigned result and selector low byte"); Done("value-selector" + item.Selector, "value", s, actual);
}
foreach (int id in new[] { int.MinValue, -1, 1, 65535, 65536, int.MaxValue })
{
    var s = new Script(); var map = new Map(); var cell = new Cell(s, "Cell"); Lookup(s, map, cell, id, 0, 1); s.E("Container.R8(65)", (byte)255);
    int actual = CurrentSelectionCore.OwnedSkillValue4F24E6(new Container(s), id, 1, new Native(s));
    Eq(actual, 255, "value only rejects zero id"); Done("value-nonzero-id" + id, "value", s, actual,
        domain: id < 0 || id > 65535 ? "helper-input-and-required-lookup-projection-not-actual-owned-skill-proof" : "valid-access-observation-projection");
}
foreach (int index in new[] { int.MinValue, -1, 0 })
{
    var s = new Script(); var map = new Map(); var cell = new Cell(s, "Cell"); Lookup(s, map, cell, 7, 7, index);
    int actual = CurrentSelectionCore.OwnedSkillValue4F24E6(new Container(s), 7, 1, new Native(s));
    Eq(actual, 0, "nonpositive slot no byte read"); Done("value-index" + index, "value", s, actual);
}
foreach (byte value in new byte[] { 0, 1, 127, 128, 255 })
{
    var s = new Script(); var map = new Map(); var cell = new Cell(s, "Cell"); Lookup(s, map, cell, 7, 7, 1); s.E("Container.R8(64)", value);
    int actual = CurrentSelectionCore.OwnedSkillValue4F24E6(new Container(s), 7, 0, new Native(s));
    Eq(actual, (int)value, "MOVZX byte"); Done("value-byte" + value, "value", s, actual);
}
foreach (var item in new (int Selector, long Offset)[] { (0,17179869232L), (1,17179869233L) })
{
    var s = new Script(); var map = new Map(); var cell = new Cell(s, "Cell"); Lookup(s, map, cell, 7, 7, int.MaxValue); s.E("Container.R8(" + item.Offset + ")", (byte)9);
    int actual = CurrentSelectionCore.OwnedSkillValue4F24E6(new Container(s), 7, item.Selector, new Native(s));
    Eq(actual, 9, "signed64 index plus6 before scale"); Done("value-intmax-index-selector" + item.Selector, "value", s, actual,
        domain: "address-projection-not-proof-of-backing-allocation-validity");
}
foreach (int id in new[] { int.MinValue, -1, 0, 65536, int.MaxValue })
{
    var s = new Script(); var actor = new Actor(s); var c = new Container(s); s.E("Actor.LEA(5336)", c);
    int actual = CurrentSelectionCore.TrySetCurrent5C115E(actor, id, 1, new Native(s));
    Eq(actual, 0, "bad id rejected by owned helper"); Eq(actor.Word1390, (ushort)0x1234, "word unchanged"); Eq(actor.Byte1392, (byte)0x56, "byte unchanged");
    Done("set-invalid-id" + id, "set", s, actual, actor);
}
foreach (int index in new[] { int.MinValue, -1, 0 })
{
    var s = new Script(); var actor = new Actor(s); var c = new Container(s); var map = new Map(); var cell = new Cell(s, "First");
    s.E("Actor.LEA(5336)", c); Lookup(s, map, cell, 7, 999, index);
    int actual = CurrentSelectionCore.TrySetCurrent5C115E(actor, 7, 1, new Native(s));
    Eq(actual, 0, "not owned"); Eq(actor.Word1390, (ushort)0x1234, "word unchanged"); Eq(actor.Byte1392, (byte)0x56, "byte unchanged");
    Done("set-first-index" + index, "set", s, actual, actor);
}
foreach (int level in new[] { int.MinValue, -1, 0 })
{
    var s = new Script(); var actor = new Actor(s); var c = new Container(s); var map = new Map(); var cell = new Cell(s, "First");
    s.E("Actor.LEA(5336)", c); Lookup(s, map, cell, 7, -1, 1);
    int actual = CurrentSelectionCore.TrySetCurrent5C115E(actor, 7, level, new Native(s));
    Eq(actual, 0, "nonpositive level after owned query"); Eq(actor.Word1390, (ushort)0x1234, "word unchanged"); Eq(actor.Byte1392, (byte)0x56, "byte unchanged");
    Done("set-owned-before-level" + level, "set", s, actual, actor);
}
// Distinct cells and changed local keys prove the two lookups are not cached and
// neither helper's local ref-key change mutates the outer setter's captured id.
foreach (var spec in new (string Name,int Id,int Level,int SecondIndex,byte Value,int Expected)[] {
    ("accept-min",1,1,2,1,1), ("equal-limit",7,127,2,127,1), ("below-limit",7,126,2,127,1),
    ("above-limit",7,128,2,127,0), ("zero-value",7,1,2,0,0), ("second-index-zero",7,1,0,0,0),
    ("second-index-negative",7,1,-1,0,0), ("level256-not-truncated-before-compare",7,256,2,255,0),
    ("level-intmax",7,int.MaxValue,2,255,0), ("id32768-level128",32768,128,2,128,1),
    ("id65535-level255",65535,255,2,255,1) })
{
    var s = new Script(); var actor = new Actor(s); var c = new Container(s); var map = new Map(); var first = new Cell(s, "First"); var second = new Cell(s, "Second");
    s.E("Actor.LEA(5336)", c); Lookup(s, map, first, spec.Id, -123, 1);
    s.E("Actor.LEA(5336)", c); Lookup(s, map, second, spec.Id, 65536, spec.SecondIndex);
    if (spec.SecondIndex > 0) s.E("Container.R8(73)", spec.Value); // index2 selector1
    if (spec.Expected != 0) { s.E($"Actor.W16(1390,{spec.Id})"); s.E($"Actor.W8(1392,{spec.Level})"); }
    int actual = CurrentSelectionCore.TrySetCurrent5C115E(actor, spec.Id, spec.Level, new Native(s));
    Eq(actual, spec.Expected, "set acceptance");
    Eq(actor.Word1390, spec.Expected != 0 ? unchecked((ushort)spec.Id) : (ushort)0x1234, "original outer id bits");
    Eq(actor.Byte1392, spec.Expected != 0 ? unchecked((byte)spec.Level) : (byte)0x56, "level bits after comparison");
    if (spec.Name == "id32768-level128") { Eq(unchecked((short)actor.Word1390), (short)-32768, "later signed WORD projection"); Eq(unchecked((sbyte)actor.Byte1392), (sbyte)-128, "later signed BYTE projection"); }
    if (spec.Name == "id65535-level255") { Eq(unchecked((short)actor.Word1390), (short)-1, "later signed WORD projection"); Eq(unchecked((sbyte)actor.Byte1392), (sbyte)-1, "later signed BYTE projection"); }
    Done("set-" + spec.Name, "set", s, actual, actor);
}
// Required lookup effects are not rolled back by a later rejection. These are
// test effects only; no actual native4F3770 body or side effect is asserted.
foreach (string kind in new[] { "first-lookup-mutation-then-reject", "second-lookup-mutation-then-reject", "second-lookup-mutation-then-accept" })
{
    var s = new Script(); var actor = new Actor(s); var c = new Container(s); var map = new Map(); var first = new Cell(s, "First"); var second = new Cell(s, "Second");
    s.E("Actor.LEA(5336)", c); s.E("Container.LEA(584)", map);
    s.E("Lookup(Map,7)", new Reply(first, 7), kind.StartsWith("first-") ? () => { actor.Word1390 = 99; actor.Byte1392 = 33; } : null);
    s.E("First.R32", kind.StartsWith("first-") ? 0 : 1);
    bool accepted = kind.EndsWith("-accept");
    if (!kind.StartsWith("first-"))
    {
        s.E("Actor.LEA(5336)", c); s.E("Container.LEA(584)", map);
        s.E("Lookup(Map,7)", new Reply(second, 7), () => { actor.Word1390 = 99; actor.Byte1392 = 33; });
        s.E("Second.R32", 2); s.E("Container.R8(73)", accepted ? (byte)1 : (byte)0);
    }
    if (accepted) { s.E("Actor.W16(1390,7)"); s.E("Actor.W8(1392,1)"); }
    int actual = CurrentSelectionCore.TrySetCurrent5C115E(actor, 7, 1, new Native(s));
    Eq(actual, accepted ? 1 : 0, "lookup effect does not change source decision");
    Eq(actor.Word1390, accepted ? (ushort)7 : (ushort)99, "no rollback of injected effect");
    Eq(actor.Byte1392, accepted ? (byte)1 : (byte)33, "no rollback of injected effect");
    Done(kind, "lookup-effects", s, actual, actor, "scripted-required-callee-effects-not-recovered-native-behavior");
}
foreach (string kind in new[] { "owned-return-pointer-null", "value-return-pointer-null", "set-first-return-null", "set-second-return-null" })
{
    var s = new Script(); var actor = new Actor(s); var c = new Container(s); var map = new Map(); var first = new Cell(s, "First");
    if (kind.StartsWith("set-")) s.E("Actor.LEA(5336)", c);
    if (kind == "set-second-return-null") { Lookup(s, map, first, 7, -1, 1); s.E("Actor.LEA(5336)", c); }
    s.E("Container.LEA(584)", map); s.E("Lookup(Map,7)", new Reply(null, 0));
    string? exception = null; int? value = null;
    try {
        value = kind == "owned-return-pointer-null" ? CurrentSelectionCore.OwnedSkill56D5EE(c, 7, new Native(s)) :
            kind == "value-return-pointer-null" ? CurrentSelectionCore.OwnedSkillValue4F24E6(c, 7, 1, new Native(s)) :
            CurrentSelectionCore.TrySetCurrent5C115E(actor, 7, 1, new Native(s));
    } catch (NullReferenceException) { exception = nameof(NullReferenceException); }
    Eq(exception, nameof(NullReferenceException), "no added null-to-zero behavior"); Eq(value, null, "no original/native result asserted");
    Eq(actor.Word1390, (ushort)0x1234, "word unchanged"); Eq(actor.Byte1392, (byte)0x56, "byte unchanged");
    Done(kind, "negative-domain", s, value, actor, "outside-valid-pointer-domain-no-native-fault-or-return-claim", exception);
}
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", source = "self-written-injected-tests-not-original-execution",
    scenarios = rows.Count, checks, strictBoundaryOperations = operations, requiredSignatures = 7,
    unknownNativeCallees = 1, originalExecuted = false, originalEmulated = false,
    directSetterWriteOffsets = new[] { "0x1390", "0x1392" }, nativeCalleeEffectsNotRecovered = true,
    productionAdapterProvided = false, cases = rows
}, new JsonSerializerOptions { WriteIndented = true }));
