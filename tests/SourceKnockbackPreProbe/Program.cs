using System.Text.Json;
using Jianxia2.Server.GS.MovementProbe;
using Jianxia2.Server.GS.WalkStep;

int checks = 0;
void Check(bool value, string name) { checks++; if (!value) throw new InvalidOperationException(name); }
KnockbackPreProbeInput Seed() => new(9, 0, 0, 0, 0, 7, 15, 16384, 16384, 0, 7);
KnockbackPreProbeResult Run(KnockbackPreProbeInput input, Terrain? terrain = null) =>
    Recovered_KnockbackPreProbe.Evaluate(input, terrain ?? new Terrain());
void Unexecuted(KnockbackPreProbeResult result)
{
    Check(!result.CommitExecuted && !result.PostHelperStateKnown, "No native tail or post-state claim");
}
var throwing = new Terrain { ThrowUnexpected = true };
foreach (int step in new[] { int.MinValue, -1, 0, 1, 31, 32, int.MaxValue })
foreach (var fields in new[] { (2, 0u), (0, 0x400000u), (-1, uint.MaxValue) })
{
    var r = Run(Seed() with { AttributeA8 = fields.Item1, Flags1448 = fields.Item2,
        StepParameter = step, RegionIndex = -1, DirectionOperand = 255 }, throwing);
    Check(r.Status == KnockbackPreProbeStatus.SourceEarlyReturn && r.SourceReturn == 1 && r.FacingProposal is null,
        "Suppression precedes step, negative region, direction and terrain"); Unexecuted(r);
}
Check(throwing.Reads == 0, "Suppression has no terrain reads");
foreach (int step in new[] { int.MinValue, -1, 0 })
{
    var r = Run(Seed() with { StepParameter = step }, throwing);
    Check(r.SourceReturn == 0 && r.FacingProposal is null && throwing.Reads == 0, "Nonpositive early return");
}
var negativeRegion = Run(Seed() with { RegionIndex = -1 }, throwing);
Check(negativeRegion.SourceReturn == 0 && negativeRegion.FacingProposal is null, "Negative region precedes facing");

// Independent signed-byte interpretation, not a cast copied from production.
int SignedByte(int raw) { int b = (int)(unchecked((uint)raw) & 255u); return b < 128 ? b : b - 256; }
int[] steps = [1, 7, 15, 30, 31, 32, 32768, 65536, int.MaxValue];
foreach (int raw in Enumerable.Range(-256, 768).Concat(new[] { int.MinValue, int.MaxValue }))
foreach (int step in steps)
foreach (int action in new[] { 0, 1, 5, 6, 9, int.MinValue })
{
    var terrain = new Terrain();
    var r = Run(Seed() with { DirectionOperand = raw, StepParameter = step, Action140 = action }, terrain);
    int d = SignedByte(raw); int facingValue = d <= 31 ? d + 32 : d - 32;
    sbyte? expectedFacing = action is 5 or 9 ? (sbyte)SignedByte(facingValue) : null;
    Check(r.FacingProposal == expectedFacing, "Exact low-byte source facing independent of probe");
    Check(r.ClampedStep == (step < 31 ? step : 31), "Positive clamp31 including intMax");
    if (d < 0 || d >= 64)
    {
        Check(r.Status == KnockbackPreProbeStatus.Unsupported && r.SourceReturn is null &&
            r.DeltaFixedX is null && terrain.Reads == 0, "Unsupported direction not modulo/fake return");
    }
    else
    {
        Check(r.Status == KnockbackPreProbeStatus.ContinueToUnimplementedCommit && r.SourceReturn is null &&
            r.Probe?.SourceCode == 0, "Real recovered clear probe only permits continuation");
        Check(r.DeltaFixedX is >= -31744 and <= 31744 && r.DeltaFixedY is >= -31744 and <= 31744,
            "Checked fixed delta finite range");
    }
    Unexecuted(r);
}
// Independent source cardinal/diagonal literals, NOT regenerated trigonometry.
foreach (var v in new[] { (0, 0, 1024), (8, -724, 724), (16, -1024, 0), (31, -100, -1019),
    (32, 0, -1024), (40, 724, -724), (48, 1024, 0), (63, 100, 1019) })
{
    var r = Run(Seed() with { DirectionOperand = v.Item1, StepParameter = 31 });
    Check(r.DeltaFixedX == v.Item2 * 31 && r.DeltaFixedY == v.Item3 * 31, "Exact source fixed cardinal/diagonal vector");
}

