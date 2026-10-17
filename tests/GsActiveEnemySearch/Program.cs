using Jianxia2.Server.GS.ActiveEnemySearch;
using static Jianxia2.Server.GS.ActiveEnemySearch.Recovered_ActiveEnemySearch;
using static Jianxia2.Server.GS.ActiveEnemySearch.Recovered_Table5Strategy;

int checks = 0;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); checks++; Console.WriteLine("PASS " + name); }
SearchObserved<T> K<T>(T value) => SearchObserved<T>.Of(value);
SearchCandidate C(int index, int x, int y = 0) => new()
{
    PoolPointerIsNull = K(false), Uid08 = K(unchecked((uint)(1000 + index))), Index0C = K(index),
    Relation4C8DC8 = K(8), Flags1448 = K(0u), AiPointerFA0IsNull = K(true),
    Action140 = K(0), AttributeC2 = K(0), Coordinates5FFC8A = K(new SearchPoint(x, y))
};
SearchRegionObservation R(int index, params SearchCandidate[] candidates) => new(K(index), K(true), candidates);
Table5SearchObservations I(params SearchCandidate[] candidates) => new(K((short)5), K(0), K(300), K(10),
    K(new SearchPoint(0, 0)), R(10, candidates), Enumerable.Range(0, 8).Select(_ => new SearchRegionObservation(K(-1), default, null)).ToArray());
SearchResult Run(SearchCandidate candidate) => Evaluate(I(candidate));
void Reject(SearchCandidate candidate, string name) => Check(Run(candidate).Disposition == SearchDisposition.NoEnemy, name);
void Unknown(SearchCandidate candidate, string name) => Check(Run(candidate).Disposition == SearchDisposition.Unsupported, name);

var strategy = Resolve(K((short)5)).Strategy!;
Check(strategy.RegistryId == 3 && strategy.ConstructorPc == 0xdfcec0 && strategy.VtableVa == 0x1c25ac0, "table5 registry3 constructor and vtable");
Check(strategy.Members.Count == 7 && strategy.Members.Single(x => x.ObjectOffset == 0x50) == new StrategyMember(0x50, 0x79, 0xe0a656), "proactive member exact virtual token");
Check(strategy.Members.All(x => x.ThisAdjustment == 0), "constructor adjustors are zero");
foreach (short other in new short[] { 0, 1, 2, 3, 4, 6, 7, 8, -1 })
    Check(Resolve(K(other)).Strategy is null, "unsupported table does not impersonate table5: " + other);
Check(Resolve(default).Strategy is null, "unknown template does not default to an AI");

var near = C(1, 20); var far = C(2, 40);
Check(Evaluate(I(far, near)).ReturnedIndex == 1, "nearest within same original list");
Check(Evaluate(I(near, C(3, -20))).ReturnedIndex == 1, "same-list tie preserves first");
var neighbors = Enumerable.Range(0, 8).Select(n => R(20 + n)).ToArray();
neighbors[0] = R(20, C(3, 20)); neighbors[1] = R(21, C(4, 20));
Check(Evaluate(I(near) with { EightNeighborsInNativeOrder = neighbors }).ReturnedIndex == 1, "current region wins equal-distance neighbor ties");
Check(Evaluate(I() with { EightNeighborsInNativeOrder = neighbors }).ReturnedIndex == 3, "earlier neighbor wins equal-distance tie");
neighbors[7] = R(27, C(5, 19));
Check(Evaluate(I(near) with { EightNeighborsInNativeOrder = neighbors }).ReturnedIndex == 5, "eighth neighbor is visited");
Check(Evaluate(I()).Disposition == SearchDisposition.NoEnemy, "empty complete current list and negative neighbors");
Reject(C(1, 300), "vision boundary is strict");
Reject(C(1, 200, 200), "Manhattan diamond excludes point inside Euclidean radius");
Check(Run(C(1, -299)).ReturnedIndex == 1, "negative coordinates and absolute difference");
Check(Evaluate(I(C(1, 65535)) with { VisionF10 = K(100000) }).Disposition == SearchDisposition.NoEnemy, "initial best 65535 is strict");
Check(Evaluate(I(C(1, 65534)) with { VisionF10 = K(100000) }).ReturnedIndex == 1, "initial best 65534 admitted");
Check(NativeManhattan(new(0, 0), new(int.MinValue, 0)) == int.MinValue, "int32 abs minimum wraps like machine code");
Check(NativeManhattan(new(int.MaxValue, int.MaxValue), new(-1, -1)) == 0, "int32 coordinate subtraction and sum wrap");

Reject(new SearchCandidate { PoolPointerIsNull = K(true) }, "null pool pointer skips unread fields");
Reject(new SearchCandidate { PoolPointerIsNull = K(false), Uid08 = K(0u) }, "excluded UID zero skips unread fields");
Reject(near with { Relation4C8DC8 = K(1), Flags1448 = default }, "relation mask filters before unread target state");
Reject(near with { Flags1448 = K(8u), AiPointerFA0IsNull = default }, "mode0 flag8 skips AI pointer");
Reject(near with { AiPointerFA0IsNull = K(false), AiVirtual20AtZero = K(0) }, "mode0 present AI virtual20 zero rejects");
Check(Run(near with { AiPointerFA0IsNull = K(false), AiVirtual20AtZero = K(-1) }).ReturnedIndex == 1, "mode0 any nonzero virtual20 passes");
Reject(near with { Action140 = K(5), AttributeC2 = default }, "action5 filters before attributes");
Reject(near with { Action140 = K(6), AttributeC2 = default }, "action6 filters before attributes");
Reject(near with { AttributeC2 = K(3), Coordinates5FFC8A = default }, "attribute c2 bit1 filters before coordinates");
Check(Run(near with { AttributeC2 = K(2) }).ReturnedIndex == 1, "attribute c2 other bits do not reject");
Check(Evaluate(I(near with { Flags1448 = K(0x80000u) }, far)).Disposition == SearchDisposition.NoEnemy, "80000 nearest postfilter has no farther fallback");
Check(Evaluate(I(near, far with { Flags1448 = K(0x80000u) })).ReturnedIndex == 1, "farther 80000 does not affect winner");
Reject(near with { Index0C = K(0) }, "source index zero is not successful acquisition");
Check(Evaluate(I(near with { Relation4C8DC8 = default, Relation4C8F0A = K(8) }) with { Kind15C = K(13) }).ReturnedIndex == 1, "kind13 uses indexed relation helper only");

