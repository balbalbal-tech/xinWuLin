using System.Text;
using Jianxia2.Shared.SourceWorld;

int count = 0;
void Check(bool value, string name) { count++; if (!value) throw new Exception(name); }
void Reject(Action action, string name)
{ count++; try { action(); } catch (InvalidDataException) { return; } throw new Exception("not rejected: " + name); }
string H(char c) => new(c, 64);
var identity = new SourceFixedIdentity(1, SourceFixedWire.Profile, H('a'), H('b'), H('c'), H('d'), H('e'), H('f'));
var init = new SourceFixedInitialization(SourceFixedWire.InitializationProfile, 1, 1, 0, 0);
var template = new SourceFixedWireTemplate(0, H('1'), 42, "fixture-fixed-idle", 900, 1200, null, null, null, init);
var templates = new[] { template };
const string epoch = "acb1d61cb2544ad1a82e349c82a00ffc";
const ulong instanceRaw = 0x1000800000001;
SourceFixedWireInstance Item(int i) => new(i, checked((uint)(910000 + i)), 0, 1,
    SourceFixedWire.FixedOriginKind,
    SourceFixedWire.OriginIdentity(identity, "\\maps\\fixture\\region.dat", H('2'), i, 100 + 80 * i, H('3')),
    "\\maps\\fixture\\region.dat", H('2'), i, 100 + 80 * i, H('3'), i == 0 ? "" : "原记录名", 640, 1024, 5, 0, 7, 0);
SourceFixedRosterBegin Begin(SourceFixedWireInstance[] items) => new(1, identity, epoch, 9, instanceRaw,
    items.Length, (items.Length + 15) / 16, SourceFixedWire.Digest(identity, epoch, 9, instanceRaw, templates, items), templates);