// Use an actual stable terrain contract and real production probe, no probe-return stub.
var occupied = new Terrain { Overlay1170 = 1 };
var crossing = Seed() with { StepParameter = 16 }; // offsetY16384 +16384 ==32768
var occupiedResult = Run(crossing, occupied);
Check(occupiedResult.Probe?.SourceCode == 4 && occupiedResult.Status == KnockbackPreProbeStatus.ContinueToUnimplementedCommit,
    "Different-cell occupancy4 is accepted, not ignored identity");
Check(occupiedResult.Probe?.Target is { GridY: 16, FixedY: 0 }, "Probe uses >=32768; no commit position supplied");
Check(Seed().CellY == 15 && Seed().OffsetY == 16384, "Input position unchanged");
var sameCell = Run(Seed() with { StepParameter = 1 }, new Terrain { Overlay1170 = 1 });
Check(sameCell.Probe?.SourceCode == 0, "Original same-cell4to0, no actor identity semantics");
var staticFour = Run(crossing with { OffsetX = 0 }, new Terrain { Static = 4, Overlay1570 = 1, Overlay1170 = 1 });
Check(staticFour.Probe?.SourceCode == 4 && staticFour.Status == KnockbackPreProbeStatus.ContinueToUnimplementedCommit,
    "Static shape4 accepted too");
// Exhaustive static shape result oracle over all local integer positions. A nonzero
// static nibble bypasses dynamic overlays even when the shape decision returns0.
for (uint shape = 0; shape <= 15; shape++)
for (uint staticCode = 1; staticCode <= 15; staticCode++)
for (int x = 0; x < 32; x++)
for (int y = 0; y < 32; y++)
{
    var t = new Terrain { Static = (shape << 4) | staticCode, Overlay1570 = 1, Overlay1170 = 1 };
    var r = Run(Seed() with { OffsetX = x * 1024,
        OffsetY = y == 0 ? 31744 : (y - 1) * 1024, StepParameter = 1 }, t);
    bool clear = shape == 2 && x + y > 32 || shape == 3 && x < y ||
        shape == 4 && x > y || shape == 5 && x + y <= 31;
    int code = clear ? 0 : (int)staticCode;
    // The source probe's same-cell4to0 rule also applies to STATIC4.
    if (y > 0 && code == 4) code = 0;
    Check(r.Probe?.SourceCode == code && t.OverlayReads == 0, $"Independent complete static-shape matrix shape={shape} x={x} y={y} expected={code} actual={r.Probe?.SourceCode} target={r.Probe?.Target}");
    Check(r.Status == (code is 0 or 4 ? KnockbackPreProbeStatus.ContinueToUnimplementedCommit :
        KnockbackPreProbeStatus.SourceProbeRejected), "0/4 continuation not actor-ignore");
}
var blockedTerrain = new Terrain { Overlay1570 = 1 };
var blocked = Run(crossing, blockedTerrain);
Check(blocked.Probe?.SourceCode == 5 && blocked.SourceReturn == 0 && blocked.FacingProposal == 32 &&
    blocked.Status == KnockbackPreProbeStatus.SourceProbeRejected, "Blocked keeps earlier facing proposal");
Check(blockedTerrain.Overlay1170Reads == 0, "1570 precedes1170");
foreach (uint rawStatic in new uint[] { 1, 6, 7, 15, 0xffffffff })
{
    var t = new Terrain { Static = rawStatic, Overlay1570 = 1 };
    var r = Run(crossing, t);
    Check(r.SourceReturn == 0 && r.FacingProposal == 32 && t.OverlayReads == 0, "Static branch before overlays");
}
foreach (uint flags138 in new uint[] { 0, 0x400, 0xffffffff })
foreach (uint flags1448 in new uint[] { 0, 0x400, 0x1000000 })
{
    var r = Run(crossing with { Flags138 = flags138, Flags1448 = flags1448 }, new Terrain { Overlay1570 = 1 });
    Check(r == blocked, "flag400 is not a pre-probe skip; occupancy tail is unexecuted");
}
foreach (int bad in new[] { int.MinValue, -32768, -1, 32769, 65536, int.MaxValue })
foreach (bool x in new[] { true, false })
{
    var input = x ? Seed() with { OffsetX = bad } : Seed() with { OffsetY = bad };
    var r = Run(input);
    Check(r.Status == KnockbackPreProbeStatus.Unsupported && r.SourceReturn is null && r.FacingProposal == 32 &&
        r.Probe?.Status == ProbeStatus.InvalidInput, "Out-of-domain offsets not normalized or treated as collision");
}
var largeStep = Run(Seed() with { StepParameter = int.MaxValue, OffsetY = 32768 });
Check(largeStep.DeltaFixedY == 31744 && largeStep.Probe?.Target is { GridY: 16, FixedY: 31744 },
    "Large step clamps once, exact32768 input remains probe-legal; cannot claim65536 delta");