Unknown(near with { PoolPointerIsNull = default }, "unknown pool pointer stops");
Unknown(near with { Uid08 = default }, "unknown UID stops");
Unknown(near with { Relation4C8DC8 = default }, "unknown relation is not guessed hostile");
Unknown(near with { Flags1448 = default }, "unknown flags stop");
Unknown(near with { AiPointerFA0IsNull = default }, "unknown target AI pointer stops");
Unknown(near with { AiPointerFA0IsNull = K(false) }, "unknown nonnull AI virtual result stops");
Unknown(near with { Action140 = default }, "unknown action stops");
Unknown(near with { AttributeC2 = default }, "unknown attribute stops");
Unknown(near with { Coordinates5FFC8A = default }, "unknown target coordinates stop");
Unknown(near with { Index0C = default }, "unknown selected index stops");
Check(Evaluate(I(near, far with { Relation4C8DC8 = default })).Disposition == SearchDisposition.Unsupported, "unknown later candidate does not return partial earlier winner");
Check(Evaluate(I(near) with { VisionF10 = default }).Disposition == SearchDisposition.Unsupported, "unknown source vision stops");
Check(Evaluate(I() with { Coordinates5FFC8A = default }).Disposition == SearchDisposition.Unsupported, "even empty region requires source coordinates");
Check(Evaluate(I(near) with { Kind15C = default }).Disposition == SearchDisposition.Unsupported, "unknown source kind stops");
Check(Evaluate(I(near) with { CurrentRegion7C = K(11) }).Disposition == SearchDisposition.Unsupported, "mismatched region observation rejected");
Check(Evaluate(I(near) with { CurrentRegion = R(10, near) with { CompleteOriginalOrder = K(false) } }).Disposition == SearchDisposition.Unsupported, "incomplete list rejected");
Check(Evaluate(I(near) with { EightNeighborsInNativeOrder = Array.Empty<SearchRegionObservation>() }).Disposition == SearchDisposition.Unsupported, "missing neighbor slots rejected");
neighbors[6] = neighbors[6] with { RegionIndex = default };
Check(Evaluate(I(near) with { EightNeighborsInNativeOrder = neighbors }).Disposition == SearchDisposition.Unsupported, "unknown neighbor index does not get skipped");

var p = new AcquisitionPostfilterObservations(K(false), K(30), K(300), K(0u), K((short)20), K(20), K((short)20));
Check(EvaluateAcquisitionPostfilter(p).Disposition == PostfilterDisposition.Rejected, "equal source level fails both strict comparisons");
Check(EvaluateAcquisitionPostfilter(p with { SourceFlags138 = K(0x200u), SourceD6 = default, TargetAttributeC0 = default, TargetD6 = default }).Disposition == PostfilterDisposition.EligibleForSourceWrites, "flag200 bypasses unread comparison fields");
Check(EvaluateAcquisitionPostfilter(p with { TargetAttributeC0 = K(19), TargetD6 = default }).Disposition == PostfilterDisposition.EligibleForSourceWrites, "attribute comparison OR skips target d6");
Check(EvaluateAcquisitionPostfilter(p with { TargetD6 = K((short)19) }).Disposition == PostfilterDisposition.EligibleForSourceWrites, "target d6 comparison independently passes OR");
Check(EvaluateAcquisitionPostfilter(p with { SourceD6 = K((short)-1), TargetAttributeC0 = K(-2), TargetD6 = default }).Disposition == PostfilterDisposition.EligibleForSourceWrites, "d6 sign extends for attribute comparison");
Check(EvaluateAcquisitionPostfilter(p with { SourceD6 = K((short)-1), TargetAttributeC0 = K(0), TargetD6 = K((short)-2) }).Disposition == PostfilterDisposition.EligibleForSourceWrites, "d6 versus d6 is signed short comparison");
Check(EvaluateAcquisitionPostfilter(p with { Distance4CA0A4 = K(300), SourceFlags138 = default }).Disposition == PostfilterDisposition.Rejected, "postfilter Euclidean helper boundary strict before flags");
Check(EvaluateAcquisitionPostfilter(p with { ResolvedTargetIsNull = K(true), Distance4CA0A4 = default }).Disposition == PostfilterDisposition.Rejected, "failed pool relookup does not read helper");
Check(EvaluateAcquisitionPostfilter(p with { Distance4CA0A4 = default }).Disposition == PostfilterDisposition.Unsupported, "distance helper not invented from model coordinates");
Check(EvaluateAcquisitionPostfilter(p with { TargetAttributeC0 = default }).Disposition == PostfilterDisposition.Unsupported, "unknown required comparison stops");
Check(EnterHeldEf8Callback().BoundaryPc == 0x58b41b, "live EF8 callback remains unsupported");
Check(ContinueCommand3().BoundaryPc == 0xe0a268, "native command3 remains unsupported");
Console.WriteLine($"PASS {checks} pure-fixture checks; no Host, TCP, gameplay, original ELF execution or owner mutation.");