SourceFixedRosterCommit Commit(SourceFixedRosterBegin b) => new(1, epoch, 9, instanceRaw, b.InstanceCount, b.ChunkCount, b.RosterSha256);
Check(Item(0).OriginIdentitySha256 == "bf7285a8c102b08dba0da7c8440ecc2df24a0ab83756e8f0adefb790e21f08b5", "origin BinaryWriter golden vector");
var items = Enumerable.Range(0, 17).Select(Item).ToArray(); var begin = Begin(items); var commit = Commit(begin);
var chunk0 = new SourceFixedRosterChunk(1, epoch, 9, instanceRaw, 0, items.Take(16).ToArray());
var chunk1 = new SourceFixedRosterChunk(1, epoch, 9, instanceRaw, 1, items.Skip(16).ToArray());
long raw = SourceFixedWire.Encode(begin).Length + SourceFixedWire.Encode(chunk0).Length + SourceFixedWire.Encode(chunk1).Length + SourceFixedWire.Encode(commit).Length;
SourceFixedWire.ValidateBegin(begin, identity, instanceRaw);
SourceFixedWire.ValidateChunk(chunk0, begin, 0); SourceFixedWire.ValidateChunk(chunk1, begin, 1);
SourceFixedWire.ValidateCommit(commit, begin, 2, items, raw); Check(true, "complete 17 item, two chunks");
var decoded = SourceFixedWire.Decode<SourceFixedRosterBegin>(SourceFixedWire.Encode(begin));
Check(decoded.Identity == identity && decoded.Templates[0].SourceHp is null && decoded.Templates[0].Initialization.InternalHp == 1, "nullable source separate from engine");
var publicContract = new SourceFixedPublicContract(identity, templates);
SourceFixedWire.ValidatePublicContract(SourceFixedWire.Decode<SourceFixedPublicContract>(SourceFixedWire.Encode(publicContract))); Check(true, "public contract strict roundtrip");
Check(SourceFixedWire.Decode<SourceFixedRosterChunk>(SourceFixedWire.Encode(chunk0)).Instances[0].RecordDisplayName == "", "empty original name retained");
Reject(() => SourceFixedWire.ValidateBegin(begin, identity with { NavigationSha256 = H('0') }, instanceRaw), "full nav identity");
Reject(() => SourceFixedWire.ValidateBegin(begin, identity, instanceRaw + 1), "full instance");
Reject(() => SourceFixedWire.ValidateChunk(chunk1, begin, 0), "out of order");
Reject(() => SourceFixedWire.ValidateChunk(chunk0 with { SelectionEpoch = 10 }, begin, 0), "selection mismatch");
Reject(() => SourceFixedWire.ValidateChunk(chunk0 with { WorldEpoch = Guid.NewGuid().ToString("N") }, begin, 0), "world mismatch");
Reject(() => SourceFixedWire.ValidateChunk(chunk1 with { Instances = Array.Empty<SourceFixedWireInstance>() }, begin, 1), "last chunk exact length");
Reject(() => SourceFixedWire.ValidateCommit(commit, begin, 1, items, raw), "partial roster");
Reject(() => SourceFixedWire.ValidateCommit(commit, begin, 2, items, SourceFixedWire.MaximumRosterPayloadBytes + 1L), "raw whitespace-expanded total");
Reject(() => SourceFixedWire.ValidateCommit(commit with { RosterSha256 = H('0') }, begin, 2, items, raw), "commit digest mismatch");
var changed = items.ToArray(); changed[16] = changed[16] with { RuntimeUid = changed[0].RuntimeUid };
Reject(() => SourceFixedWire.ValidateCommit(commit, begin, 2, changed, raw), "cross chunk duplicate uid");
changed = items.ToArray(); changed[16] = changed[0] with { Ordinal = 16, RuntimeUid = items[16].RuntimeUid };
Reject(() => SourceFixedWire.ValidateCommit(commit, begin, 2, changed, raw), "cross chunk duplicate origin");
changed = items.ToArray(); changed[0] = changed[0] with { Ordinal = 1 };
Reject(() => SourceFixedWire.Digest(identity, epoch, 9, instanceRaw, templates, changed), "absolute ordinal");
changed = items.ToArray(); changed[0] = changed[0] with { RecordOffset = 101 };
Reject(() => SourceFixedWire.Digest(identity, epoch, 9, instanceRaw, templates, changed), "origin metadata forged");
changed = items.ToArray(); changed[0] = changed[0] with { OriginKind = "DynamicAttempt" };
Reject(() => SourceFixedWire.Digest(identity, epoch, 9, instanceRaw, templates, changed), "no fake attempt");
changed = items.ToArray(); changed[0] = changed[0] with { X = float.NaN };
Reject(() => SourceFixedWire.Digest(identity, epoch, 9, instanceRaw, templates, changed), "nonfinite position");
changed = items.ToArray(); changed[0] = changed[0] with { RecordDisplayName = "bad\nname" };
Reject(() => SourceFixedWire.Digest(identity, epoch, 9, instanceRaw, templates, changed), "control name");
changed = items.ToArray(); changed[0] = changed[0] with { RecordDisplayName = "另一个原名" };
Check(SourceFixedWire.Digest(identity, epoch, 9, instanceRaw, templates, changed) != begin.RosterSha256, "record name covered by digest");
Check(SourceFixedWire.Digest(identity, epoch, 9, instanceRaw, new[] { template with { Initialization = init with { InternalHp = 2 } } }, items) != begin.RosterSha256, "new init covered by digest");
Reject(() => SourceFixedWire.ValidatePublicContract(publicContract with { Templates = new[] { template with { Ordinal = 1 } } }), "template ordinal");
Reject(() => SourceFixedWire.ValidatePublicContract(publicContract with { Templates = new[] { template with { Initialization = init with { InternalKind = 1 } } } }), "idle-only init");
Reject(() => SourceFixedWire.ValidatePublicContract(publicContract with { Templates = Enumerable.Repeat(template, 33).ToArray() }), "template budget");
Reject(() => SourceFixedWire.Decode<SourceFixedRosterBegin>(new byte[32769]), "preparse byte budget");
var json = Encoding.UTF8.GetString(SourceFixedWire.Encode(begin));
Reject(() => SourceFixedWire.Decode<SourceFixedRosterBegin>(Encoding.UTF8.GetBytes(json.Insert(1, "\"unknown\":0,"))), "unknown member");
Reject(() => SourceFixedWire.Decode<SourceFixedRosterBegin>(Encoding.UTF8.GetBytes(json.Insert(1, "\"version\":1,"))), "duplicate member");
Reject(() => SourceFixedWire.Decode<SourceFixedRosterBegin>(Encoding.UTF8.GetBytes(json.Replace("\"sourceHp\":null,", ""))), "missing nullable is not unknown");
var empty = Begin(Array.Empty<SourceFixedWireInstance>()); var emptyCommit = Commit(empty);
SourceFixedWire.ValidateCommit(emptyCommit, empty, 0, Array.Empty<SourceFixedWireInstance>(), SourceFixedWire.Encode(empty).Length + SourceFixedWire.Encode(emptyCommit).Length);
Check(true, "empty begin plus commit requires zero chunks");
Console.WriteLine($"PASS {count} pure fixed-wire checks; no runtime allocation/network/game claim.");