var negativeDelta = Run(Seed() with { DirectionOperand = 16, OffsetX = 0, StepParameter = 31 });
Check(negativeDelta.Probe?.Target is { GridX: 6, FixedX: 1024 } && negativeDelta.DeltaFixedX == -31744,
    "Negative fixed delta normalizes signed toward preceding cell");
foreach (int badCell in new[] { int.MinValue, -1, 16, 65536, int.MaxValue })
    Check(Run(Seed() with { CellX = badCell }).Status == KnockbackPreProbeStatus.Unsupported, "Invalid cell guarded");
var missingNeighbor = Run(crossing with { CellY = 31 }, new Terrain { Neighbor = Observed<int>.Known(-1) });
Check(missingNeighbor.Probe?.SourceCode == 255 && missingNeighbor.SourceReturn == 0 && missingNeighbor.FacingProposal == 32,
    "Missing-neighbor sentinel preserves source255 and prior facing");
var unknownNeighbor = Run(crossing with { CellY = 31 }, new Terrain { Neighbor = Observed<int>.Unknown });
Check(unknownNeighbor.Status == KnockbackPreProbeStatus.Unsupported && unknownNeighbor.SourceReturn is null,
    "Unknown neighbor is not source255 or blocked0");
var unknownOverlay = Run(crossing, new Terrain { Unknown1170 = true });
Check(unknownOverlay.Status == KnockbackPreProbeStatus.Unsupported && unknownOverlay.FacingProposal == 32,
    "Unknown overlay preserves proposal, no fake source return");
var unavailable = Run(crossing, new Terrain { Unavailable = true });
Check(unavailable.Status == KnockbackPreProbeStatus.Unsupported && unavailable.SourceReturn is null,
    "Explicit terrain unavailability propagates as unsupported");
var nullTerrain = Recovered_KnockbackPreProbe.Evaluate(crossing, null);
Check(nullTerrain.Status == KnockbackPreProbeStatus.Unsupported && nullTerrain.FacingProposal == 32,
    "Null terrain never fake clear");
bool programmingError = false;
try { Run(crossing, throwing); } catch (InvalidOperationException e) when (e.Message == "synthetic_programming_error") { programmingError = true; }
Check(programmingError, "Unexpected provider errors not swallowed");
Console.WriteLine(JsonSerializer.Serialize(new { checks, passed = true,
    scope = "Pure source pre-probe proposals using actual recovered table/probe; no commit, native runtime, skill activation, or game" }));

sealed class Terrain : IReadOnlyMovementTerrain
{
    public uint Static { get; init; }
    public byte Overlay1570 { get; init; }
    public byte Overlay1170 { get; init; }
    public bool Unknown1170 { get; init; }
    public bool ThrowUnexpected { get; init; }
    public bool Unavailable { get; init; }
    public Observed<int> Neighbor { get; init; } = Observed<int>.Unknown;
    public int Reads { get; private set; }
    public int OverlayReads { get; private set; }
    public int Overlay1170Reads { get; private set; }
    void Observe()
    {
        Reads++;
        if (ThrowUnexpected) throw new InvalidOperationException("synthetic_programming_error");
        if (Unavailable) throw new MovementTerrainUnavailableException("synthetic_unknown_snapshot");
    }
    public int RegionCount { get { Observe(); return 1; } }
    public Observed<int> ReadNeighbor(int regionIndex, NeighborAxis axis) { Observe(); return Neighbor; }
    public Observed<uint> ReadStaticCell(int regionIndex, int gridX, int gridY) { Observe(); return Observed<uint>.Known(Static); }
    public Observed<byte> ReadOverlay1570(int regionIndex, int gridX, int gridY)
    { Observe(); OverlayReads++; return Observed<byte>.Known(Overlay1570); }
    public Observed<byte> ReadOverlay1170(int regionIndex, int gridX, int gridY)
    { Observe(); OverlayReads++; Overlay1170Reads++; return Unknown1170 ? Observed<byte>.Unknown : Observed<byte>.Known(Overlay1170); }
}
